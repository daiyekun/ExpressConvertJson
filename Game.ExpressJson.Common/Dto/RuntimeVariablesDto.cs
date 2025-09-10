using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class RuntimeVariablesDto : ExpressionDto
    {
        public IReadOnlyList<ParameterDto> Variables { get; set; } = Array.Empty<ParameterDto>();
    }
}
