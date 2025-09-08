using global::System.Linq.Expressions;
namespace ConsoleApp_ExpressJSon.System.text.Jsontool
{
    public sealed class ExpressionWriter : ExpressionVisitor
    {
        private readonly Stack<ExpressionDto> _stack = new();

        public ExpressionDto Write(Expression node)
        {
            Visit(node);
            return _stack.Pop();
        }

        private ExpressionDto Push(ExpressionDto dto)
        {
            _stack.Push(dto);
            return dto;
        }

        protected override Expression VisitLambda<T>(Expression<T> node)
        {
            var dto = new ExpressionDto
            {
                NodeType = Map(node.NodeType),
                TypeName = node.Type.FullName,
                Parameters = [.. node.Parameters.Select(p => new ParameterDto
                {
                    Name = p.Name!,
                    TypeName = p.Type.FullName!,
                    IsByRef = p.IsByRef
                })],
            };
            Visit(node.Body);
            dto.Body = _stack.Pop();
            return Push(dto);
        }

        protected override Expression VisitBinary(BinaryExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = Map(node.NodeType),
                TypeName = node.Type.FullName
            };
            Visit(node.Left);
            dto.Left = _stack.Pop();
            Visit(node.Right);
            dto.Right = _stack.Pop();
            return Push(dto);
        }

        protected override Expression VisitConstant(ConstantExpression node)
        {
            return Push(new ExpressionDto
            {
                NodeType = NodeType.Constant,
                TypeName = node.Type.FullName,
                Value = node.Value
            });
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return Push(new ExpressionDto
            {
                NodeType = NodeType.Parameter,
                TypeName = node.Type.FullName,
                Name = node.Name
            });
        }

        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = NodeType.Call,
                TypeName = node.Type.FullName,
                Name = node.Method.Name,
                Arguments = []
            };
            if (node.Object != null)
            {
                Visit(node.Object);
                dto.Object = _stack.Pop();
            }
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                dto.Arguments.Add(_stack.Pop());
            }
            return Push(dto);
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = NodeType.MemberAccess,
                TypeName = node.Type.FullName,
                MemberName = node.Member.Name
            };
            if (node.Expression != null)
            {
                Visit(node.Expression);
                dto.Object = _stack.Pop();
            }
            return Push(dto);
        }

        protected override Expression VisitUnary(UnaryExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = Map(node.NodeType),
                TypeName = node.Type.FullName
            };
            Visit(node.Operand);
            dto.Operand = _stack.Pop();
            return Push(dto);
        }

        protected override Expression VisitConditional(ConditionalExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = NodeType.Conditional,
                TypeName = node.Type.FullName
            };
            Visit(node.Test);
            dto.Test = _stack.Pop();
            Visit(node.IfTrue);
            dto.IfTrue = _stack.Pop();
            Visit(node.IfFalse);
            dto.IfFalse = _stack.Pop();
            return Push(dto);
        }

        protected override Expression VisitNew(NewExpression node)
        {
            var dto = new ExpressionDto
            {
                NodeType = NodeType.New,
                TypeName = node.Type.FullName,
                Arguments = []
            };
            foreach (var arg in node.Arguments)
            {
                Visit(arg);
                dto.Arguments.Add(_stack.Pop());
            }
            return Push(dto);
        }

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
    }

}
