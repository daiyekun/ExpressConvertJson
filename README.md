项目主要是用来解决表达式目录树转化成JSON。JSON 转化成目录树 并且可以调用

具体看单元测试
using Game.ExpressJson.Common.Core;
using System.Linq.Expressions;
using Xunit.Abstractions;

namespace TestExpressToJson
{
    public class ExpressConvertJsonUnitTest(ITestOutputHelper testOutputHelper)
    {
        private readonly ITestOutputHelper _testOutputHelper = testOutputHelper;

        /// <summary>
        /// 测试一般表达式
        /// </summary>
        [Fact]
        public void CommonTest()
        {
            Expression<Func<int, int>> expr = x => x * x + 1;
            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine("Expression<Func<int, int>> expr = x => x * x + 1 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<int, int>>(json);
            var res = del(5);
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.Equal(26, res);
        }

        [Fact]
        public void CommonUserTest()
        {
            Expression<Func<User, bool>> expr = x => x.Name == "张山";
            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine("Expression<Func<User, bool>> expr = x => x.Name == \"张山\" 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<User, bool>>(json);
            var res = del(new User { Id = 0, Name = "张山" });
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.True(res);
        }

        /// <summary>
        /// 测试lambda表达式组合
        /// </summary>
        [Fact]
        public void TestLambda()
        {
            Expression<Func<int, int, int>> expr = (a, b) => a + b * 2;

            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine(" Expression<Func<int, int, int>> expr = (a, b) => a + b * 2 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<int, int, int>>(json);
            var res = del(2, 3);
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.Equal(8, res);
        }

        /// <summary>
        /// 测试条件运算符
        /// </summary>
        [Fact]
        public void Test5_Conditional()
        {
            Expression<Func<int, string>> expr = x => x > 0 ? "pos" : "neg";

            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine(" Expression<Func<int, string>> expr = x => x > 0 ? \"pos\" : \"neg\" 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<int, string>>(json);
            var res = del(0);
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.Equal("neg", res);
        }

        /// <summary>
        /// 方法调用（静态 + 实例）
        /// </summary>
        [Fact]
        public void Test3_MethodCall()
        {
            Expression<Func<string, bool>> expr = s => string.IsNullOrEmpty(s);

            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine(" Expression<Func<string, bool>> expr = s => string.IsNullOrEmpty(s) 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<string, bool>>(json);
            var res = del("");
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.True(res);
        }

        /// <summary>
        /// 测试参数，其实第一种已经包含
        /// </summary>
        [Fact]
        public void Test2_Parameter()
        {
            Expression<Func<int, int>> expr = x => x;

            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine(" Expression<Func<int, int>> expr = x => x 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<int, int>>(json);
            var res = del(1);
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.Equal(1, res);
        }

        /// <summary>
        /// 测试参数，其实第一种已经包含
        /// </summary>
        [Fact]
        public void Test1_Constant()
        {
            Expression<Func<int>> expr = () => 1;

            string json = ExpressionJsonConverter.ToJson(expr);
            _testOutputHelper.WriteLine(" Expression<Func<int>> expr = () => 1 表达式输出结果：");
            _testOutputHelper.WriteLine(json);
            _testOutputHelper.WriteLine("==================================================================");
            var del = ExpressionJsonConverter.FromJson<Func<int>>(json);
            var res = del();
            _testOutputHelper.WriteLine($"表达计算结果：{res}");
            Assert.Equal(1, res);
        }
    }
}

最终封装一个类库Game.ExpressJson.Common 供大家调用。未来兼容更多版本类库使用版本netstandard2.1 。可以应用到netstandard2.1 .net5+

可以直接nuget搜索 "Dev.ExpressJson" .因为已经发布成nuget包了
