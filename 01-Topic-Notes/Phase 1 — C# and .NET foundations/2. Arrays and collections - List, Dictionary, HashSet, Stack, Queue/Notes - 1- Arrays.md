# **Unit 1 — Arrays in C#**

## **1. What is an Array?**

An **array** is a collection that stores multiple elements of the same data type in a single variable.

Instead of declaring separate variables:

```
int employee1 = 101;
int employee2 = 102;
int employee3 = 103;
```

We can use an array:

```
int[] employees = { 101, 102, 103 };
```

Each element is accessed using its index.

## **2. Key characteristics**

| Characteristic | Description                                  |
| -------------- | -------------------------------------------- |
| Type           | Stores elements of the same type             |
| Size           | Fixed after creation                         |
| Indexing       | Zero-based                                   |
| Access         | Direct access using index                    |
| Memory         | Elements are stored contiguously             |
| Assignment     | Array variables hold references to the array |
| Default values | Elements receive default values when created |

Example:

```
int[] numbers = { 10, 20, 30, 40 };

Console.WriteLine(numbers[0]); // 10
Console.WriteLine(numbers[2]); // 30
Console.WriteLine(numbers.Length); // 4
```

Remember:

- First index = `0`
- Last index = `Length - 1`
- Accessing an invalid index throws `IndexOutOfRangeException`.

## **3. Declaration and initialization**

There are several ways to create an array.

**A. Declare and initialize together**

```
int[] numbers = { 10, 20, 30 };
```

**B. Declare first, initialize later**

```
int[] numbers;

numbers = new int[] { 10, 20, 30 };
```

**C. Create an array with a fixed size**

```
int[] numbers = new int[5];
```

This creates an array containing five elements.

For an `int[]`, the initial values are `0`.

```
int[] numbers = new int[3];

Console.WriteLine(numbers[0]); // 0
```

Other common default values:

| Data type       | Default value |
| --------------- | ------------- |
| `int`           | `0`           |
| `double`        | `0`           |
| `bool`          | `false`       |
| `char`          | `'\0'`        |
| Reference types | `null`        |

## **4. Modifying array elements**

Although the array size is fixed, its elements are mutable.

```
int[] numbers = { 10, 20, 30 };

numbers[1] = 50;

Console.WriteLine(numbers[1]); // 50
```

The array still contains three elements. We have only modified an existing element.

**Important distinction:**

- Fixed size does not mean immutable.
- You can modify elements, but you cannot directly increase or decrease the array's length.

## **5. Iterating through arrays**

Two commonly used approaches:

**A.&#x20;**`for`**&#x20;loop**

```
int[] numbers = { 10, 20, 30 };

for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}
```

Use it when you need the index or want to control iteration.

**B.&#x20;**`foreach`**&#x20;loop**

```
int[] numbers = { 10, 20, 30 };

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

Use it when you simply need to process every element.

| `for`                               | `foreach`                                               |
| ----------------------------------- | ------------------------------------------------------- |
| Provides index access               | Directly provides elements                              |
| Can modify elements using the index | Iteration variable is not used to modify array elements |
| More control over iteration         | Simpler for sequential traversal                        |

## **6. Types of arrays**

### **A. Single-dimensional array**

A simple linear collection.

```
int[] numbers = { 10, 20, 30 };
```

### **B. Multidimensional array**

An array with multiple dimensions, such as rows and columns.

```
int[,] matrix =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};

Console.WriteLine(matrix[0, 1]); // 2
```

Here:

- `0` represents the row index.
- `1` represents the column index.

### **C. Jagged array**

An array containing other arrays. Each inner array can have a different length.

```
int[][] numbers =
{
    new int[] { 1, 2 },
    new int[] { 3, 4, 5 },
    new int[] { 6 }
};

Console.WriteLine(numbers[1][2]); // 5
```

**Multidimensional vs Jagged:**

| Multidimensional                 | Jagged                                  |
| -------------------------------- | --------------------------------------- |
| `int[,]`                         | `int[][]`                               |
| Rectangular structure            | Array of arrays                         |
| All rows have equal column count | Inner arrays can have different lengths |
| Access: `[row, column]`          | Access: `[row][column]`                 |

## **7. Array reference behaviour**

An array is a reference type.

Therefore, assigning an array variable to another variable copies the reference, not the actual array.

```
int[] first = { 10, 20, 30 };

int[] second = first;

second[0] = 100;

Console.WriteLine(first[0]); // 100
```

Both variables refer to the same array object.

This follows the value/reference semantics we covered in the previous topic.

## **8. Common array operations and complexity**

| Operation            | Time complexity |
| -------------------- | --------------- |
| Access by index      | O(1)            |
| Update by index      | O(1)            |
| Search by value      | O(n)            |
| Iterate all elements | O(n)            |

Here, `n` represents the number of elements.

These are the standard complexities for ordinary array operations.

## **9. Advantages and limitations**

**Advantages**

- Fast indexed access.
- Simple structure.
- Fixed size provides predictable capacity.
- Useful when the number of elements is known.

**Limitations**

- Cannot dynamically grow or shrink.
- Inserting or deleting elements in the middle requires shifting elements.
- Searching by value requires traversal unless additional techniques are used.

## **10. When should we use arrays?**

Use arrays when:

- The number of elements is known and relatively fixed.
- You need fast indexed access.
- You need a simple collection with minimal overhead.
- You are working with fixed-size data such as monthly readings, coordinates or predefined configuration values.

Use `List<T>` when the collection needs to grow or shrink dynamically. We'll cover that in Unit 2.

## **Quick revision**

| Question                                   | Answer                                      |
| ------------------------------------------ | ------------------------------------------- |
| Is an array a value or reference type?     | Reference type                              |
| Does an array have a fixed size?           | Yes                                         |
| Does an array support modification?        | Yes, its elements are mutable               |
| What is its first index?                   | `0`                                         |
| How do you get its size?                   | `.Length`                                   |
| Can an array contain different data types? | Not in its statically declared element type |
| Can an array contain another array?        | Yes, jagged arrays                          |
| What is the complexity of index access?    | O(1)                                        |
| What is the complexity of linear search?   | O(n)                                        |

**Unit 1 is covered.**

Go through these notes and ask any doubts. Once you're comfortable, we'll move to **Unit 2:&#x20;**`List<T>`**&#x20;and&#x20;**`Dictionary<TKey,TValue>`.