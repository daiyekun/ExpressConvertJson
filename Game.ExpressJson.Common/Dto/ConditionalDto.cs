namespace Game.ExpressJson.Common.Dto
{
    public sealed class ConditionalDto : ExpressionDto
    {
        public ExpressionDto Test { get; set; } = default!;
        public ExpressionDto IfTrue { get; set; } = default!;
        public ExpressionDto IfFalse { get; set; } = default!;
    }
}
