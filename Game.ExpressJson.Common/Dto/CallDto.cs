using System.Collections.Generic;

namespace Game.ExpressJson.Common.Dto
{
    /// <summary>
    /// 方法调用节点 DTO（实例/静态/泛型均适用）
    /// </summary>
    public sealed class CallDto : ExpressionDto
    {
        /// <summary>
        /// 实例对象；静态方法时为 null
        /// </summary>
        public ExpressionDto? Object { get; set; }

        /// <summary>
        /// 方法名称（不含泛型参数标注）
        /// </summary>
        public string MethodName { get; set; } = string.Empty;

        /// <summary>
        /// 声明类型 FullName，用于快速定位所在类型
        /// </summary>
        public string DeclaringType { get; set; } = string.Empty;

        /// <summary>
        /// 方法签名（MethodInfo.ToString()），可唯一匹配重载
        /// </summary>
        public string MethodSig { get; set; } = string.Empty;

        /// <summary>
        /// 实参表达式列表
        /// </summary>
        public IList<ExpressionDto> Arguments { get; set; } = new List<ExpressionDto>();

        /// <summary>
        /// 泛型方法实参类型 FullName 列表；非泛型方法时为 null
        /// </summary>
        public IList<string>? GenericArgs { get; set; }
    }
}
