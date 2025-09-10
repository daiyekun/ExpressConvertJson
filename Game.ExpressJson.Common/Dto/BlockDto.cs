using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class BlockDto : ExpressionDto
    {
        public IReadOnlyList<ParameterDto> Variables { get; set; } = Array.Empty<ParameterDto>();
        public IReadOnlyList<ExpressionDto> Expressions { get; set; } = Array.Empty<ExpressionDto>();
        public ExpressionDto? Result { get; set; } // 最后一个表达式
    }
}
