namespace Game.ExpressJson.Common.Dto
{
    public sealed class ArrayLengthDto : ExpressionDto
    {
        public ExpressionDto Operand { get; set; } = default!;
    }
}
