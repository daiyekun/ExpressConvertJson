using System.Linq.Expressions;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class GotoDto : ExpressionDto
    {
        public GotoExpressionKind Kind { get; set; } // Goto / Return / Break / Continue
        public LabelTargetDto Target { get; set; } = default!;
        public ExpressionDto? Value { get; set; }
    }
}
