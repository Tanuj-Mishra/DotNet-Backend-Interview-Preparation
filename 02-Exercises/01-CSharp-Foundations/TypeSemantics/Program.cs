Console.WriteLine("---------- Excercise 1 ----------");
int a = 10;
int b = a;
b = 20;
Console.WriteLine($"Value of a: {a}");
Console.WriteLine($"Value of b: {b}");




Console.WriteLine("\n---------- Excercise 2 ----------");

Employee emp1 = new Employee{Name = "Mohan"};
Employee emp2 = emp1;
emp2.Name = "Rohan";
Console.WriteLine($"Name of emp1: {emp1.Name}");
Console.WriteLine($"Name of emp2: {emp2.Name}");



Console.WriteLine("\n---------- Excercise 3 ----------");
Employee emp3 = new Employee { Name = "Rahul" };
Employee emp4 = emp3;

emp4.Name = "Amit";

emp4 = new Employee { Name = "Priya" };

Console.WriteLine($"Name of emp3: {emp3.Name}");
Console.WriteLine($"Name of emp4: {emp4.Name}");