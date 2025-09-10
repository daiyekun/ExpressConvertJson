namespace Game.ExpressJson.Common.Dto
{
    public sealed class LoopDto : ExpressionDto
    {
        public ExpressionDto Body { get; set; } = default!;
        public LabelTargetDto? BreakLabel { get; set; }
        public LabelTargetDto? ContinueLabel { get; set; }
    }
}
