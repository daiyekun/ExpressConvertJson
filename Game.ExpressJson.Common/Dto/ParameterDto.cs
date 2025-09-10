namespace Game.ExpressJson.Common.Dto
{
    public sealed class ParameterDto : ExpressionDto
    {
        public string Name { get; set; }
        public bool IsByRef { get; set; }
    }
}
