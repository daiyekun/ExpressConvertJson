using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class ListInitDto : ExpressionDto
    {
        public NewDto NewExpression { get; set; } = default!;
        public IReadOnlyList<ElementInitDto> Initializers { get; set; } = Array.Empty<ElementInitDto>();
    }

    public sealed class ElementInitDto
    {
        public string AddMethod { get; set; } = default!;
        public IReadOnlyList<ExpressionDto> Arguments { get; set; } = Array.Empty<ExpressionDto>();
    }
}
