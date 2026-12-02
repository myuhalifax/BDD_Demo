// ============================================================
// C# 面试知识点练习 - 控制台程序
// 用 Visual Studio 打开 CSharpInterviewPractice.csproj,按 F5 运行
// 每个小节演示一个知识点,运行后看控制台输出对照学习
// ============================================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpInterviewPractice
{
    class Program
    {
        // async Main: 支持 await, 面试常问 async/await
        static async Task Main(string[] args)
        {
            Section("1. 变量、类型、字符串插值");
            int age = 50;                     // 值类型
            double salary = 35.5;             // 浮点数
            bool isRemote = true;             // 布尔
            string name = "Derek";            // 引用类型
            var city = "Halifax";             // var 由编译器推断类型
            const int HoursPerWeek = 40;      // 常量, 不能改
            Console.WriteLine($"Hi, I'm {name}, {age} years old, live in {city}.");
            Console.WriteLine($"Remote: {isRemote}, Rate: ${salary}/hr x {HoursPerWeek}h");

            Section("2. 字符串操作 (面试高频)");
            string s = "hello";
            // 反转字符串: Reverse() 返回 IEnumerable<char>, 要 ToArray() 才能 new string
            string reversed = new string(s.Reverse().ToArray());
            Console.WriteLine($"Reverse of {s} is {reversed}");
            Console.WriteLine($"Contains 'ell': {s.Contains("ell")}, Length: {s.Length}");
            Console.WriteLine($"ToUpper: {s.ToUpper()}, Substring(1,3): {s.Substring(1, 3)}");
            // 拼 JSON 请求体: 引号要转义 \" , 这是你平时自动化代码里天天做的事
            int id = 123;
            string json = "{\"name\": \"" + name + "\", \"id\": " + id + "}";
            Console.WriteLine($"JSON: {json}");
            // Split + Join
            string csv = "Selenium,C#,Playwright,SQL";
            string[] skills = csv.Split(',');
            Console.WriteLine("Skills: " + string.Join(" | ", skills));

            Section("3. 数组、List、Dictionary");
            int[] arr = { 5, 12, 3, 20, 8 };
            var numbers = new List<int> { 5, 12, 3, 20, 8 };
            numbers.Add(15);                  // 加一个元素
            numbers.Remove(3);                // 删一个元素
            Console.WriteLine($"List count: {numbers.Count}, Max: {numbers.Max()}, Sum: {numbers.Sum()}");
            // Dictionary: 词频统计 (面试常考)
            var counts = new Dictionary<string, int>();
            foreach (var word in new[] { "a", "b", "a" })
            {
                if (counts.ContainsKey(word)) counts[word]++;
                else counts[word] = 1;
            }
            foreach (var kv in counts)
                Console.WriteLine($"Word '{kv.Key}' appears {kv.Value} time(s)");

            Section("4. 循环: for / foreach / while");
            int sum = 0;
            for (int i = 0; i < numbers.Count; i++) sum += numbers[i];
            Console.WriteLine($"Sum with for loop: {sum}");
            int evenCount = 0;
            foreach (var n in numbers)
                if (n % 2 == 0) evenCount++;
            Console.WriteLine($"Even numbers: {evenCount}");
            int countdown = 3;
            while (countdown > 0)
            {
                Console.WriteLine($"Countdown: {countdown}");
                countdown--;
            }

            Section("5. LINQ (面试必问: Where / OrderBy / Select)");
            var big = numbers.Where(n => n > 10).OrderBy(n => n).ToList();
            Console.WriteLine("Numbers > 10, sorted: " + string.Join(", ", big));
            var doubled = numbers.Select(n => n * 2).ToList();
            Console.WriteLine("Doubled: " + string.Join(", ", doubled));
            Console.WriteLine($"Any > 100? {numbers.Any(n => n > 100)}");
            Console.WriteLine($"First > 10: {numbers.First(n => n > 10)}");

            Section("6. 方法: 参数、返回值、重载、可选参数");
            Console.WriteLine($"Add(3, 4) = {Add(3, 4)}");
            Console.WriteLine($"Add(3, 4, 5) = {Add(3, 4, 5)} (重载: 同名方法, 参数不同)");
            Console.WriteLine($"Greet() = {Greet()}");
            Console.WriteLine($"Greet(\"Emma\") = {Greet("Emma")} (可选参数有默认值)");

            Section("7. 面向对象 OOP: 封装 / 继承 / 多态 / 抽象");
            var tester = new Tester("Derek", 8);       // 派生类
            var manager = new QaManager("Emma", 10);   // 另一个派生类
            tester.Introduce();                        // 多态: 同一个方法名, 不同表现
            manager.Introduce();
            Console.WriteLine($"Tester level: {tester.Level} (封装: 字段私有, 属性公开)");

            Section("8. 接口 interface + 抽象类");
            IAutomation auto = new SeleniumTest();     // 接口引用指向实现类
            auto.RunTest("Login test");
            Shape shape = new Circle(5);               // 抽象类引用指向子类
            Console.WriteLine($"Circle area: {shape.Area():F2}");

            Section("9. 异常处理 try / catch / finally");
            try
            {
                int zero = 0;
                int result = 10 / zero;                // 会抛 DivideByZeroException
                Console.WriteLine(result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Caught error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("finally 总会执行, 常用来关浏览器 / 释放资源");
            }

            Section("10. 空值处理: ? 和 ??");
            string? nickname = null;                   // 可空字符串
            string display = nickname ?? "No nickname"; // ?? : 为空时用右边的默认值
            Console.WriteLine($"Nickname: {display}");
            Console.WriteLine($"Nickname length: {nickname?.Length ?? 0} (? . 为空时不报错)");

            Section("11. async / await (异步, 比如等 API 返回)");
            string apiResult = await FakeApiCallAsync();
            Console.WriteLine($"API returned: {apiResult}");

            Section("12. 小练习: FizzBuzz (面试经典题)");
            for (int i = 1; i <= 15; i++)
            {
                if (i % 15 == 0) Console.Write("FizzBuzz ");
                else if (i % 3 == 0) Console.Write("Fizz ");
                else if (i % 5 == 0) Console.Write("Buzz ");
                else Console.Write($"{i} ");
            }
            Console.WriteLine();

            Console.WriteLine("\n全部跑完!按任意键退出...");
            Console.ReadKey();
        }

        static void Section(string title)
        {
            Console.WriteLine($"\n===== {title} =====");
        }

        // 方法重载: 同名, 参数个数不同
        static int Add(int a, int b) => a + b;
        static int Add(int a, int b, int c) => a + b + c;

        // 可选参数: 调用时可以不传
        static string Greet(string who = "World") => $"Hello, {who}!";

        // async 方法: 模拟调 API, 等 500 毫秒
        static async Task<string> FakeApiCallAsync()
        {
            await Task.Delay(500);
            return "{\"status\": \"ok\"}";
        }
    }

    // ===== OOP 部分 =====

    // 基类: 封装 - Name 和 Level 是公开属性, 内部字段私有
    class Person
    {
        public string Name { get; set; }        // 属性 (property)
        public int Level { get; private set; }  // private set: 外面只能读, 不能改

        public Person(string name, int level)
        {
            Name = name;
            Level = level;
        }

        // virtual: 允许子类重写 (多态的基础)
        public virtual void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}.");
        }
    }

    // 继承: Tester 继承 Person
    class Tester : Person
    {
        public Tester(string name, int level) : base(name, level) { }

        // override: 重写父类方法
        public override void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}, a QA Tester, skill level {Level}/10.");
        }
    }

    class QaManager : Person
    {
        public QaManager(string name, int level) : base(name, level) { }

        public override void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}, a QA Manager, skill level {Level}/10.");
        }
    }

    // 接口: 只定义方法签名, 不实现
    interface IAutomation
    {
        void RunTest(string testName);
    }

    class SeleniumTest : IAutomation
    {
        public void RunTest(string testName)
        {
            Console.WriteLine($"Running {testName} with Selenium...");
        }
    }

    // 抽象类: 不能直接 new, 子类必须实现抽象方法
    abstract class Shape
    {
        public abstract double Area();
    }

    class Circle : Shape
    {
        private double radius;
        public Circle(double r) { radius = r; }
        public override double Area() => Math.PI * radius * radius;
    }
}
