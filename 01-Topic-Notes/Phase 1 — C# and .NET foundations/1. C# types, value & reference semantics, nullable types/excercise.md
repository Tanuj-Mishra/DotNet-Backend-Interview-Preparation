## **Practical Exercise — C# Types and Type Semantics**

**Project:** `CSharpTypesPractice`

Create one console application and complete the following four exercises in `Program.cs`.

### **Exercise 1 — Type representation and behaviour**

- Declare `int`, `double`, `decimal`, `bool` and `char` variables.
- Print their values.
- Perform division using `int` and `double`.
- Observe the difference in results.

### **Exercise 2 — Value vs reference semantics**

- Create an `int` variable and assign it to another variable. Modify the second variable and print both.
- Create an `Employee` object and assign its reference to another variable. Modify a property through the second variable and print both.
- Reassign the second reference to a new object and print both again.

### **Exercise 3 — Nullable types and operators**

- Declare `int?`, `decimal?` and `string?` variables with null values.
- Check whether they have value or not?
- Demonstrate `??`, `?.` and `??=`.
- Access `.Value` safely.

### **Exercise 4 — Boxing, conversions and casting**

- Box an `int` into an `object` and unbox it.
- Demonstrate implicit conversion (`int` to `long`).
- Demonstrate explicit conversion (`double` to `int`).
- Convert a string into an integer using `TryParse()`.
- Create `Employee` and `Manager` classes. Demonstrate upcasting, downcasting and safe type checking using `is`.

**Completion requirement:** One working console application, meaningful output for each exercise, and the ability to explain the behaviour of every operation without referring to notes.

This single practical covers the complete roadmap checkbox without creating separate projects for each concept.
