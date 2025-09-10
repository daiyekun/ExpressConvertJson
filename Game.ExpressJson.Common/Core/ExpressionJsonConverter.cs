using Game.ExpressJson.Common.Dto;
using System;
using System.Linq.Expressions;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Game.ExpressJson.Common.Core
{
    /// <summary>
    /// 对外 Expression转化成Json
    /// </summary>
    public static class ExpressionJsonConverter
    {
        private static readonly JsonSerializerOptions Options = new()
        {
            IgnoreReadOnlyProperties = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            // 仅调试时临时用：
            UnknownTypeHandling = JsonUnknownTypeHandling.JsonNode,
            Converters = { new PolymorphicConverter() }
        };

        /// <summary>
        /// 表达式转化成json
        /// </summary>
        /// <param name="node"></param>
        /// <returns></returns>
        public static string ToJson(Expression node) =>
            JsonSerializer.Serialize(new ExpressionToDtoConverter().Convert(node), Options);

        /// <summary>
        /// json转化成表达式
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static Expression FromJson(string json) =>
            new DtoToExpressionConverter().Read(JsonSerializer.Deserialize<ExpressionDto>(json, Options)!);

        /// <summary>
        /// 转化成对于委托函数
        /// </summary>
        /// <typeparam name="TDelegate"></typeparam>
        /// <param name="json"></param>
        /// <returns></returns>
        public static TDelegate FromJson<TDelegate>(string json) where TDelegate : Delegate =>
            (TDelegate)((LambdaExpression)FromJson(json)).Compile();
    }
}
