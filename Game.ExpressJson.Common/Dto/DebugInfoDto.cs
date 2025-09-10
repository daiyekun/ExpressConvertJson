namespace Game.ExpressJson.Common.Dto
{
    public sealed class DebugInfoDto : ExpressionDto
    {
        public string DocumentName { get; set; } = default!;
        public int StartLine { get; set; }
        public int StartColumn { get; set; }
        public int EndLine { get; set; }
        public int EndColumn { get; set; }
    }
}
