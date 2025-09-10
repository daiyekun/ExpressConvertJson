namespace Game.ExpressJson.Common.Dto
{
    public sealed class BinaryDto : ExpressionDto
    {
        public ExpressionDto Left { get; set; } = default!;
        public ExpressionDto Right { get; set; } = default!;
        public string? Method { get; set; }        // 运算符重载
        public bool IsLiftedToNull { get; set; }  // 可空提升
    }
}
