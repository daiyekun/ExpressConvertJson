using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class TryDto : ExpressionDto
    {
        public ExpressionDto Body { get; set; } = default!;
        public IList<CatchDto> Handlers { get; set; } = new List<CatchDto>();
        public ExpressionDto? Finally { get; set; }
        public ExpressionDto? Fault { get; set; }
    }

    /// <summary>
    /// try/catch 中的单个 catch 子句 DTO
    /// </summary>
    public sealed class CatchDto
    {
        /// <summary>
        /// 捕获异常类型 FullName；为 null 时表示 catch all
        /// </summary>
        public string? TestTypeName { get; set; }

        /// <summary>
        /// 异常变量（可选）；为 null 时表示没有变量
        /// </summary>
        public ParameterDto? Variable { get; set; }

        /// <summary>
        /// catch 子句体表达式
        /// </summary>
        public ExpressionDto Body { get; set; } = default!;
    }
}
