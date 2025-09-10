using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class MethodCallDto : ExpressionDto
    {
        public ExpressionDto? Object { get; set; }        // 实例方法；静态为 null
        public string MethodName { get; set; } = default!;
        public string DeclaringType { get; set; } = default!; // 避免重载歧义
        public IReadOnlyList<ExpressionDto> Arguments { get; set; } = Array.Empty<ExpressionDto>();
        public IReadOnlyList<string>? GenericArgs { get; set; } // 泛型方法实参
    }
}
