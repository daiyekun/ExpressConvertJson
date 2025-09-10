namespace Game.ExpressJson.Common.Dto
{
    public sealed class QuoteDto : ExpressionDto
    {
        public ExpressionDto Operand { get; set; } = default!;
    }
}
