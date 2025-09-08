using global::System.Linq.Expressions;
using global::System.Reflection;

namespace ConsoleApp_ExpressJSon.System.text.Jsontool
{
    public sealed class ExpressionReader
    {
        private readonly Dictionary<string, ParameterExpression> _params = [];

        public Expression Read(ExpressionDto dto)
        {
            return ReadExpression(dto);
        }

        private Expression ReadExpression(ExpressionDto dto)
        {
            return dto.NodeType switch
            {
                NodeType.Lambda => ReadLambda(dto),
                NodeType.Constant => Expression.Constant(dto.Value, GetType(dto.TypeName!)),
                NodeType.Parameter => ReadParameter(dto),
                NodeType.Add => ReadBinary(dto, Expression.Add),
                NodeType.Subtract => ReadBinary(dto, Expression.Subtract),
                NodeType.Multiply => ReadBinary(dto, Expression.Multiply),
                NodeType.Divide => ReadBinary(dto, Expression.Divide),
                NodeType.Call => ReadMethodCall(dto),
                NodeType.MemberAccess => ReadMember(dto),
                NodeType.Convert => ReadUnary(dto, Expression.Convert),
                NodeType.Not => ReadUnary(dto, Expression.Not),
                NodeType.Conditional => ReadConditional(dto),
                NodeType.New => ReadNew(dto),
                _ => throw new NotSupportedException($"未实现 {dto.NodeType}")
            };
        }

        private Expression ReadNew(ExpressionDto dto)
        {
            var type = GetType(dto.TypeName!);
            var args = dto.Arguments!.Select(a => ReadExpression(a)).ToArray();
            var ctor = type.GetConstructor(args.Select(e => e.Type).ToArray())
                      ?? throw new MissingMethodException($"找不到构造函数 {type}");
            return Expression.New(ctor, args);
        }

        private Expression ReadConditional(ExpressionDto dto)
        {
            var test = ReadExpression(dto.Test!);
            var ifTrue = ReadExpression(dto.IfTrue!);
            var ifFalse = ReadExpression(dto.IfFalse!);
            return Expression.Condition(test, ifTrue, ifFalse);
        }

        private Expression ReadUnary(ExpressionDto dto, Func<Expression, Type, UnaryExpression> factory)
        {
            var operand = ReadExpression(dto.Operand!);
            var type = GetType(dto.TypeName!);
            return factory(operand, type);
        }

        private UnaryExpression ReadUnary(ExpressionDto dto, Func<Expression, UnaryExpression> unaryOperation)
        {
            var operand = ReadExpression(dto.Operand!);
            return unaryOperation(operand);
        }

        private Expression ReadMember(ExpressionDto dto)
        {
            Expression? obj = null;
            if (dto.Object != null) obj = ReadExpression(dto.Object);
            var type = obj?.Type ?? GetType(dto.TypeName!);
            var member = type.GetProperty(dto.MemberName!)
                       ?? (MemberInfo?)type.GetField(dto.MemberName!)
                       ?? throw new MissingMemberException(type.Name, dto.MemberName);
            return Expression.MakeMemberAccess(obj, member);
        }

        private Expression ReadMethodCall(ExpressionDto dto)
        {
            Expression? obj = null;
            if (dto.Object != null) obj = ReadExpression(dto.Object);
            var args = dto.Arguments!.Select(a => ReadExpression(a)).ToArray();
            var type = obj?.Type ?? GetType(dto.TypeName!);
            var method = type.GetMethod(dto.Name!, args.Select(a => a.Type).ToArray())
                      ?? throw new MissingMethodException(type.Name, dto.Name!);
            return Expression.Call(obj, method, args);
        }

        private Expression ReadBinary(ExpressionDto dto, Func<Expression, Expression, BinaryExpression> factory)
        {
            var left = ReadExpression(dto.Left!);
            var right = ReadExpression(dto.Right!);
            return factory(left, right);
        }

        private Expression ReadParameter(ExpressionDto dto)
        {
            var key = dto.Name!;
            if (_params.TryGetValue(key, out var p)) return p;
            var type = GetType(dto.TypeName!);
            p = Expression.Parameter(type, dto.Name);
            _params[key] = p;
            return p;
        }

        private Expression ReadLambda(ExpressionDto dto)
        {
            _params.Clear();
            var paramDtos = dto.Parameters!;
            var parameters = paramDtos.Select(pd =>
            {
                var type = GetType(pd.TypeName);
                var p = Expression.Parameter(type, pd.Name);
                _params[pd.Name] = p;
                return p;
            }).ToArray();
            var body = ReadExpression(dto.Body!);
            return Expression.Lambda(body, parameters);
        }

        private static Type GetType(string name)
        {
            var t = Type.GetType(name) ?? Type.GetType(name + ", System.Private.CoreLib");
            return t ?? throw new TypeLoadException($"找不到类型 {name}");
        }
    }

}
