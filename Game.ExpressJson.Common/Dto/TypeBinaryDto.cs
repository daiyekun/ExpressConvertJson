namespace Game.ExpressJson.Common.Dto
{
    public sealed class TypeBinaryDto : ExpressionDto
    {
        public ExpressionDto Expression { get; set; } = default!;
        public string TypeOperand { get; set; } = default!; // TypeOperand.FullName
    }
}
