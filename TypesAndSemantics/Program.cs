// Types and Semantics in C#
// .NET 9, C# 13.0
// This program demonstrates value types, reference types, immutability, records, and readonly structs.
// Each concept is explained in detail with comments and output.

using System;

// Value Type Example: Struct
// Structs are value types. When you assign a struct to another variable, a copy is made.
// Value types are usually stored on the stack (unless they are part of a reference type).
// Modifying one copy does not affect the other.
struct Point
{
    public int X;
    public int Y;
}

// Reference Type Example: Class
// Classes are reference types. When you assign a class variable to another, both refer to the same object in memory (on the heap).
// Modifying the object through one variable affects the other.
class Person
{
    public string Name;
    public int Age;
}

// Immutable Record Example
// Records are reference types, but they provide value-based equality and built-in immutability.
// You cannot change the properties of a record after creation (unless you use 'init' or mutable properties).
// The 'with' expression creates a new record with modified properties, leaving the original unchanged.
public record Book(string Title, string Author);

// Readonly Struct Example
// Readonly structs are value types that cannot be modified after construction.
// All fields or properties must be set in the constructor and cannot be changed later.
readonly struct ImmutablePoint
{
    public int X { get; }
    public int Y { get; }
    public ImmutablePoint(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Program
{
    static void Main()
    {
        // Value Type: Struct
        // 'a' and 'b' are two separate copies. Changing 'b' does not affect 'a'.
        Point a = new Point { X = 1, Y = 2 };
        Point b = a; // Value copy
        b.X = 42;
        Console.WriteLine($"Struct: a.X={a.X}, b.X={b.X}");
        Console.WriteLine("Explanation: 'Point' is a struct (value type). Assigning 'a' to 'b' copies the values. Changing 'b.X' does not affect 'a.X'.");

        // Reference Type: Class
        // 'p1' and 'p2' refer to the same object. Changing through one reference affects the other.
        Person p1 = new Person { Name = "Alice", Age = 30 };
        Person p2 = p1; // Reference copy
        p2.Name = "Bob";
        Console.WriteLine($"Class: p1.Name={p1.Name}, p2.Name={p2.Name}");
        Console.WriteLine("Explanation: 'Person' is a class (reference type). Assigning 'p1' to 'p2' copies the reference. Both refer to the same object, so changing 'p2.Name' also changes 'p1.Name'.");

        // Immutability with Records
        // Records are reference types, but they are immutable by default. The 'with' expression creates a new record.
        Book book1 = new Book("C# in Depth", "Jon Skeet");
        Book book2 = book1 with { Title = "C# 13.0 Essentials" }; // 'with' creates a new record
        Console.WriteLine($"Record: book1.Title={book1.Title}, book2.Title={book2.Title}");
        Console.WriteLine("Explanation: 'Book' is a record (reference type, immutable). 'book2' is a new record with a different title, 'book1' remains unchanged. Records also provide value-based equality.");
        Console.WriteLine($"Equality: book1 == book2? {book1 == book2}");

        // Readonly Struct
        // Readonly structs cannot be modified after construction. Properties are set only in the constructor.
        ImmutablePoint ip1 = new ImmutablePoint(3, 4);
        // ip1.X = 10; // Compile error: property has no setter
        Console.WriteLine($"Readonly struct: ip1.X={ip1.X}, ip1.Y={ip1.Y}");
        Console.WriteLine("Explanation: 'ImmutablePoint' is a readonly struct. Its properties can only be set in the constructor and cannot be changed after creation. This ensures immutability for value types.");

        // Summary
        Console.WriteLine("\nSummary:");
        Console.WriteLine("- Value types (structs) are copied by value. Each variable has its own copy.");
        Console.WriteLine("- Reference types (classes) are copied by reference. Multiple variables can refer to the same object.");
        Console.WriteLine("- Records are reference types with value-based equality and built-in immutability. Use 'with' to create modified copies.");
        Console.WriteLine("- Readonly structs are value types that cannot be modified after creation, ensuring immutability for structs.");
        Console.WriteLine("\nTip: Use structs for small, immutable data. Use classes for complex objects. Use records for immutable data with value-based equality.");
    }
}
