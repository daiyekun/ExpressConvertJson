using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class InvocationDto : ExpressionDto
    {
        public ExpressionDto Expression { get; set; } = default!;
        public IReadOnlyList<ExpressionDto> Arguments { get; set; } = Array.Empty<ExpressionDto>();
    }
}
