using global::System.Linq.Expressions;
using global::System.Text.Json;

namespace ConsoleApp_ExpressJSon.System.text.Jsontool
{
    /// <summary>
    /// 使用封装类
    /// </summary>
    public static class ExpressionJsonUtility
    {
        private static readonly JsonSerializerOptions _options = new()
        {
            WriteIndented = true,
            Converters = { new ExpressionDtoJsonConverter() }
        };

        public static string ToJson(Expression expr)
        {
            var dto = new ExpressionWriter().Write(expr);
            return JsonSerializer.Serialize(dto, _options);
        }

        public static Expression FromJson(string json)
        {
            var dto = JsonSerializer.Deserialize<ExpressionDto>(json, _options)!;
            return new ExpressionReader().Read(dto);
        }

        public static TDelegate FromJson<TDelegate>(string json) where TDelegate : Delegate
        {
            var expr = FromJson(json);
            return (TDelegate)((LambdaExpression)expr).Compile();
        }

    }
}
