namespace Game.ExpressJson.Common.Dto
{
    /// <summary>
    /// 常量节点 DTO
    /// </summary>
    public sealed class ConstantDto : ExpressionDto
    {
        /// <summary>
        /// 存储原始值；JsonSerializer 会自动处理基元类型、string、null、枚举、数组等。
        /// 对非基元类型（如闭包对象）会序列化为 JsonElement，反序列化时再根据 TypeName 还原。
        /// </summary>
        public object? Value { get; set; }
    }
}
