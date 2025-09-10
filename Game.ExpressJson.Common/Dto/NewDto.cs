using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class NewDto : ExpressionDto
    {
        public string Constructor { get; set; } = default!; // ConstructorInfo.ToString() 或签名
        public string DeclaringType { get; set; } = default!;
        public IReadOnlyList<ExpressionDto> Arguments { get; set; } = Array.Empty<ExpressionDto>();
        public IReadOnlyList<MemberDto>? Members { get; set; } // 匿名类型成员映射
    }
}
