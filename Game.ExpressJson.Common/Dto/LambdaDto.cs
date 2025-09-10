using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class LambdaDto : ExpressionDto
    {
        public List<ParameterDto> Parameters { get; set; } = new List<ParameterDto>();
        public ExpressionDto Body { get; set; }
    }
}
