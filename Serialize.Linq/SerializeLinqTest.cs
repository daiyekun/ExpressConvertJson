using ConsoleApp_ExpressJSon.Serialize.Linq.model;
using System.Linq.Expressions;

namespace ConsoleApp_ExpressJSon.Serialize.Linq
{
    /// <summary>
    /// 使用Serialize.Linq 测试代码
    /// </summary>
    public class SerializeLinqTest
    {
        public static void Test()
        {
            Console.WriteLine("基础测试1：Expression<Func<int, bool>> expression = num => num < 5");
            Expression<Func<int, bool>> expression = num => num < 5;
            var json = SerializeLinqUtiltiy.ToJson(expression);
            Console.WriteLine(json);
            var exp1 = SerializeLinqUtiltiy.Deserialize<Expression<Func<int, bool>>>(json);
            var tx = exp1.Compile();
            var func = (Func<int, bool>)exp1.Compile();
            var res = func(3);
            Console.WriteLine($"调用反系列化执行结果：{res}");

            Console.WriteLine();
            Console.WriteLine("测试2： Expression<Func<User, bool>> expression2 = x => x.Name == \"张山\"");
            Expression<Func<User, bool>> expression2 = x => x.Name == "张山";
            var json2 = SerializeLinqUtiltiy.ToJson(expression2);
            Console.WriteLine(json2);

            //var exp2 = SerializeLinqUtiltiy.Deserialize(json);

            //Console.WriteLine(exp2.ToString());
        }
    }
}
