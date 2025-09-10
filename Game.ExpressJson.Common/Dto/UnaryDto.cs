namespace Game.ExpressJson.Common.Dto
{
    public sealed class UnaryDto : ExpressionDto
    {
        public ExpressionDto Operand { get; set; } = default!;
        public string? Method { get; set; }        // 运算符重载方法名（可选）
    }
}
