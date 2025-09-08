using ConsoleApp_ExpressJSon.System.text.Jsontool;

namespace ConsoleApp_ExpressJSon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("begin=======================================");
            //方式一：使用类库Serialize.Linq
            //SerializeLinqTest.Test();
            //方式二：使用 System.Text.Json 定义一个DTO 定义系列化器自己写
            SystemTextJsonTest.Test();

            Console.WriteLine("end=========================================");
        }
    }
}
