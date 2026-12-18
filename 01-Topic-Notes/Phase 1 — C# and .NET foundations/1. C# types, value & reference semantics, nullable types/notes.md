# Phase 1, Topic 1: C# Types, Value/Reference Semantics, Nullable Types

Status: `Cycle1 - In progress` (steps 1 to 3 covered here; exercises and interview check pending)

Format: Q&A. Cover the answer and try to say it aloud first.

---

## Part 1: What

**Q: What is the difference between a value type and a reference type?**
A value-type variable holds the data itself, so assignment copies the data. A reference-type variable holds a reference to an object, so assignment copies the reference and both variables point at the same object.

**Q: Which types are value types and which are reference types?**
- Value types: `int`, `double`, `bool`, `char`, `decimal`, `struct`, `enum`, `DateTime`, `Guid`, `record struct`.
- Reference types: `class`, `record` (a class by default), `string`, arrays, `interface`, `delegate`, `object`.

**Q: Is `string` a value type?**
No. It is a reference type that behaves like a value type because it is immutable. Any "change" creates a new string. Its `==` compares content, not references.

**Q: Where do value and reference types live (stack vs heap)?**
Simplified: value types on the stack, objects on the heap. More accurate: a value type is stored inline wherever its variable lives. A local lives on the stack, but a struct field inside a class lives on the heap with that object. Reference types are always heap objects, and the variable holds a pointer. Use the simplified version in interviews, but be ready to say "it's an implementation detail".

**Q: What is boxing and unboxing?**
Boxing converts a value type to `object` (or an interface), which allocates a heap object and copies the value in. Unboxing casts it back (`(int)o`), which checks the type and copies the value out.

```csharp
int n = 5;
object o = n;     // boxing: heap allocation + copy
int m = (int)o;   // unboxing
```

**Q: What are the two kinds of "nullable" in C#?**
1. `Nullable<T>` (written `int?`) lets a value type hold `null`. It is a real wrapper struct with a "has value" flag.
2. Nullable reference types (written `string?`, C# 8+) are a compile-time annotation. They tell the compiler whether a reference is meant to allow null, and it warns on possible null dereferences. There is no runtime change.

---

## Part 2: When and Why (decision rules)

**Q: When should I use a `struct` instead of a `class`?**
Use a struct only if all of these hold (Microsoft's guidance):
- It logically represents a single value (like a number or a point).
- It is small (about 16 bytes or less).
- It is immutable.
- It is not boxed often.

Otherwise use a class. The default choice is `class`.

**Q: Why not make everything a struct to avoid heap allocations?**
Large structs are expensive to copy on every assignment and method call. Mutable structs cause bugs (see the pitfalls below). Boxing can add back the allocations you tried to avoid.

**Q: When should I use a `record` or `record struct`?**
- `record` (class): immutable data models, DTOs and API responses, where you want value-based equality, `with` expressions and a readable `ToString()` for free.
- `record struct` or `readonly record struct`: small value-like data (like `Money` or `Point`) where value semantics and no heap allocation matter.
- Plain `class`: objects with identity and behavior, such as services, entities with a lifecycle, and mutable state.

**Q: When do I use `int?` vs `string?`?**
- `int?` (and other `T?` on value types): a value that may be missing, such as an optional DB column, an optional numeric field, or a parse result.
- `string?`: a reference you intentionally allow to be null. Everything else (non-annotated) should be treated as never null.

**Q: Why enable nullable reference types?**
They move null bugs from runtime (`NullReferenceException`) to compile time warnings. Enable them with `<Nullable>enable</Nullable>` in the `.csproj`. Treat the warnings seriously.

**Q: What are the common pitfalls?**
1. **Mutable struct copy bug.** `list[0].X = 5` on a `List<StructType>` doesn't compile (the indexer returns a copy). Mutating a copy changes nothing. Prefer immutable structs.
2. **Accidental boxing.** Non-generic collections (`ArrayList`), casting a struct to an interface, or `object` parameters box values.
3. **`==` surprises.** On classes, `==` is reference equality unless overloaded. Strings and records overload it to compare content.
4. **Slow default struct equality.** A struct without its own `Equals`/`GetHashCode` uses `ValueType.Equals`, which can be slow. Use a `record struct`, or override them.
5. **`.Value` on an empty `Nullable<T>`.** It throws `InvalidOperationException`. Use `??`, `GetValueOrDefault()` or `HasValue`.
6. **NRT is not a runtime guarantee.** Data from JSON, a database or reflection can still be null even if the type says it isn't.

---

## Part 3: Basic How and Core APIs

**Q: How does assignment differ in code?**

```csharp
struct PointS { public int X; }
class  PointC { public int X; }

var a = new PointS { X = 1 };
var b = a;  b.X = 99;
Console.WriteLine(a.X);   // 1   (copy)

var c = new PointC { X = 1 };
var d = c;  d.X = 99;
Console.WriteLine(c.X);   // 99  (same object)
```

**Q: How are arguments passed? Does passing a class "by reference"?**
Everything is passed **by value** by default. For a class, the reference is copied, so the method can mutate the object but reassigning the parameter doesn't affect the caller. To change the caller's variable, use `ref` or `out`.

```csharp
void Mutate(PointC p)   { p.X = 100; }              // caller sees change
void Reassign(PointC p) { p = new PointC { X = 5 }; } // caller does NOT see it
void MoveRef(ref PointS p) { p.X = 100; }            // caller sees change
```

**Q: What do `ref`, `out` and `in` mean?**
- `ref`: pass a variable by reference. It must be initialized first, and the method may read and write it.
- `out`: pass by reference, and the method must assign it before returning (used by `TryParse`).
- `in`: pass by reference, read-only (useful for large structs).

**Q: How do I compare things correctly?**
- `==` on value types and strings compares content.
- `==` on ordinary classes compares references.
- `a.Equals(b)` is virtual and compares by the type's own rules.
- `object.ReferenceEquals(a, b)` always compares references.
- Records compare by content automatically.

**Q: How do I use `Nullable<T>`?**

```csharp
int? age = null;
age.HasValue;                 // false
age.GetValueOrDefault();      // 0
age ?? -1;                    // -1
age = 30;
int x = age.Value;            // 30 (throws if null)
```

Lifted operators: arithmetic with a null operand returns null (`null + 1` is `null`), and comparisons like `<` return false.

**Q: What are the null-handling operators?**

| Operator | Meaning | Example |
|----------|---------|---------|
| `?.` | Null-conditional access | `name?.Length` |
| `??` | Use fallback if null | `name ?? "unknown"` |
| `??=` | Assign if currently null | `cache ??= Load()` |
| `!` | Null-forgiving (suppresses warning, no runtime check) | `name!.Length` |
| `is null` / `is not null` | Null check via pattern | `if (x is null)` |

Also useful: `ArgumentNullException.ThrowIfNull(arg);` for guard clauses.

**Q: What does `with` do on a record?**
It creates a copy with some properties changed: `var p2 = p1 with { X = 5 };`. The original is untouched.

**Q: What does `default` give me?**
`default(int)` is `0`, `default(bool)` is `false`, `default(SomeClass)` is `null`, and `default(int?)` is `null`.

---

## Part 4: Interview Check (answer aloud first, no notes)

1. What is the difference between a value type and a reference type?
2. Is `string` a value type? Why does it behave like one?
3. What does `var b = a;` do for a struct vs a class?
4. If I pass a class to a method and reassign the parameter, does the caller see it?
5. What is boxing, and why is it a performance concern?
6. When would you choose a struct over a class?
7. What is the difference between `int?` and `string?`?
8. What does `==` do on two class instances? On two records?
9. What does `!` (null-forgiving) do at runtime?
10. Why can `list[0].X = 5` fail for a list of structs?

**Minimum viable answer shape:** definition, one use case, one trade-off.

---

## Part 5: Exercises

Run them with `dotnet new console` locally (or dotnetfiddle.net). Write Exercise 1 from scratch, with no copying. Time box: 15 to 20 min each. If stuck for 5 minutes, ask for Hint 1.

### Exercise 1: Copy semantics and parameter passing

**Task:** Create `struct PointS { int X }` and `class PointC { int X }`. Write these methods and call each one from `Main`, printing `X` afterwards:
1. `MutateStruct(PointS p)` sets `p.X = 100`
2. `MutateClass(PointC p)` sets `p.X = 100`
3. `ReassignClass(PointC p)` sets `p = new PointC { X = 5 }`
4. `MoveRef(ref PointS p)` sets `p.X = 100`

**Constraints:** both points start with `X = 1`, and no copying code from the notes.

**Expected output:**

```
After MutateStruct: 1
After MutateClass: 100
After ReassignClass: 1   (reset the class point to X = 1 first)
After MoveRef: 100
```

**Check yourself:** can you explain why each line prints what it does, in one sentence?

### Exercise 2: Equality and nullable (variation)

**Task:**
1. Define `readonly record struct Money(decimal Amount, string Currency)` and a class version `MoneyClass` with the same fields (no `Equals` override).
2. Show that two equal `Money` values are `==`, and two equal `MoneyClass` instances are not (use `ReferenceEquals` too).
3. Use `Money` as a `Dictionary<Money, string>` key and look it up with a new equal instance.
4. Add `Money? Discount` to an `Order` class and write `Money Total(Money price, Money? discount)` that subtracts the discount only if it exists (use `??` or `HasValue`; the same currency can be assumed).

**Expected behavior:**
- `new Money(10,"INR") == new Money(10,"INR")` is `True`
- Same comparison for `MoneyClass` is `False`
- The dictionary lookup with a new equal `Money` succeeds
- `Total` with `discount = null` returns the price unchanged

**Check yourself:** why does the dictionary lookup work for the struct? What would break if `Money` were a mutable class?

### Stretch (optional)
Count boxing: loop 1,000,000 times adding ints to an `ArrayList` vs `List<int>`, and time both with `Stopwatch`.

---

## Part 6: Status and Gaps for Cycle 2

- [ ] Explain in 60 seconds without notes
- [ ] 2 situations to use a struct/record struct, 1 to avoid
- [ ] Write the basic version without references (Exercise 1)
- [ ] Interview check answered aloud

**Gaps for Cycle 2 (deferred depth):**
- Stack vs heap internals, GC and memory layout
- `readonly struct`, `ref struct`, `Span<T>` and `stackalloc`
- Custom `Equals`/`GetHashCode`/`IEquatable<T>` implementation
- String interning and `StringBuilder` internals
- Nullable flow analysis attributes (`[NotNull]`, `[MaybeNullWhen]`)
- `required` members and `init` accessors
