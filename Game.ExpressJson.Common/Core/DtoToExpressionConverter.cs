using Game.ExpressJson.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Game.ExpressJson.Common.Core
{
    /// <summary>
    /// DTO 树 → Expression 树（NETStandard2.1 全节点覆盖）
    /// </summary>
    internal sealed class DtoToExpressionConverter
    {
        /* 同一 Lambda/Block 内共享参数与标签引用 */
        private readonly Dictionary<string, ParameterExpression> _params = new();
        private readonly Dictionary<string, LabelTarget> _labels = new();

        public Expression Read(ExpressionDto dto) => ReadCore(dto);

        #region --- 分派入口 ---

        private Expression ReadCore(ExpressionDto dto) => dto switch
        {
            LambdaDto l => ReadLambda(l),
            BlockDto b => ReadBlock(b),
            TryDto t => ReadTry(t),
            BinaryDto bi => ReadBinary(bi),
            UnaryDto u => ReadUnary(u),
            ConstantDto c => Expression.Constant(
    ConvertJsonElement(c.Value, TypeResolver.GetType(c.TypeName)),
    TypeResolver.GetType(c.TypeName)), //Expression.Constant(c.Value, TypeResolver.GetType(c.TypeName)),
            ParameterDto p => GetParam(p),
            CallDto call => ReadCall(call),
            MemberDto m => ReadMember(m),
            IndexDto idx => ReadIndex(idx),
            ConditionalDto cd => ReadConditional(cd),
            LoopDto l => ReadLoop(l),
            GotoDto g => ReadGoto(g),
            LabelDto lb => ReadLabel(lb),
            SwitchDto sw => ReadSwitch(sw),
            ListInitDto li => ReadListInit(li),
            MemberInitDto mi => ReadMemberInit(mi),
            NewDto n => ReadNew(n),
            DefaultDto d => Expression.Default(TypeResolver.GetType(d.TypeName)),
            QuoteDto q => Expression.Quote(ReadCore(q.Operand)),
            InvocationDto iv => ReadInvocation(iv),
            RuntimeVariablesDto rv => ReadRuntimeVariables(rv),
            _ => throw new NotSupportedException($"未支持节点 {dto.GetType().Name}")
        };

        private static object? ConvertJsonElement(object? raw, Type targetType)
        {
            // 1. 剥掉 JsonValue 的外壳
            if (raw is JsonValue jv && jv.TryGetValue<JsonElement>(out var je))
                raw = je;

            // 2. 再处理 JsonElement
            if (raw is JsonElement element)
            {
                var underlying = Nullable.GetUnderlyingType(targetType);
                var effective = underlying ?? targetType;

                if (element.ValueKind == JsonValueKind.Null)
                    return underlying == null ? Activator.CreateInstance(targetType) : null;

                // 3. 快速路径拆箱
                object? core = effective switch
                {
                    Type t when t == typeof(int) && element.TryGetInt32(out var v) => v,
                    Type t when t == typeof(long) && element.TryGetInt64(out var v) => v,
                    Type t when t == typeof(double) && element.TryGetDouble(out var v) => v,
                    Type t when t == typeof(float) && element.TryGetSingle(out var v) => v,
                    Type t when t == typeof(decimal) && element.TryGetDecimal(out var v) => v,
                    Type t when t == typeof(bool) => element.GetBoolean(),
                    Type t when t == typeof(string) => element.GetString(),
                    Type t when t == typeof(DateTime) => element.GetDateTime(),
                    Type t when t == typeof(DateTimeOffset) => element.GetDateTimeOffset(),
                    Type t when t == typeof(Guid) && element.TryGetGuid(out var v) => v,
                    _ => element.Deserialize(effective) // 兜底：枚举、自定义 struct 等
                };

                // 4. 枚举再转一次
                if (effective.IsEnum && core != null)
                    core = Enum.ToObject(effective, core);

                // 5. 可空再包一次
                return underlying == null ? core : Activator.CreateInstance(targetType, core);
            }

            // 不是 JsonElement，直接返回
            return raw;
        }

        #endregion

        #region --- 基础节点 ---

        private Expression ReadLambda(LambdaDto l)
        {
            _params.Clear(); // 每个 Lambda 独立作用域
            var ps = l.Parameters.Select(p => GetParam(p)).ToArray();
            var body = ReadCore(l.Body);
            return Expression.Lambda(body, ps);
        }

        private Expression ReadBlock(BlockDto b)
        {
            var vars = b.Variables.Select(v => GetParam(v)).ToArray();
            var exprs = b.Expressions.Select(e => ReadCore(e)).ToArray();
            Expression? result = b.Result == null ? null : ReadCore(b.Result);
            return result == null
                ? Expression.Block(TypeResolver.GetType(b.TypeName), vars, exprs)
                : Expression.Block(TypeResolver.GetType(b.TypeName), vars, exprs.Concat(new[] { result }).ToArray());
        }

        private Expression ReadTry(TryDto t)
        {
            var body = ReadCore(t.Body);
            var handlers = t.Handlers.Select(h =>
            {
                var handlerBody = ReadCore(h.Body);
                if (h.TestTypeName == null) return Expression.Catch(typeof(Exception), handlerBody);
                var testType = TypeResolver.GetType(h.TestTypeName);
                return h.Variable == null
                    ? Expression.Catch(testType, handlerBody)
                    : Expression.Catch(GetParam(h.Variable), handlerBody);
            }).ToArray();

            Expression? final = t.Finally == null ? null : ReadCore(t.Finally);
            return final == null
                ? Expression.TryCatch(body, handlers)
                : Expression.TryCatchFinally(body, final, handlers);
        }

        private Expression ReadBinary(BinaryDto bi)
        {
            var left = ReadCore(bi.Left);
            var right = ReadCore(bi.Right);
            return Expression.MakeBinary(
                MapEnum(bi.NodeType),
                left, right, bi.IsLiftedToNull,
                bi.Method == null ? null : TypeResolver.GetMethod(left.Type, bi.Method));
        }

        private Expression ReadUnary(UnaryDto u)
        {
            var op = ReadCore(u.Operand);
            return Expression.MakeUnary(
                MapEnum(u.NodeType),
                op,
                TypeResolver.GetType(u.TypeName),
                u.Method == null ? null : TypeResolver.GetMethod(op.Type, u.Method));
        }

        private Expression ReadConditional(ConditionalDto c)
        {
            return Expression.Condition(
                ReadCore(c.Test),
                ReadCore(c.IfTrue),
                ReadCore(c.IfFalse));
        }

        private Expression ReadLoop(LoopDto l)
        {
            var body = ReadCore(l.Body);
            var br = l.BreakLabel == null ? null : GetLabel(l.BreakLabel);
            var con = l.ContinueLabel == null ? null : GetLabel(l.ContinueLabel);
            return Expression.Loop(body, br, con);
        }

        private Expression ReadGoto(GotoDto g)
        {
            var target = GetLabel(g.Target);
            var value = g.Value == null ? null : ReadCore(g.Value);
            return Expression.MakeGoto(g.Kind, target, value, TypeResolver.GetType(g.TypeName));
        }

        private Expression ReadLabel(LabelDto l)
        {
            var target = GetLabel(l.Target);
            var defaultValue = l.DefaultValue == null ? null : ReadCore(l.DefaultValue);
            return defaultValue == null
                ? Expression.Label(target)
                : Expression.Label(target, defaultValue);
        }

        private Expression ReadSwitch(SwitchDto s)
        {
            var switchValue = ReadCore(s.SwitchValue);
            var cases = s.Cases.Select(c =>
            {
                var tests = c.TestValues.Select(v => ReadCore(v)).ToArray();
                var body = ReadCore(c.Body);
                return Expression.SwitchCase(body, tests);
            }).ToArray();
            var defaultBody = s.DefaultBody == null ? null : ReadCore(s.DefaultBody);
            var comp = s.Comparison == null ? null : TypeResolver.GetMethod(switchValue.Type, s.Comparison);
            return Expression.Switch(switchValue, defaultBody, comp, cases);
        }

        private Expression ReadIndex(IndexDto i)
        {
            var obj = ReadCore(i.Object);
            var args = i.Arguments.Select(a => ReadCore(a)).ToArray();
            return Expression.Property(obj, "Item", args);
        }

        private Expression ReadListInit(ListInitDto l)
        {
            var ne = (NewExpression)ReadCore(l.NewExpression);
            var inits = l.Initializers.Select(init =>
            {
                var args = init.Arguments.Select(a => ReadCore(a)).ToArray();
                var add = TypeResolver.GetMethod(ne.Type, init.AddMethod)!;
                return Expression.ElementInit(add, args);
            }).ToArray();
            return Expression.ListInit(ne, inits);
        }

        private Expression ReadMemberInit(MemberInitDto m)
        {
            var ne = (NewExpression)ReadCore(m.NewExpression);
            var bindings = m.Bindings.Select<MemberBindingDto, MemberBinding>(b => b switch
            {
                AssignmentDto a =>
                    Expression.Bind(
                        TypeResolver.GetMember(ne.Type, a.MemberName),
                        ReadCore(a.Expression)),

                ListBindingDto l =>
                    Expression.ListBind(
                        TypeResolver.GetMember(ne.Type, l.MemberName),
                        l.Initializers.Select(init =>
                        {
                            var args = init.Arguments.Select(a => ReadCore(a)).ToArray();
                            var add = TypeResolver.GetMethod(ne.Type, init.AddMethod)!;
                            return Expression.ElementInit(add, args);
                        }).ToArray()),

                _ => throw new NotSupportedException($"Binding {b.GetType().Name}")
            }).ToArray();

            return Expression.MemberInit(ne, bindings);
        }

        private Expression ReadNew(NewDto n)
        {
            var dt = TypeResolver.GetType(n.DeclaringType);
            var ctor = Array.Find(dt.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance),
                                  c => c.ToString() == n.Constructor)!;
            var args = n.Arguments.Select(a => ReadCore(a)).ToArray();
            var members = n.Members?.Select(m => TypeResolver.GetMember(dt, m.MemberName)).ToArray();
            return members == null
                ? Expression.New(ctor, args)
                : Expression.New(ctor, args, members);
        }

        private Expression ReadInvocation(InvocationDto i)
        {
            var expr = ReadCore(i.Expression);
            var args = i.Arguments.Select(a => ReadCore(a)).ToArray();
            return Expression.Invoke(expr, args);
        }

        private Expression ReadRuntimeVariables(RuntimeVariablesDto rv)
        {
            var vars = rv.Variables.Select(v => GetParam(v)).ToArray();
            return Expression.RuntimeVariables(vars);
        }

        #endregion

        #region --- Helpers ---

        private ParameterExpression GetParam(ParameterDto p)
        {
            if (_params.TryGetValue(p.Name, out var v)) return v;
            var t = TypeResolver.GetType(p.TypeName);
            v = Expression.Parameter(t, p.Name);
            _params[p.Name] = v;
            return v;
        }

        private LabelTarget GetLabel(LabelTargetDto l)
        {
            if (_labels.TryGetValue(l.Name, out var t)) return t;
            var type = TypeResolver.GetType(l.TypeName);
            t = Expression.Label(type, l.Name);
            _labels[l.Name] = t;
            return t;
        }

        private ExpressionType MapEnum(NodeType t) =>
            (ExpressionType)Enum.Parse(typeof(ExpressionType), t.ToString());

        #endregion

        private Expression ReadMember(MemberDto m)
        {
            Expression? instance = m.Object == null ? null : ReadCore(m.Object);
            var declaringType = TypeResolver.GetType(m.DeclaringType);
            var member = TypeResolver.GetMember(declaringType, m.MemberName);

            return Expression.MakeMemberAccess(instance, member);
        }

        private Expression ReadCall(CallDto call)
        {
            // 1. 实例对象（静态方法为 null）
            Expression? instance = call.Object == null ? null : ReadCore(call.Object);
            // 2. 实参
            var arguments = call.Arguments.Select(a => ReadCore(a)).ToArray();
            // 3. 定位方法
            var declaringType = TypeResolver.GetType(call.DeclaringType);
            MethodInfo method;
            if (call.GenericArgs?.Count > 0)
            {
                // 泛型方法
                var genericTypes = call.GenericArgs.Select(TypeResolver.GetType).ToArray();
                method = declaringType
                    .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                    .First(m => m.IsGenericMethodDefinition &&
                                m.Name == call.MethodName &&
                                m.GetGenericArguments().Length == genericTypes.Length)
                    .MakeGenericMethod(genericTypes);
            }
            else
            {
                // 普通重载：用签名字符串精确匹配
                method = TypeResolver.GetMethod(declaringType, call.MethodSig!)
                          ?? throw new ArgumentException($"Method not found: {call.MethodSig}");
            }

            return Expression.Call(instance, method, arguments);
        }
    }
}