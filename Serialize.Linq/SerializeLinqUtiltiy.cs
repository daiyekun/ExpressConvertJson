using Serialize.Linq.Serializers;
using System.Linq.Expressions;
using JsonSerializer = Serialize.Linq.Serializers.JsonSerializer;

namespace ConsoleApp_ExpressJSon.Serialize.Linq
{
    public partial class SerializeLinqUtiltiy
    {
        private static ExpressionSerializer serializer;
        static SerializeLinqUtiltiy()
        {
            serializer = new ExpressionSerializer(new JsonSerializer());
        }

        public static string ToJson(Expression expression)
        {
            return serializer.SerializeText(expression);
        }

        public static Expression? Deserialize(string json)
        {
            return serializer.DeserializeText(json);
        }

        public static T Deserialize<T>(string json)
            where T : Expression
        {
            var expression = serializer.DeserializeText(json);
            if (expression is T typedExpression)
            {
                return typedExpression;
            }
            throw new InvalidCastException("无法将反序列化的表达式转换为指定的类型");
        }

    }
}
