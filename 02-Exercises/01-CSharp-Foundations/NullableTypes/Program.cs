Console.WriteLine("--------------- Exercise 1 ---------------");

int? age = null;
decimal? salary = null;
bool? isActive = null;

Console.WriteLine($"Null Data for Age: {age}, Salary: {salary}, Is Active: {isActive}");

age = 30;
salary = 50000.50m;
isActive = true;

Console.WriteLine($"Data after assignment Age: {age}, Salary: {salary}, Is Active: {isActive}");






Console.WriteLine("\n--------------- Exercise 2 ---------------");

string? employeeName = null;
int? employeAge = null;

Console.WriteLine($"Null data Employee Name: {employeeName}, Employee Age: {employeAge}");

employeeName ??= "unknown";
employeAge ??= 0;

Console.WriteLine($"Data after assignment Employee Name: {employeeName}, Employee Age: {employeAge}");





Console.WriteLine("\n--------------- Exercise 3 ---------------");
string? department = null;
Console.WriteLine($"Department Length before assignment: {department?.Length}");
department = "Engineering";
Console.WriteLine($"Department Length after assignment: {department?.Length}");


Console.WriteLine("\n--------------- Exercise 3 ---------------");
Employee emp1 = new Employee{Name = "ram", Salary = 150.45m, Department = "Sales"};
Employee emp2 = new Employee{Name = "shyam"};

Console.WriteLine($"Name: {emp1.Name}, Salary: {emp1.Salary}, Department: {emp1.Department}, Department Length: {emp1.Department?.Length}");
Console.WriteLine($"Name: {emp2.Name}, Salary: {emp2.Salary}, Department: {emp2.Department}, Department Length: {emp2.Department?.Length}");