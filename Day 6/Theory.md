C# – Exceptions, Generics & LINQ
1. Exceptions (Runtime Errors)
1.1 Compile-Time Error vs Runtime Error vs Exception
Compile-Time Error: An error detected by the compiler before the program starts executing. It occurs due to mistakes such as incorrect syntax, incompatible data types, undeclared variables, or missing semicolons. The program cannot execute until these errors are fixed.
Runtime Error: An error that occurs while a program is executing, even if it has compiled successfully. Examples include division by zero, null reference access, array index out of range, or file not found.
Exception: An unexpected event that occurs during program execution and interrupts the normal flow of the program. In C#, exceptions can be handled using try, catch, and finally blocks.
Difference
Compile-Time Error	Runtime Error
Detected before execution.	Occurs during execution.
Prevents successful compilation.	May interrupt program execution.
Example: Missing semicolon.	Example: NullReferenceException.
1.2 Exception Class

Every exception in C# is an object that inherits from the System.Exception class, which belongs to the System namespace.

Key Properties of an Exception
Message: A string that represents a summary of the error.
StackTrace: Provides a snapshot of the active call stack (the ordered chain of method calls) at the time the exception was thrown. It helps identify where the error originated.
InnerException: Stores an earlier exception when a new exception is thrown to add additional context without losing the original failure.
If InnerException is null, there is no underlying exception.
Multiple inner exceptions can form a chain.
Example of StackTrace

The stack trace generally reads from the most recent method call (where the failure occurred) back towards the entry point (such as Main()).

csharp
void MethodA()
{
    MethodB();
}

void MethodB()
{
    throw new Exception("Something went wrong");
}

static void Main()
{
    MethodA();
}


Call chain: Main() → MethodA() → MethodB()

The stack trace identifies MethodB() as the location where the exception originated.

Example of InnerException

It forms a linked chain (ex.InnerException.InnerException...) from the high-level error down to the root cause.

csharp
try
{
    try
    {
        throw new FormatException("Invalid format");
    }
    catch (Exception ex)
    {
        throw new Exception("Data processing failed", ex);
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
    Console.WriteLine(ex.InnerException.Message);
}


Here:

Outer exception: Data processing failed
Inner exception: Invalid format

The chain ends when InnerException becomes null.

1.3 Hierarchy of a C# Application

A simplified structural hierarchy:

Assembly: A compiled unit (.dll or .exe) containing code and resources.
Namespaces: Logical containers used to organize related types. An assembly can contain multiple namespaces.
Classes / Interfaces / Structs: Define the structure and behaviour of objects.
Objects: Instances of classes.
Members: Methods, properties, fields, and events.
Logic: Statements and expressions inside methods, including variable declarations and operations.
1.4 Key Takeaways
1. Specificity Order
catch blocks are evaluated from top to bottom.
Always place specific exceptions first and the general Exception class last.
Otherwise, the compiler generates error CS0160 because a general catch block makes a subsequent specific catch block unreachable.
csharp
try
{
    // Code
}
catch (FormatException ex)
{
    // Handle format error
}
catch (Exception ex)
{
    // Handle general errors
}

2. The Finally Guarantee
The finally block executes whether an exception occurs or not.
It also executes when a return statement is encountered inside the try or catch block.
Primarily used for cleanup operations such as closing files, database connections, and network streams.
csharp
try
{
    return;
}
finally
{
    Console.WriteLine("Cleanup executed");
}


Note: Process termination or certain exceptional runtime conditions can prevent finally from executing.

1.5 Throwing and Rethrowing Exceptions
1. Throwing (throw new)

Used when a method cannot fulfil its contract or encounters an invalid condition.

csharp
throw new ArgumentException("Invalid input");

2. Rethrowing (throw vs throw ex)

Crucial distinction for debugging:

throw; preserves the original stack trace, pointing to where the exception originated.
throw ex; resets the stack trace to the current rethrow location, making debugging difficult.
csharp
catch (Exception ex)
{
    throw;    // Preserves original stack trace
    // throw ex; // Resets stack trace
}

1.6 Custom Exceptions & Exception Filters

Purpose: Domain-specific errors make large applications easier to understand, debug, and maintain.

1. Custom Exceptions
Created by inheriting from the Exception class.
Can provide standard constructors to support different ways of creating exceptions.
csharp
public class InvalidAgeException : Exception
{
    public InvalidAgeException(string message)
        : base(message)
    {
    }
}


Usage:

csharp
throw new InvalidAgeException("Age must be 18 or above");

2. Exception Filters (when)
Allow an exception to be caught only when a specific condition is satisfied.
If the condition is false, the catch block is skipped and exception handling continues without unwinding the stack at that point.
csharp
catch (Exception ex) when (ex.Message.Contains("File"))
{
    Console.WriteLine("File-related error");
}

1.7 Best Practices and Anti-Patterns
Do's (Best Practices)
Use TryParse / Tester-Doer Pattern: Prefer these approaches for expected failures, such as invalid user input.
csharp
if (int.TryParse("123", out int number))
{
    Console.WriteLine(number);
}

Catch Meaningfully: Catch only exceptions you can handle, recover from, or meaningfully log/wrap.
Use Declarations: Use using declarations to manage disposable resources and ensure their proper cleanup.
csharp
using var reader = new StreamReader("data.txt");

Don'ts (Anti-Patterns)
Don't Use Exceptions for Normal Control Flow: Throwing and catching exceptions is relatively expensive.
Don't Swallow Exceptions: Avoid empty catch { } blocks because they silently hide bugs.
Don't Rely Solely on Finally: Prefer using / using declarations when working with IDisposable resources.
Exceptions are a developer's best buddies, as long as they shout when something goes wrong!
2. Generics
2.1 What?

Generics in C# allow you to design classes, interfaces, and methods using placeholders for data types. They enable type safety and code reuse without unnecessary boxing and unboxing overhead.

2.2 Why?
1. Code Duplication

Without generics, we might need to write separate classes such as:

IntBox
StringBox
CustomerBox

Even though they perform exactly the same operations for different data types.

2. The Object Trap (Boxing & Runtime Errors)

Using object to store different data types can lead to:

Boxing/Unboxing: Value types must be boxed when stored as object and unboxed when retrieved.
InvalidCastException: Incorrect type casting can cause runtime errors.

Generics solve these problems through compile-time type safety.

2.3 Core Syntax and Building Blocks
The <T> (Type Parameter)

T is a placeholder for a data type, just like method parameters are placeholders for values.

csharp
class Box<T>
{
    public T Value { get; set; }
}


Usage:

csharp
Box<int> box = new Box<int>();
box.Value = 100;

Generic Collections

Common generic collections:

List<T> – Stores a collection of elements of the same type.
Dictionary<TKey, TValue> – Stores key-value pairs with specified key and value types.

Example:

csharp
List<int> numbers = new List<int> { 10, 20, 30 };

Dictionary<int, string> students = new Dictionary<int, string>
{
    { 1, "Rahul" },
    { 2, "Amit" }
};

2.4 Generic Constraints

The compiler initially knows very little about T. It assumes that T could be almost any type, so only universally available operations can be used.

Constraints tell the compiler what capabilities the type parameter must have.

Constraint	Meaning	Common Use Case
where T : class	T must be a reference type.	Reference-type or null-checking logic.
where T : struct	T must be a non-nullable value type.	Value-type utilities.
where T : new()	T must have a public parameterless constructor.	Factory methods using new T().
where T : IComparable<T>	T must implement the specified interface.	Generic sorting or finding maximum values.
Examples

1. T : class

csharp
class Example<T> where T : class
{
}


2. T : struct

csharp
class Example<T> where T : struct
{
}


3. T : new()

csharp
class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}


4. T : IComparable<T>

csharp
T FindMax<T>(T a, T b) where T : IComparable<T>
{
    return a.CompareTo(b) > 0 ? a : b;
}

3. LINQ (Language Integrated Query)
3.1 What?

LINQ is a uniform query syntax in C# used to query different data sources, such as in-memory collections, SQL databases, XML, and JSON.

It provides compile-time type safety, IntelliSense support, and a consistent way of querying data.

3.2 LINQ Syntaxes

There are two ways of writing LINQ queries:

1. Method Syntax (Fluent Syntax)
Uses extension methods and lambda expressions.
Commonly used in modern C# applications.
csharp
var result = numbers.Where(n => n > 10).ToList();


Here, n => n > 10 is a lambda expression.

2. Query Syntax
Looks similar to SQL query statements.
Uses keywords such as from, where, select, and orderby.
csharp
var result = from n in numbers
             where n > 10
             select n;

3.3 Deferred vs Immediate Execution

LINQ execution depends on the extension method used in the query.

1. Deferred Execution
Methods such as Where, Select, and OrderBy generally do not execute the query when it is defined.
They build a query pipeline that executes when the results are iterated, such as through a foreach loop.
csharp
var result = numbers.Where(n => n > 10);

// Query executes during iteration
foreach (var n in result)
{
    Console.WriteLine(n);
}

2. Immediate Execution
Methods such as ToList(), Count(), and First() force the query to execute immediately.
The results are calculated as soon as these methods are called.
csharp
var result = numbers.Where(n => n > 10).ToList();

3.4 LINQ Providers

LINQ providers can broadly be categorized into two types:

1. In-Memory Providers: IEnumerable<T>

These execute C# delegates directly inside the application's memory.

A. LINQ to Objects

Queries standard .NET collections such as List<T>, arrays, and dictionaries.

B. LINQ to XML

Queries in-memory XML trees using XDocument and XElement.

C. LINQ to JSON

Queries in-memory JSON DOM models using types such as JsonNode and JsonObject (from System.Text.Json.Nodes).
2. Out-of-Memory / Expression-Tree Providers: IQueryable<T>
Capture C# lambda expressions as expression trees (data structures representing code).
Translate these expressions into a remote query language before sending them to the external data source.

A. LINQ to Entities (EF Core)

Translates supported C# queries into SQL for databases such as SQLite, SQL Server, and PostgreSQL.

B. LINQ to MongoDB / Cosmos DB

Supported providers translate compatible LINQ expressions into database-specific queries for NoSQL databases.
3.5 Summary
Term	Meaning
LINQ	A C# feature that provides a uniform way to query different data sources.
LINQ Provider	Translates and executes LINQ queries against a particular data source.
Standard Query Operators	Built-in methods such as Where, Select, OrderBy, and GroupBy used to filter, project, sort, and group data.
Common Standard Query Operators
Operator	Meaning
Where()	Filters elements based on a condition.
Select()	Projects elements into a new form.
OrderBy()	Sorts elements in ascending order.
OrderByDescending()	Sorts elements in descending order.
GroupBy()	Groups elements based on a key.
Join()	Combines elements from two collections based on matching keys.
First()	Returns the first matching element or throws an exception if none exists.
FirstOrDefault()	Returns the first matching element or the default value if none exists.
Any()	Checks whether at least one element satisfies a condition.
All()	Checks whether all elements satisfy a condition.
Count()	Returns the number of elements.
ToList()	Converts the query results into a List<T>.

End of Notes