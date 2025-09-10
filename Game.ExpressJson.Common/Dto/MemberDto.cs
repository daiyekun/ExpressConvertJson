using System.Reflection;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class MemberDto : ExpressionDto
    {
        public ExpressionDto? Object { get; set; }        // 静态成员为 null
        public string MemberName { get; set; } = default!;
        public string DeclaringType { get; set; } = default!;
        public MemberTypes MemberType { get; set; } = MemberTypes.Property;
    }
}
