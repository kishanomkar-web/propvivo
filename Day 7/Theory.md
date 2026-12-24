# Asynchronous Programming and JSON in C#

1. Asynchronous Programming
Performs operations without blocking the calling thread during async operations.
Improves application responsiveness.
Commonly used for API calls, database operations, and file handling.

2. JSON (JavaScript Object Notation)
A lightweight data-interchange format.
Used to exchange structured information between clients and servers.

# What is Synchronous Programming?
It is an execution model in which operations are performed sequentially, and the calling thread waits for an operation to complete before proceeding.

Characteristics:
- Statements execute in sequence
- Blocking operations hold the calling thread
- Each operation must return before subsequent statements execute
- Long-running operations can reduce application responsiveness

# Analogy
Standing in a queue and waiting for the person ahead to finish before your turn.

# What is Asynchronous Programming?
It allows an app to initiate an operation and continue with other work while waiting for the task to complete without blocking the calling thread during asynchronous I/O.

Characteristics:
- Statements can start, suspend at await, and resume once complete
- Non-blocking I/O releases the calling thread to do other work
- Independent work can execute while waiting for an operation to return
- Maintains application responsiveness during long-running I/O operations

Applications: API communication, database queries, file operations, cloud services, and network requests.

# Difference
1. Synchronous:
- Operations execute sequentially
- Blocking holds the calling thread
- May reduce responsiveness
- Suitable for simple sequential operations
- Uses ordinary method calls

2. Asynchronous:
- Operations can suspend and resume
- Async I/O releases the calling thread
- Improves responsiveness during I/O
- Suitable for I/O-bound operations
- Commonly uses Task and await

# What is a Thread?
The smallest unit of execution within a process that can be scheduled by the operating system.

Key Concepts:
- A process can contain multiple threads
- Threads execute application code
- Threads share process memory
- Blocking a thread prevents it from performing other work
- Applications use threads to execute tasks and maintain responsiveness

# Thread vs Async Programming
- Multithreading involves multiple threads
- Async programming manages operations that may complete later
- Async/await does not automatically create a new thread

# Task and Task<T>
1. Task<T>: Represents an async operation that returns a value of type T.
Use: Operations that return data, such as fetching an API response or querying a user from a database.

2. Task: Represents an async operation that does not return a value.
Use: Operations that perform an action without returning data, such as saving a file or updating a database record.

# How async/await Works Internally

Without await: Receives the Task object rather than the completed result.
With await: Suspends execution until the task completes and receives the operation's result.

How Async Works: When an async method executes, the compiler transforms it into a state machine.

# Definition
A state machine is compiler-generated code that tracks the execution progress of an async method, allowing it to pause at each await and resume from the exact point where it stopped.

# Execution Flow
1. The async method starts
2. It reaches await
3. If the awaited operation is incomplete, the method suspends
4. The calling thread becomes available for other work
5. When the operation completes, the method resumes
6. The remaining statements execute

# Important Concepts
1. The compiler generates a state machine to manage execution
2. The method does not need to occupy a thread while waiting for async I/O
3. The continuation may resume on a different thread depending on the environment

# Common Mistakes
- Using async void instead of async Task (except for event handlers)
- Calling .Result or .Wait() on a Task, which blocks the thread and can cause deadlocks
- Forgetting to use await on an async method call
- Making simple synchronous methods async unnecessarily

# Key Practices
1. Use async and await consistently with async operations
2. Prefer Task and Task<T> as return types
3. Use meaningful method names ending in Async
4. Avoid unnecessary asynchronous methods
5. Use async APIs for I/O-bound operations (network and file access)

# Introduction to JSON
JSON is a lightweight, text-based data interchange format used to store and exchange structured data between applications.

# Key Characteristics
- Easy for humans to read and write
- Easy for machines to parse and generate
- Language-independent (supported across languages)
- Lightweight with minimal syntax overhead
- Represents data using simple key-value pairs and arrays

# Where is JSON Used?
1. Sending data between the frontend and backend
2. Communicating with REST APIs
3. Storing configuration settings
4. Exchanging data between different systems

# JSON Object
- Stores data as key-value pairs
- Enclosed within curly braces `{ }`
- Keys are strings separated from values by a colon (`:`), and pairs are separated by commas

# JSON Array
- Stores an ordered collection of values
- Enclosed within square brackets `[ ]`
- Elements are separated by commas and can hold mixed data types

# Data Types in JSON
- String: Text enclosed in double quotes (e.g., "Hello")
- Number: Integer or floating-point numeric value (e.g., 25, 9.5)
- Boolean: Logical value, either true or false
- Null: Represents an empty or missing value
- Object: A collection of key-value pairs inside `{ }`
- Array: An ordered list of values inside `[ ]`

# JSON vs XML
JSON:
- Lightweight and compact syntax
- Uses key-value pairs and arrays
- Faster to parse and smaller in payload size
- Supports native data types (string, number, boolean, null, object, array)
- Does not support comments

XML:
- Verbose syntax using opening and closing tags
- Uses hierarchical tree structure with attributes
- Slower to parse and larger in payload size
- Treats all data as text unless defined by a schema
- Supports comments

# What is Serialization?
Converting an object into a data format that can be stored or transferred. In C#, JSON serialization converts an object into a JSON-formatted string, and deserialization converts a JSON string back into an object.

Why Required?
- To send application data through an API
- To store objects in files
- To exchange information between applications

# Serialization vs Deserialization
Serialization:
- Converts an object into a JSON string (or byte stream)
- Direction: C# Object -> JSON
- Used when sending or saving data
- Example method: `JsonSerializer.Serialize()`
- Produces transferable/storable text

Deserialization:
- Converts a JSON string back into an object
- Direction: JSON -> C# Object
- Used when receiving or loading data
- Example method: `JsonSerializer.Deserialize<T>()`
- Produces usable in-memory C# objects

Flow:
- Outgoing: C# Object -> Serialization -> JSON String -> Network/File
- Incoming: Network/File -> JSON String -> Deserialization -> C# Object

# Some of the APIs and Their Purposes
- `JsonSerializer`: Main static class in `System.Text.Json` used to convert objects to JSON and JSON back to objects
- `Serialize()`: Converts a C# object into a JSON-formatted string
- `Deserialize<T>()`: Converts a JSON-formatted string back into a C# object of type `T`
- `JsonDocument`: Parses JSON into a read-only DOM tree for fast querying without mapping to a full C# class
- `JsonElement`: Represents a single JSON value (object, array, string, number, etc.) inside a `JsonDocument`
- `JsonSerializerOptions`: Configures serialization/deserialization behavior (e.g., indentation, camelCase naming, case sensitivity)
- `Newtonsoft.Json` (Json.NET): Popular third-party library offering flexible JSON serialization, deserialization, and advanced customization

# Async/Await and JSON in Modern Applications

# How They Work Together
- App sends an asynchronous HTTP request
- Server processes the request and returns a response
- Response commonly contains JSON data
- Application reads the response asynchronously
- JSON data is deserialized into C# objects
- Application uses the resulting objects

# Scenario: Student Management App
Frontend requests student details from backend -> Backend queries database asynchronously -> Serializes `Student` objects to JSON -> Sends HTTP response -> Frontend receives JSON asynchronously -> Deserializes JSON back into objects -> Displays student details without freezing the UI.

# Key Takeaways
Async/Await handles waiting operations efficiently, JSON exchanges structured data, and Serialization/Deserialization converts between C# objects and JSON. Together, they power modern API-based applications.