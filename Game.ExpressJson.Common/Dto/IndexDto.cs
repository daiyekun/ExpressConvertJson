using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class IndexDto : ExpressionDto
    {
        public ExpressionDto Object { get; set; } = default!;
        public IReadOnlyList<ExpressionDto> Arguments { get; set; } = Array.Empty<ExpressionDto>();
        public string? IndexerName { get; set; } // 默认 Item
    }
}
