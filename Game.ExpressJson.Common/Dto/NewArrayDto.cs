using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class NewArrayDto : ExpressionDto
    {
        public NewArrayType ArrayType { get; set; } // Init / Bounds
        public IReadOnlyList<ExpressionDto> Expressions { get; set; } = Array.Empty<ExpressionDto>();
    }

    public enum NewArrayType { Init, Bounds }
}
