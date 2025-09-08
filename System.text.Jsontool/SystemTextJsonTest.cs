using ConsoleApp_ExpressJSon.Serialize.Linq.model;
using System.Linq.Expressions;

namespace ConsoleApp_ExpressJSon.System.text.Jsontool
{
    public class SystemTextJsonTest
    {
        public static void Test()
        {
            // 1. 构造一个表达式
            Expression<Func<int, int, int>> expr = (x, y) => x * y + (x - y);

            // 2. 序列化
            string json = ExpressionJsonUtility.ToJson(expr);
            Console.WriteLine("==== JSON ====");
            Console.WriteLine(json);

            // 3. 反序列化
            var lambda = ExpressionJsonUtility.FromJson<Func<int, int, int>>(json);

            // 4. 验证
            int result = lambda(8, 3);
            Console.WriteLine($"8*3+(8-3) = {result}");   // 29

            Expression<Func<User, bool>> expr2 = x => x.Name == "张山";

            string json2 = ExpressionJsonUtility.ToJson(expr2);
            Console.WriteLine("==== JSON2 ====");
            Console.WriteLine(json2);
        }
    }
}
