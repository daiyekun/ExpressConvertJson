using System;
using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    public sealed class MemberInitDto : ExpressionDto
    {
        public NewDto NewExpression { get; set; } = default!;
        public IReadOnlyList<MemberBindingDto> Bindings { get; set; } = Array.Empty<MemberBindingDto>();
    }
    public abstract class MemberBindingDto
    {

    }

    public sealed class AssignmentDto : MemberBindingDto
    {
        public string MemberName { get; set; } = default!;
        public ExpressionDto Expression { get; set; } = default!;
    }

    public sealed class MemberListDto : MemberBindingDto
    {
        public string MemberName { get; set; } = default!;
        public IReadOnlyList<ElementInitDto> Initializers { get; set; } = Array.Empty<ElementInitDto>();
    }

    public sealed class MemberMemberDto : MemberBindingDto
    {
        public string MemberName { get; set; } = default!;
        public IReadOnlyList<MemberBindingDto> Bindings { get; set; } = Array.Empty<MemberBindingDto>();
    }
}
