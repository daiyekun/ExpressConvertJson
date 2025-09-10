namespace Game.ExpressJson.Common.Dto
{
    public sealed class LabelDto : ExpressionDto
    {
        public LabelTargetDto Target { get; set; } = default!;
        public ExpressionDto? DefaultValue { get; set; }
    }
    public sealed class LabelTargetDto
    {
        public string Name { get; set; } = default!;
        public string TypeName { get; set; } = default!;
    }
}
