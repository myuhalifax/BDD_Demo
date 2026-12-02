// ============================================================
// C# fundamentals practice - console program
// Open CSharpPractice.csproj in Visual Studio and press F5 to run
// Each section demonstrates one concept; compare the console output as you learn
// ============================================================
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CSharpPractice
{
    class Program
    {
        // async Main: supports await, the usual async/await pattern
        static async Task Main(string[] args)
        {
            Section("1. Variables, types, string interpolation");
            int age = 30;                     // Value type
            double salary = 40.0;             // Floating-point number
            bool isRemote = true;             // Bool
            string name = "Alex";            // Reference type
            var city = "Toronto";             // var: the compiler infers the type
            const int HoursPerWeek = 40;      // Constant, cannot be changed
            Console.WriteLine($"Hi, I'm {name}, {age} years old, live in {city}.");
            Console.WriteLine($"Remote: {isRemote}, Rate: ${salary}/hr x {HoursPerWeek}h");

            Section("2. String operations");
            string s = "hello";
            // Reverse a string: Reverse() returns IEnumerable<char>, so call ToArray() before new string
            string reversed = new string(s.Reverse().ToArray());
            Console.WriteLine($"Reverse of {s} is {reversed}");
            Console.WriteLine($"Contains 'ell': {s.Contains("ell")}, Length: {s.Length}");
            Console.WriteLine($"ToUpper: {s.ToUpper()}, Substring(1,3): {s.Substring(1, 3)}");
            // Build a JSON request body: escape quotes with \". Same string-building you do in automation code every day
            int id = 123;
            string json = "{\"name\": \"" + name + "\", \"id\": " + id + "}";
            Console.WriteLine($"JSON: {json}");
            // Split + Join
            string csv = "Selenium,C#,Playwright,SQL";
            string[] skills = csv.Split(',');
            Console.WriteLine("Skills: " + string.Join(" | ", skills));

            Section("3. Arrays, List, Dictionary");
            int[] arr = { 5, 12, 3, 20, 8 };
            var numbers = new List<int> { 5, 12, 3, 20, 8 };
            numbers.Add(15);                  // Add an element
            numbers.Remove(3);                // Remove an element
            Console.WriteLine($"List count: {numbers.Count}, Max: {numbers.Max()}, Sum: {numbers.Sum()}");
            // Dictionary: word-frequency count
            var counts = new Dictionary<string, int>();
            foreach (var word in new[] { "a", "b", "a" })
            {
                if (counts.ContainsKey(word)) counts[word]++;
                else counts[word] = 1;
            }
            foreach (var kv in counts)
                Console.WriteLine($"Word '{kv.Key}' appears {kv.Value} time(s)");

            Section("4. Loops: for / foreach / while");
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

            Section("5. LINQ (Where / OrderBy / Select)");
            var big = numbers.Where(n => n > 10).OrderBy(n => n).ToList();
            Console.WriteLine("Numbers > 10, sorted: " + string.Join(", ", big));
            var doubled = numbers.Select(n => n * 2).ToList();
            Console.WriteLine("Doubled: " + string.Join(", ", doubled));
            Console.WriteLine($"Any > 100? {numbers.Any(n => n > 100)}");
            Console.WriteLine($"First > 10: {numbers.First(n => n > 10)}");

            Section("6. Methods: parameters, return values, overloading, optional parameters");
            Console.WriteLine($"Add(3, 4) = {Add(3, 4)}");
            Console.WriteLine($"Add(3, 4, 5) = {Add(3, 4, 5)} (Overloading: same method name, different parameters)");
            Console.WriteLine($"Greet() = {Greet()}");
            Console.WriteLine($"Greet(\"Sara\") = {Greet("Sara")} (Optional parameters have default values)");

            Section("7. OOP: encapsulation / inheritance / polymorphism / abstraction");
            var tester = new Tester("Alex", 8);       // Derived class
            var manager = new QaManager("Sara", 10);   // Another derived class
            tester.Introduce();                        // Polymorphism: same method name, different behavior
            manager.Introduce();
            Console.WriteLine($"Tester level: {tester.Level} (Encapsulation: fields are private, properties are public)");

            Section("8. Interfaces + abstract classes");
            IAutomation auto = new SeleniumTest();     // An interface reference points to the implementing class
            auto.RunTest("Login test");
            Shape shape = new Circle(5);               // An abstract-class reference points to the subclass
            Console.WriteLine($"Circle area: {shape.Area():F2}");

            Section("9. Exception handling: try / catch / finally");
            try
            {
                int zero = 0;
                int result = 10 / zero;                // This throws DivideByZeroException
                Console.WriteLine(result);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Caught error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("finally always runs — typically used to close the browser / release resources");
            }

            Section("10. Null handling: ? and ??");
            string? nickname = null;                   // Nullable string
            string display = nickname ?? "No nickname"; // ??: if null, use the default value on the right
            Console.WriteLine($"Nickname: {display}");
            Console.WriteLine($"Nickname length: {nickname?.Length ?? 0} (? . does not throw when null)");

            Section("11. async / await (asynchronous — e.g. waiting for an API response)");
            string apiResult = await FakeApiCallAsync();
            Console.WriteLine($"API returned: {apiResult}");

            Section("12. Mini exercise: FizzBuzz (a classic exercise)");
            for (int i = 1; i <= 15; i++)
            {
                if (i % 15 == 0) Console.Write("FizzBuzz ");
                else if (i % 3 == 0) Console.Write("Fizz ");
                else if (i % 5 == 0) Console.Write("Buzz ");
                else Console.Write($"{i} ");
            }
            Console.WriteLine();

            Console.WriteLine("\nAll done! Press any key to exit...");
            Console.ReadKey();
        }

        static void Section(string title)
        {
            Console.WriteLine($"\n===== {title} =====");
        }

        // Method overloading: same name, different number of parameters
        static int Add(int a, int b) => a + b;
        static int Add(int a, int b, int c) => a + b + c;

        // Optional parameter: callers may omit it
        static string Greet(string who = "World") => $"Hello, {who}!";

        // async method: simulates an API call with a 500 ms delay
        static async Task<string> FakeApiCallAsync()
        {
            await Task.Delay(500);
            return "{\"status\": \"ok\"}";
        }
    }

    // ===== OOP section =====

    // Base class: encapsulation — Name and Level are public properties, internal fields are private
    class Person
    {
        public string Name { get; set; }        // Property
        public int Level { get; private set; }  // private set: readable from outside, not writable

        public Person(string name, int level)
        {
            Name = name;
            Level = level;
        }

        // virtual: allows subclasses to override (the basis of polymorphism)
        public virtual void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}.");
        }
    }

    // Inheritance: Tester inherits Person
    class Tester : Person
    {
        public Tester(string name, int level) : base(name, level) { }

        // override: replaces the base-class method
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

    // Interface: defines method signatures only, no implementation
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

    // Abstract class: cannot be instantiated directly; subclasses must implement the abstract methods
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
