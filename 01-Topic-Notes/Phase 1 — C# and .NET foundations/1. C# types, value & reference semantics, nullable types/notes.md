## **1. C# type system**

**Q1. What is a data type in C#?**

A data type defines: 

- What kind of value a variable can hold.
- What operations can be performed on it.
- How much storage it requires and how to interpret the value.

**Q2. What are the two major categories of types in C#?**

| Value types                                          | Reference types                                            |
| ---------------------------------------------------- | ---------------------------------------------------------- |
| Store their value directly                           | Store a reference to an object                             |
| Assignment copies the value                          | Assignment copies the reference                            |
| Examples: `int`, `bool`, `decimal`, `struct`, `enum` | Examples: `class`, `string`, arrays, delegates, interfaces |

**Q3. Are value types always stored on the stack and reference types always stored on the heap?**

No. This is an oversimplification.

Storage depends on the context. For example, a value-type field inside a class object is stored as part of that object. We'll study stack, heap and GC separately.

## **2. Value and reference semantics**

**Q4. What happens when one value-type variable is assigned to another?**

The value is copied.

```
int a = 10;
int b = a;

b = 20;

// a = 10, b = 20
```

**Q5. What happens when one reference-type variable is assigned to another?**

The reference is copied. Both variables refer to the same object.

```
Employee emp1 = new Employee { Name = "Rahul" };
Employee emp2 = emp1;

emp2.Name = "Amit";

// Both emp1.Name and emp2.Name = Amit
```

**Q6. What happens if we reassign&#x20;**`emp2`**&#x20;to a new object?**

Only `emp2` points to the new object. `emp1` continues pointing to the original object.

```
emp2 = new Employee { Name = "Priya" };

// emp1.Name = Amit
// emp2.Name = Priya
```

**Q7. Is string a value type or reference type?**

`string` is a reference type, but it is immutable.

Once created, its contents cannot be modified. An operation that appears to modify a string produces a different string value.

## **3. Nullable types**

**Q8. What is a nullable value type?**

A value type that can also represent the absence of a value.

```
int? age = null;
decimal? salary = null;
bool? isActive = null;
```

`int?` is shorthand for `Nullable<int>`.

**Q9. Difference between&#x20;**`int`**&#x20;and&#x20;**`int?`**?**

- `int` cannot contain null.
- `int?` can contain an integer or null.

**Q10. Difference between&#x20;**`int? age = null`**&#x20;and&#x20;**`int age = 0`**?**

- `null`: no value is available.
- `0`: an actual numeric value of zero.

**Q11. How do you check whether a nullable value type contains a value?**

```
int? age = 25;

if (age.HasValue)
{
    Console.WriteLine(age.Value);
}
```

Other useful methods:

- `HasValue`
- `Value`
- `GetValueOrDefault()`

Accessing `.Value` when the nullable value is null throws `InvalidOperationException`.

**Q12. What are nullable reference types?**

They allow the compiler to distinguish between references intended to be non-null and references that may be null.

```
string name = "Rahul";
string? middleName = null;
```

Enable them through the project file:

```
<Nullable>enable</Nullable>
```

`string?` does not create a new runtime type. It provides nullable annotations for compiler analysis.

**Q13. What are the null operators?**

| Operator | Purpose                                   | Example             |
| -------- | ----------------------------------------- | ------------------- |
| `??`     | Null-coalescing: fallback value           | `name ?? "Unknown"` |
| `?.`     | Null-conditional: access only if not null | `name?.Length`      |
| `??=`    | Null-coalescing assignment                | `name ??= "Rahul"`  |

**Q14. Do nullable reference types automatically validate API input?**

No. They provide compiler warnings and static analysis. Runtime validation must be implemented separately, for example using validation attributes or application validation logic.

## **4. Boxing and unboxing**

**Q15. What is boxing?**

Converting a value type into `object` or an interface it implements.

```
int number = 100;
object value = number;
```

The runtime creates a boxed object containing the value.

**Q16. What is unboxing?**

Extracting the value type from a boxed object.

```
object value = 100;
int number = (int)value;
```

**Q17. Why does unboxing require an explicit cast?**

Because the runtime must check whether the boxed object contains the expected value type.

```
object value = 100;

int number = (int)value;    // Valid
// long number = (long)value; // Invalid
```

A boxed `int` must first be unboxed as `int`, then converted to `long` if needed.

**Q18. Why should unnecessary boxing be avoided?**

- Boxing can allocate objects.
- Unboxing requires runtime type checking.
- Frequent allocations can increase garbage collection pressure.

Generic collections avoid unnecessary boxing:

```
ArrayList list = new ArrayList();
list.Add(10); // Boxing

List<int> numbers = new List<int>();
numbers.Add(10); // No boxing
```

## **5. Type conversions and casting**

**Q19. What is type conversion?**

Changing a value from one data type to another.

Two major categories:

- Implicit conversion.
- Explicit conversion.

**Q20. What is implicit conversion?**

Automatic conversion when the language permits it without requiring an explicit cast.

```
int number = 100;
long result = number;
```

**Q21. What is explicit conversion?**

Conversion that requires an explicit cast.

```
double price = 99.99;
int result = (int)price;

// result = 99
```

The decimal portion is discarded, not rounded.

**Q22. What is the difference between&#x20;**`Parse()`**,&#x20;**`TryParse()`**&#x20;and&#x20;**`Convert.ToInt32()`**?**

| Method              | Behaviour                                           |
| ------------------- | --------------------------------------------------- |
| `int.Parse()`       | Converts string; throws exception for invalid input |
| `int.TryParse()`    | Returns `true` or `false`; avoids format exceptions |
| `Convert.ToInt32()` | Converts values; handles null string as zero        |

Use `TryParse()` for potentially invalid user input.

**Q23. What is upcasting?**

Converting a derived-class reference to its base-class reference.

```
Manager manager = new Manager();
Employee employee = manager;
```

This is an implicit reference conversion.

**Q24. What is downcasting?**

Converting a base-class reference back to a derived-class reference.

```
Employee employee = new Manager();
Manager manager = (Manager)employee;
```

This requires an explicit cast and succeeds only if the actual object is compatible.

**Q25. What is the difference between&#x20;**`is`**&#x20;and&#x20;**`as`**?**

| `is`                               | `as`                                        |
| ---------------------------------- | ------------------------------------------- |
| Checks type compatibility          | Attempts a reference or nullable conversion |
| Can declare a pattern variable     | Returns null if conversion fails            |
| Useful for conditional type checks | Useful when a nullable result is desired    |

```
if (employee is Manager manager)
{
    Console.WriteLine(manager.TeamSize);
}

Manager? manager2 = employee as Manager;
```

## **6. Quick interview revision**

| Concept                   | Remember                               |
| ------------------------- | -------------------------------------- |
| Value type assignment     | Copies value                           |
| Reference type assignment | Copies reference                       |
| String                    | Reference type, immutable              |
| `int?`                    | Nullable value type                    |
| `string?`                 | Nullable reference annotation          |
| `??`                      | Fallback                               |
| `?.`                      | Conditional access                     |
| `??=`                     | Assign only when null                  |
| Boxing                    | Value type → object/interface          |
| Unboxing                  | Boxed object → value type              |
| Implicit conversion       | Automatic                              |
| Explicit conversion       | Requires cast                          |
| `Parse()`                 | Converts or throws                     |
| `TryParse()`              | Converts safely with success indicator |
| Upcasting                 | Derived → base                         |
| Downcasting               | Base → derived                         |


## Doubts
> comeback to this upcasting and downcasting after oops.