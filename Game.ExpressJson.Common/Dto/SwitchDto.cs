using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class SwitchDto : ExpressionDto
    {
        public ExpressionDto SwitchValue { get; set; } = default!;
        public IReadOnlyList<SwitchCaseDto> Cases { get; set; } = Array.Empty<SwitchCaseDto>();
        public ExpressionDto? DefaultBody { get; set; }
        public string? Comparison { get; set; } // 自定义比较方法
    }

    public sealed class SwitchCaseDto
    {
        public IReadOnlyList<ExpressionDto> TestValues { get; set; } = Array.Empty<ExpressionDto>();
        public ExpressionDto Body { get; set; } = default!;
    }
}
