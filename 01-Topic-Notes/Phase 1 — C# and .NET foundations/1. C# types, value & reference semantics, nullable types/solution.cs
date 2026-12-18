namespace NullableTypes
{
    
    public class Program
    {
        public static void Main(string[] args)
        {
            int a = 10;
            double b = 12.54;
            decimal c = 534.654m;
            bool d = true;
            char e = 'c';

            int intResult = 10/3;
            double doubleResult = 10.0/3.0;

            Console.WriteLine("----------- Exercise 1 — Type representation and behaviour -----------");
            Console.WriteLine($"a: {a}");
            Console.WriteLine($"b: {b}");
            Console.WriteLine($"c: {c}");
            Console.WriteLine($"d: {d}");
            Console.WriteLine($"e: {e}");
            Console.WriteLine($"intResult: {intResult}");
            Console.WriteLine($"doubleResult: {doubleResult}");




            Console.WriteLine("\n----------- Exercise 2 — Value vs reference semantics -----------");

            int x = 10;
            int y = x;
            y = 100;
            Console.WriteLine($"x: {x}");
            Console.WriteLine($"y: {y}");

            Employee emp1 = new Employee{Name = "ram"};
            Employee emp2 = emp1;
            emp2.Name = "shyam";
            Console.WriteLine($"emp1.Name: {emp1.Name}");
            Console.WriteLine($"emp2.Name: {emp2.Name}");

            emp2 = new Employee{Name = "ghanshyam"};
            Console.WriteLine("Assigning new object to emp2");
            Console.WriteLine($"emp1.Name: {emp1.Name}");
            Console.WriteLine($"emp2.Name: {emp2.Name}");







            Console.WriteLine("\n----------- Exercise 3 — Nullable types and operators -----------");

            int? a3 = null;
            decimal? b3 = null;
            string? c3 = null;
            // c3 = "Hello World";
            Console.WriteLine($"Has a3 value?: {a3.HasValue}");
            Console.WriteLine($"Has b3 value?: {b3.HasValue}");
            // Console.WriteLine($"Has c3 value?: {!c3?.Equals(null) ?? false}");
            Console.WriteLine($"Has c3 value?: {c3 != null}");


            a3 ??= 10;
            int? value = c3?.Length;
            string result = c3 ?? "default value";

            Console.WriteLine($"a3: {a3}");
            Console.WriteLine($"value: {value}");
            Console.WriteLine($"result: {result}");










            Console.WriteLine("\n----------- Exercise 4 — Boxing, conversions and casting -----------");

            int num1 = 10;
            object obj1 = num1;
            int num2 = (int)obj1;
            Console.WriteLine($"num1: {num1}");
            Console.WriteLine($"obj11: {obj1}, Type: {obj1.GetType()}");
            Console.WriteLine($"num2: {num2}");


            long l1 = num1;
            double d1 = 10.45;
            int num3 = (int)d1;
            Console.WriteLine($"l1: {l1}");
            Console.WriteLine($"d1: {d1}");
            Console.WriteLine($"num3: {num3}");


            string s1 = "123";
            string s2 = "abc";

            if(int.TryParse(s1, out int num4))
            {
                Console.WriteLine($"num4: {num4}");
            }
            else 
            {
                Console.WriteLine("Invalid Conversion");
            }

            if(int.TryParse(s2, out int num5))
            {
                Console.WriteLine($"num5: {num5}");
            }
            else 
            {
                Console.WriteLine("Invalid Conversion");
            }


            // comback to this after oops completion.

            // Employee emp11 = new Employee{Name = "ram"};
            // Manager mng11 = new Manager{Name = "shyam", ManagerName = "mng1"};
            // Manager mng12 = new Manager{Name = "shyam"};

            // // upcasting: derived to base class.
            // Employee emp14 = mng11;
            // Employee emp15 = mng12;
            // Console.WriteLine($"Employee Name: {emp14.Name}");
            // Console.WriteLine($"Employee Name: {emp15.Name}");

            // // downcasting: base class to derived class.
            // Employee emp12 = new Manager{Name = "ghanshyam", ManagerName = "mng2"};
            // Manager mng13 = (Manager)emp12;


            // if(emp12 is Manager mng14)
            // {
            //     Console.WriteLine($"Manager Name: {mng14.ManagerName}");
            // }


        }
    }


    public class Employee
    {
        public string Name {get; set;} = string.Empty;
        public decimal? Salary {get; set;}
        public string? Department {get; set;}
    }

    public class Manager : Employee
    {
        public string? ManagerName {get; set;} = string.Empty;
    }
}
