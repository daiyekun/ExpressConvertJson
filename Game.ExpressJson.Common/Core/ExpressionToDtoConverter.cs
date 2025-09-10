using Game.ExpressJson.Common.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Game.ExpressJson.Common.Core
{
    internal sealed class ExpressionToDtoConverter
    {
        private readonly Stack<ExpressionDto> _stack = new();

        public ExpressionDto Convert(Expression node)
        {
            Visit(node);
            return _stack.Pop();
        }

        private void Visit(Expression? node)
        {
            if (node == null) return;

            switch (node)
            {
                case LambdaExpression l:
                    VisitLambda(l);
                    break;
                case ParameterExpression p:
                    VisitParameter(p);
                    break;
                case ConstantExpression c:
                    VisitConstant(c);
                    break;
                case BinaryExpression b:
                    VisitBinary(b);
                    break;
                case UnaryExpression u:
                    VisitUnary(u);
                    break;
                case MethodCallExpression m:
                    VisitMethodCall(m);
                    break;
                case MemberExpression m:
                    VisitMember(m);
                    break;
                case ConditionalExpression c:
                    VisitConditional(c);
                    break;
                case BlockExpression b:
                    VisitBlock(b);
                    break;
                case TryExpression t:
                    VisitTry(t);
                    break;
                case LoopExpression l:
                    VisitLoop(l);
                    break;
                case GotoExpression g:
                    VisitGoto(g);
                    break;
                case LabelExpression l:
                    VisitLabel(l);
                    break;
                case SwitchExpression s:
                    VisitSwitch(s);
                    break;
                case NewExpression n:
                    VisitNew(n);
                    break;
                case MemberInitExpression m:
                    VisitMemberInit(m);
                    break;
                case ListInitExpression l:
                    VisitListInit(l);
                    break;
                case InvocationExpression i:
                    VisitInvocation(i);
                    break;
                case DefaultExpression d:
                    VisitDefault(d);
                    break;
                case IndexExpression i:
                    VisitIndex(i);
                    break;
                case RuntimeVariablesExpression r:
                    VisitRuntimeVariables(r);
                    break;
                default:
                    throw new NotSupportedException($"Unsupported expression type: {node.GetType()}");
            }
        }

        private void VisitLambda(LambdaExpression node)
        {
            Visit(node.Body);
            var bodyDto = _stack.Pop();

            var dto = new LambdaDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Parameters = node.Parameters.Select(p => new ParameterDto
                {
                    TypeName = p.Type.AssemblyQualifiedName!,
                    NodeType = Map(p.NodeType),
                    Name = p.Name!,
                    IsByRef = p.IsByRef
                }).ToList(),
                Body = bodyDto
            };

            _stack.Push(dto);
        }

        private void VisitParameter(ParameterExpression node)
        {
            _stack.Push(new ParameterDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Name = node.Name!,
                IsByRef = node.IsByRef
            });
        }

        private void VisitConstant(ConstantExpression node)
        {
            _stack.Push(new ConstantDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Value = node.Value
            });
        }

        private void VisitBinary(BinaryExpression node)
        {
            Visit(node.Left);
            var leftDto = _stack.Pop();
            Visit(node.Right);
            var rightDto = _stack.Pop();

            _stack.Push(new BinaryDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Left = leftDto,
                Right = rightDto,
                Method = node.Method?.ToString(),
                IsLiftedToNull = node.IsLiftedToNull
            });
        }

        private void VisitUnary(UnaryExpression node)
        {
            Visit(node.Operand);
            var opDto = _stack.Pop();

            if (node.NodeType == ExpressionType.Quote)
            {
                _stack.Push(new QuoteDto
                {
                    TypeName = node.Type.AssemblyQualifiedName!,
                    NodeType = Map(node.NodeType),
                    Operand = opDto
                });
                return;
            }

            _stack.Push(new UnaryDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Operand = opDto,
                Method = node.Method?.ToString()
            });
        }

        private void VisitMethodCall(MethodCallExpression node)
        {
            ExpressionDto? objDto = null;
            if (node.Object != null)
            {
                Visit(node.Object);
                objDto = _stack.Pop();
            }

            var argDtos = new List<ExpressionDto>(node.Arguments.Count);
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                argDtos.Add(_stack.Pop());
            }

            _stack.Push(new CallDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Object = objDto,
                MethodName = node.Method.Name,
                DeclaringType = node.Method.DeclaringType!.AssemblyQualifiedName!,
                MethodSig = node.Method.ToString(),
                Arguments = argDtos,
                GenericArgs = node.Method.IsGenericMethodDefinition
                    ? node.Method.GetGenericArguments().Select(t => t.AssemblyQualifiedName!).ToList()
                    : null
            });
        }

        private void VisitMember(MemberExpression node)
        {
            ExpressionDto? objDto = null;
            if (node.Expression != null)
            {
                Visit(node.Expression);
                objDto = _stack.Pop();
            }

            _stack.Push(new MemberDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Object = objDto,
                MemberName = node.Member.Name,
                DeclaringType = node.Member.DeclaringType!.AssemblyQualifiedName!
            });
        }

        private void VisitConditional(ConditionalExpression node)
        {
            Visit(node.Test);
            var testDto = _stack.Pop();
            Visit(node.IfTrue);
            var trueDto = _stack.Pop();
            Visit(node.IfFalse);
            var falseDto = _stack.Pop();

            _stack.Push(new ConditionalDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Test = testDto,
                IfTrue = trueDto,
                IfFalse = falseDto
            });
        }

        private void VisitDefault(DefaultExpression node)
        {
            _stack.Push(new DefaultDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType)
            });
        }

        private void VisitBlock(BlockExpression node)
        {
            var varDtos = node.Variables.Select(v => new ParameterDto
            {
                TypeName = v.Type.AssemblyQualifiedName!,
                NodeType = Map(v.NodeType),
                Name = v.Name!,
                IsByRef = v.IsByRef
            }).ToList();

            var exprDtos = new List<ExpressionDto>();
            foreach (var e in node.Expressions)
            {
                Visit(e);
                exprDtos.Add(_stack.Pop());
            }

            ExpressionDto? resultDto = null;
            if (node.Result != null)
            {
                Visit(node.Result);
                resultDto = _stack.Pop();
            }

            _stack.Push(new BlockDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Variables = varDtos,
                Expressions = exprDtos,
                Result = resultDto
            });
        }

        private void VisitTry(TryExpression node)
        {
            Visit(node.Body);
            var bodyDto = _stack.Pop();

            var handlerDtos = new List<CatchDto>();
            foreach (var h in node.Handlers)
            {
                ParameterDto? varDto = null;
                if (h.Variable != null)
                {
                    varDto = new ParameterDto
                    {
                        TypeName = h.Variable.Type.AssemblyQualifiedName!,
                        NodeType = Map(h.Variable.NodeType),
                        Name = h.Variable.Name!,
                        IsByRef = h.Variable.IsByRef
                    };
                }

                Visit(h.Body);
                handlerDtos.Add(new CatchDto
                {
                    TestTypeName = h.Test.AssemblyQualifiedName!,
                    Variable = varDto,
                    Body = _stack.Pop()
                });
            }

            ExpressionDto? finallyDto = null;
            if (node.Finally != null)
            {
                Visit(node.Finally);
                finallyDto = _stack.Pop();
            }

            ExpressionDto? faultDto = null;
            if (node.Fault != null)
            {
                Visit(node.Fault);
                faultDto = _stack.Pop();
            }

            _stack.Push(new TryDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Body = bodyDto,
                Handlers = handlerDtos,
                Finally = finallyDto,
                Fault = faultDto
            });
        }

        private void VisitLoop(LoopExpression node)
        {
            Visit(node.Body);
            var bodyDto = _stack.Pop();

            _stack.Push(new LoopDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Body = bodyDto,
                BreakLabel = node.BreakLabel != null ? ToDto(node.BreakLabel) : null,
                ContinueLabel = node.ContinueLabel != null ? ToDto(node.ContinueLabel) : null
            });
        }

        private void VisitGoto(GotoExpression node)
        {
            ExpressionDto? valueDto = null;
            if (node.Value != null)
            {
                Visit(node.Value);
                valueDto = _stack.Pop();
            }

            _stack.Push(new GotoDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Kind = node.Kind,
                Target = ToDto(node.Target),
                Value = valueDto
            });
        }

        private void VisitLabel(LabelExpression node)
        {
            ExpressionDto? defaultDto = null;
            if (node.DefaultValue != null)
            {
                Visit(node.DefaultValue);
                defaultDto = _stack.Pop();
            }

            _stack.Push(new LabelDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Target = ToDto(node.Target),
                DefaultValue = defaultDto
            });
        }

        private void VisitSwitch(SwitchExpression node)
        {
            Visit(node.SwitchValue);
            var valDto = _stack.Pop();

            var caseDtos = new List<SwitchCaseDto>();
            foreach (var c in node.Cases)
            {
                var testDtos = new List<ExpressionDto>();
                foreach (var t in c.TestValues)
                {
                    Visit(t);
                    testDtos.Add(_stack.Pop());
                }
                Visit(c.Body);
                caseDtos.Add(new SwitchCaseDto
                {
                    TestValues = testDtos,
                    Body = _stack.Pop()
                });
            }

            ExpressionDto? defaultDto = null;
            if (node.DefaultBody != null)
            {
                Visit(node.DefaultBody);
                defaultDto = _stack.Pop();
            }

            _stack.Push(new SwitchDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                SwitchValue = valDto,
                Cases = caseDtos,
                DefaultBody = defaultDto,
                Comparison = node.Comparison?.ToString()
            });
        }

        private void VisitNew(NewExpression node)
        {
            var argDtos = new List<ExpressionDto>();
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                argDtos.Add(_stack.Pop());
            }

            _stack.Push(new NewDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Constructor = node.Constructor!.ToString()!,
                DeclaringType = node.Constructor.DeclaringType!.AssemblyQualifiedName!,
                Arguments = argDtos,
                Members = node.Members?.Select(m => new MemberDto
                {
                    TypeName = m.DeclaringType!.AssemblyQualifiedName!,
                    NodeType = Map(ExpressionType.MemberAccess),
                    MemberName = m.Name,
                    DeclaringType = m.DeclaringType!.AssemblyQualifiedName!
                }).ToList()
            });
        }

        private void VisitMemberInit(MemberInitExpression node)
        {
            Visit(node.NewExpression);
            var newDto = (NewDto)_stack.Pop();

            var bindingDtos = new List<MemberBindingDto>();
            foreach (var b in node.Bindings)
            {
                switch (b)
                {
                    case MemberAssignment ma:
                        Visit(ma.Expression);
                        bindingDtos.Add(new AssignmentDto
                        {
                            MemberName = ma.Member.Name,
                            Expression = _stack.Pop()
                        });
                        break;
                    case MemberListBinding ml:
                        var initDtos = new List<ElementInitDto>();
                        foreach (var init in ml.Initializers)
                        {
                            var argDtos = new List<ExpressionDto>();
                            foreach (var arg in init.Arguments)
                            {
                                Visit(arg);
                                argDtos.Add(_stack.Pop());
                            }
                            initDtos.Add(new ElementInitDto
                            {
                                AddMethod = init.AddMethod.ToString()!,
                                Arguments = argDtos
                            });
                        }
                        bindingDtos.Add(new ListBindingDto(ml.Member.Name, initDtos));
                        break;
                    default:
                        throw new NotSupportedException($"Binding {b.BindingType}");
                }
            }

            _stack.Push(new MemberInitDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                NewExpression = newDto,
                Bindings = bindingDtos
            });
        }

        private void VisitListInit(ListInitExpression node)
        {
            Visit(node.NewExpression);
            var newDto = (NewDto)_stack.Pop();

            var initDtos = new List<ElementInitDto>();
            foreach (var init in node.Initializers)
            {
                var argDtos = new List<ExpressionDto>();
                foreach (var arg in init.Arguments)
                {
                    Visit(arg);
                    argDtos.Add(_stack.Pop());
                }
                initDtos.Add(new ElementInitDto
                {
                    AddMethod = init.AddMethod.ToString()!,
                    Arguments = argDtos
                });
            }

            _stack.Push(new ListInitDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                NewExpression = newDto,
                Initializers = initDtos
            });
        }

        private void VisitInvocation(InvocationExpression node)
        {
            Visit(node.Expression);
            var expDto = _stack.Pop();

            var argDtos = new List<ExpressionDto>();
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                argDtos.Add(_stack.Pop());
            }

            _stack.Push(new InvocationDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Expression = expDto,
                Arguments = argDtos
            });
        }

        private void VisitIndex(IndexExpression node)
        {
            Visit(node.Object);
            var objDto = _stack.Pop();

            var argDtos = new List<ExpressionDto>();
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                argDtos.Add(_stack.Pop());
            }

            _stack.Push(new IndexDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Object = objDto,
                Arguments = argDtos
            });
        }

        private void VisitRuntimeVariables(RuntimeVariablesExpression node)
        {
            var varDtos = new List<ParameterDto>();
            foreach (var v in node.Variables)
            {
                varDtos.Add(new ParameterDto
                {
                    TypeName = v.Type.AssemblyQualifiedName!,
                    NodeType = Map(v.NodeType),
                    Name = v.Name!,
                    IsByRef = v.IsByRef
                });
            }

            _stack.Push(new RuntimeVariablesDto
            {
                TypeName = node.Type.AssemblyQualifiedName!,
                NodeType = Map(node.NodeType),
                Variables = varDtos
            });
        }

        private static LabelTargetDto ToDto(LabelTarget target) => new()
        {
            Name = target.Name ?? "",
            TypeName = target.Type.AssemblyQualifiedName!
        };

        #region 
        private static NodeType Map(ExpressionType t) => t switch
        {
            // 算术运算
            ExpressionType.Add => NodeType.Add,
            ExpressionType.AddChecked => NodeType.AddChecked,
            ExpressionType.Subtract => NodeType.Subtract,
            ExpressionType.SubtractChecked => NodeType.SubtractChecked,
            ExpressionType.Multiply => NodeType.Multiply,
            ExpressionType.MultiplyChecked => NodeType.MultiplyChecked,
            ExpressionType.Divide => NodeType.Divide,
            ExpressionType.Modulo => NodeType.Modulo,
            ExpressionType.Negate => NodeType.Negate,
            ExpressionType.NegateChecked => NodeType.NegateChecked,
            ExpressionType.UnaryPlus => NodeType.UnaryPlus,
            ExpressionType.Power => NodeType.Power,

            // 位运算
            ExpressionType.And => NodeType.And,
            ExpressionType.Or => NodeType.Or,
            ExpressionType.ExclusiveOr => NodeType.ExclusiveOr,
            ExpressionType.Not => NodeType.Not,
            ExpressionType.OnesComplement => NodeType.OnesComplement,
            ExpressionType.LeftShift => NodeType.LeftShift,
            ExpressionType.RightShift => NodeType.RightShift,

            // 逻辑/短路
            ExpressionType.AndAlso => NodeType.AndAlso,
            ExpressionType.OrElse => NodeType.OrElse,
            ExpressionType.IsTrue => NodeType.IsTrue,
            ExpressionType.IsFalse => NodeType.IsFalse,

            // 比较
            ExpressionType.Equal => NodeType.Equal,
            ExpressionType.NotEqual => NodeType.NotEqual,
            ExpressionType.GreaterThan => NodeType.GreaterThan,
            ExpressionType.GreaterThanOrEqual => NodeType.GreaterThanOrEqual,
            ExpressionType.LessThan => NodeType.LessThan,
            ExpressionType.LessThanOrEqual => NodeType.LessThanOrEqual,

            // 类型与转换
            ExpressionType.Convert => NodeType.Convert,
            ExpressionType.ConvertChecked => NodeType.ConvertChecked,
            ExpressionType.TypeAs => NodeType.TypeAs,
            ExpressionType.TypeIs => NodeType.TypeIs,
            ExpressionType.TypeEqual => NodeType.TypeEqual,

            // 常量/变量/参数
            ExpressionType.Constant => NodeType.Constant,
            ExpressionType.Parameter => NodeType.Parameter,
            ExpressionType.Default => NodeType.Default,

            // 数组与索引
            ExpressionType.ArrayLength => NodeType.ArrayLength,
            ExpressionType.ArrayIndex => NodeType.ArrayIndex,
            ExpressionType.NewArrayInit => NodeType.NewArrayInit,
            ExpressionType.NewArrayBounds => NodeType.NewArrayBounds,
            ExpressionType.Index => NodeType.Index,

            // 对象与成员
            ExpressionType.New => NodeType.New,
            ExpressionType.MemberAccess => NodeType.MemberAccess,
            ExpressionType.MemberInit => NodeType.MemberInit,
            ExpressionType.ListInit => NodeType.ListInit,
            ExpressionType.Call => NodeType.Call,

            // Lambda / 委托
            ExpressionType.Lambda => NodeType.Lambda,
            ExpressionType.Invoke => NodeType.Invoke,
            ExpressionType.Quote => NodeType.Quote,

            // 条件与空值
            ExpressionType.Conditional => NodeType.Conditional,
            ExpressionType.Coalesce => NodeType.Coalesce,

            // 赋值与复合赋值
            ExpressionType.Assign => NodeType.Assign,
            ExpressionType.AddAssign => NodeType.AddAssign,
            ExpressionType.AddAssignChecked => NodeType.AddAssignChecked,
            ExpressionType.SubtractAssign => NodeType.SubtractAssign,
            ExpressionType.SubtractAssignChecked => NodeType.SubtractAssignChecked,
            ExpressionType.MultiplyAssign => NodeType.MultiplyAssign,
            ExpressionType.MultiplyAssignChecked => NodeType.MultiplyAssignChecked,
            ExpressionType.DivideAssign => NodeType.DivideAssign,
            ExpressionType.ModuloAssign => NodeType.ModuloAssign,
            ExpressionType.AndAssign => NodeType.AndAssign,
            ExpressionType.OrAssign => NodeType.OrAssign,
            ExpressionType.ExclusiveOrAssign => NodeType.ExclusiveOrAssign,
            ExpressionType.LeftShiftAssign => NodeType.LeftShiftAssign,
            ExpressionType.RightShiftAssign => NodeType.RightShiftAssign,
            ExpressionType.PowerAssign => NodeType.PowerAssign,

            // 自增/自减
            ExpressionType.PreIncrementAssign => NodeType.PreIncrementAssign,
            ExpressionType.PreDecrementAssign => NodeType.PreDecrementAssign,
            ExpressionType.PostIncrementAssign => NodeType.PostIncrementAssign,
            ExpressionType.PostDecrementAssign => NodeType.PostDecrementAssign,
            ExpressionType.Increment => NodeType.Increment,
            ExpressionType.Decrement => NodeType.Decrement,

            // 异常与流程
            ExpressionType.Throw => NodeType.Throw,
            ExpressionType.Try => NodeType.Try,
            ExpressionType.Goto => NodeType.Goto,
            ExpressionType.Label => NodeType.Label,
            ExpressionType.Loop => NodeType.Loop,
            ExpressionType.Switch => NodeType.Switch,

            // 块与作用域
            ExpressionType.Block => NodeType.Block,
            ExpressionType.RuntimeVariables => NodeType.RuntimeVariables,
            ExpressionType.DebugInfo => NodeType.DebugInfo,

            // 动态与扩展
            ExpressionType.Dynamic => NodeType.Dynamic,
            ExpressionType.Extension => NodeType.Extension,

            // 其他
            ExpressionType.Unbox => NodeType.Unbox,

            _ => throw new NotSupportedException($"未映射的 ExpressionType: {t}")
        };
        #endregion
    }
}
