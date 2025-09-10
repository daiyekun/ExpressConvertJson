using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    /// <summary>
    /// ListBind 成员绑定 DTO（对应 MemberListBinding）
    /// </summary>
    public sealed class ListBindingDto : MemberBindingDto
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="memberName"></param>
        /// <param name="initializers"></param>
        public ListBindingDto(string memberName, IList<ElementInitDto> initializers)
        {
            MemberName = memberName;
            Initializers = initializers;
        }
        /// <summary>
        /// 目标成员名称（一般为 List&lt;T&gt; 类型的属性）
        /// </summary>
        public string MemberName { get; set; } = string.Empty;

        /// <summary>
        /// 元素初始化列表（每个元素对应一次 Add/AddRange 调用）
        /// </summary>
        public IList<ElementInitDto> Initializers { get; set; } = new List<ElementInitDto>();
    }


}
