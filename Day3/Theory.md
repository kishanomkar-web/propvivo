Below is a complete, lecture-style set of notes on Object-Oriented Programming (OOP), OOP Principles, and SOLID Principles in C#.

I've structured it like a lecturer teaching a student from the fundamentals to advanced concepts. It includes definitions, explanations, C# code examples, real-world analogies, practical scenarios, comparisons, and interview-relevant concepts.

You can directly copy this into a .md (Markdown) file.

Writing

Complete Guide to OOP Concepts, OOP Principles, and SOLID Principles in C#

Table of Contents

1. Introduction to Object-Oriented Programming
2. Understanding Classes and Objects
3. Four Pillars of OOP
   - Encapsulation
   - Abstraction
   - Inheritance
   - Polymorphism
4. Important OOP Concepts in C#
   - Constructors
   - Destructors
   - Access Modifiers
   - Static Members
   - Properties
   - Fields and Methods
   - Abstract Classes
   - Interfaces
   - Method Overloading
   - Method Overriding
   - Association, Aggregation, and Composition
5. Relationships Between Classes
6. SOLID Principles
   - Single Responsibility Principle
   - Open/Closed Principle
   - Liskov Substitution Principle
   - Interface Segregation Principle
   - Dependency Inversion Principle
7. Dependency Injection in C#
8. Composition vs Inheritance
9. Common OOP Design Mistakes
10. Real-World Application Example
11. Summary and Best Practices

1. Introduction to Object-Oriented Programming (OOP)

1.1 What is OOP?

Object-Oriented Programming (OOP) is a programming paradigm in which software is designed around objects rather than just functions and procedures.

An object represents a real-world or conceptual entity that contains:

- Data (Properties/Attributes)
- Behaviour (Methods/Functions)

For example, consider a Car.

A car has data:

- Brand
- Model
- Color
- Speed

A car also has behaviour:

- Start()
- Stop()
- Accelerate()
- Brake()

In OOP, we represent this real-world entity using a class and create objects from that class.

Example in C#

csharp

public class Car
{
    public string Brand { get; set; }
    public string Color { get; set; }

    public void Start()
    {
        Console.WriteLine("Car started");
    }

    public void Stop()
    {
        Console.WriteLine("Car stopped");
    }
}


Creating an object:

csharp

Car car = new Car();

car.Brand = "BMW";
car.Color = "Black";

car.Start();


Output:

text

Car started


1.2 Why Do We Need OOP?

Imagine building an application without OOP.

All variables, functions, and business logic might exist in one large program.

As the application grows:

- Code becomes difficult to maintain.
- The same logic gets duplicated.
- Changes become risky.
- Testing becomes difficult.
- Different developers may interfere with each other's code.
- Adding new features becomes complicated.

OOP helps solve these problems by organizing code into reusable, independent, and logically connected components.

Advantages of OOP

1. Code Reusability: We can reuse existing classes through inheritance and composition.
2. Maintainability: Code is organized into separate classes.
3. Security: Encapsulation helps protect internal data.
4. Flexibility: Polymorphism allows different implementations of the same behaviour.
5. Scalability: Applications can grow without putting all logic into a single component.
6. Testability: Dependencies can be isolated and replaced during testing.

2. Understanding Classes and Objects

Before understanding the four pillars of OOP, we must understand two fundamental concepts: Class and Object.

2.1 What is a Class?

A class is a blueprint or template used to create objects.

It defines what data an object will contain and what operations it can perform.

Think of a house blueprint.

A blueprint describes:

- Number of rooms
- Number of doors
- Windows
- Structure

However, the blueprint itself is not an actual house.

Similarly, a class is not an actual object. It is simply a definition.

Example

csharp

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }

    public void Study()
    {
        Console.WriteLine($"{Name} is studying.");
    }
}


Here:

- Student is the class.
- Id and Name are properties.
- Study() is a method.

2.2 What is an Object?

An object is an instance of a class.

When we create an object using the new keyword, memory is allocated for that object.

csharp

Student student1 = new Student();

student1.Id = 101;
student1.Name = "Rahul";

student1.Study();


We can create multiple objects from the same class.

csharp

Student student1 = new Student
{
    Id = 101,
    Name = "Rahul"
};

Student student2 = new Student
{
    Id = 102,
    Name = "Amit"
};


Both objects share the same class definition but maintain their own instance data.

2.3 Difference Between Class and Object

Class | Object
Blueprint or template | Instance of a class
Logical definition | Runtime entity
Defines properties and methods | Contains actual instance data
Declared using class keyword | Commonly created using new
One class can create many objects | Every object belongs to a type

3. The Four Pillars of OOP

The four major principles of Object-Oriented Programming are:

1. Encapsulation
2. Abstraction
3. Inheritance
4. Polymorphism

These principles help us design applications that are reusable, maintainable, flexible, and easier to understand.

4. Encapsulation

4.1 What is Encapsulation?

Encapsulation is the process of combining data and the methods that operate on that data inside a single unit (class), while controlling how that data can be accessed or modified.

In simple words:

Encapsulation means protecting an object's internal data and allowing controlled access through public methods or properties.

Real-World Example

Consider a bank account.

A customer should not be able to directly change their account balance.

For example, this should not be allowed:

csharp

account.Balance = 1000000;


Instead, the customer should deposit or withdraw money through controlled operations.

The bank account controls how its balance changes.

This is encapsulation.

4.2 Encapsulation in C#

We achieve encapsulation using:

- Classes
- Access modifiers
- Private fields
- Public properties
- Methods

Example Without Encapsulation

csharp

public class BankAccount
{
    public decimal Balance;
}


Usage:

csharp

BankAccount account = new BankAccount();

account.Balance = -50000;


There is no validation.

Anyone can assign an invalid value.

Example With Encapsulation

csharp

public class BankAccount
{
    private decimal _balance;

    public decimal Balance
    {
        get { return _balance; }
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Deposit amount must be positive.");
        }

        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Withdrawal amount must be positive.");
        }

        if (amount > _balance)
        {
            throw new InvalidOperationException(
                "Insufficient balance.");
        }

        _balance -= amount;
    }
}


Usage:

csharp

BankAccount account = new BankAccount();

account.Deposit(10000);
account.Withdraw(2000);

Console.WriteLine(account.Balance);


Output:

text

8000


Notice that:

- _balance is private.
- The user cannot directly modify it.
- Deposit() and Withdraw() control modifications.
- Business rules are enforced inside the class.

4.3 Benefits of Encapsulation

1. Protects data from invalid modifications.
2. Provides controlled access.
3. Makes code easier to maintain.
4. Keeps business rules in one place.
5. Reduces dependencies between different parts of the application.

4.4 Important Point

Encapsulation is not simply making every field private.

It is about maintaining control over the object's valid state.

For example:

csharp

public string Name { get; set; }


This property provides public read and write access.

If the application requires validation, we can use:

csharp

private string _name;

public string Name
{
    get => _name;

    set
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Name cannot be empty.");
        }

        _name = value;
    }
}


5. Abstraction

5.1 What is Abstraction?

Abstraction means hiding unnecessary implementation details and exposing only the essential functionality to the user.

In simple words:

Abstraction tells us what an object does, without necessarily exposing how it does it.

Real-World Example

Consider an ATM machine.

When we withdraw money, we:

1. Insert our card.
2. Enter our PIN.
3. Select the withdrawal option.
4. Enter the amount.

We do not need to understand:

- How the ATM communicates with the bank server.
- How the account balance is retrieved.
- How the transaction is processed internally.
- How the cash dispenser operates.

The ATM exposes only the functionality we need.

That is abstraction.

5.2 Abstraction in C#

C# primarily provides abstraction through:

1. Abstract classes
2. Interfaces

5.3 Abstract Class

An abstract class is a class that cannot be instantiated directly.

It can contain:

- Abstract methods
- Normal methods
- Fields
- Properties
- Constructors
- Static members

An abstract method has no implementation in the abstract class. A derived concrete class must implement it.

Example

csharp

public abstract class Payment
{
    public abstract void Pay(decimal amount);

    public void PrintReceipt()
    {
        Console.WriteLine("Receipt generated.");
    }
}


Implementation:

csharp

public class CreditCardPayment : Payment
{
    public override void Pay(decimal amount)
    {
        Console.WriteLine(
            $"Paid {amount} using Credit Card.");
    }
}


Usage:

csharp

Payment payment = new CreditCardPayment();

payment.Pay(5000);
payment.PrintReceipt();


Output:

text

Paid 5000 using Credit Card.
Receipt generated.


The user interacts with the Payment abstraction without needing to know the internal payment implementation.

5.4 Interface

An interface defines a contract that implementing classes must fulfil.

It describes what functionality a class promises to provide.

Example

csharp

public interface IPayment
{
    void Pay(decimal amount);
}


Implementations:

csharp

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine("Credit card payment completed.");
    }
}

public class UpiPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine("UPI payment completed.");
    }
}


Usage:

csharp

IPayment payment = new UpiPayment();

payment.Pay(1000);


5.5 Abstract Class vs Interface

Abstract Class | Interface
Defines a common base type | Defines a contract
Can contain instance fields | Cannot contain instance fields
Can have constructors | Cannot have instance constructors
Can contain abstract and implemented methods | Can contain method declarations and, in modern C#, default implementations
A class can inherit only one class | A class can implement multiple interfaces
Supports shared implementation and state | Primarily supports contracts and capabilities
Uses the abstract keyword | Uses the interface keyword

When Should We Use an Abstract Class?

Use an abstract class when:

- Several related classes share common behaviour.
- You want to provide common implementation.
- You need common instance state.
- Derived classes should follow a shared base-class structure.

When Should We Use an Interface?

Use an interface when:

- Different classes need to follow the same contract.
- Classes are not necessarily related through inheritance.
- You want loose coupling.
- You need multiple capabilities on a single class.
- You want to support dependency injection.

Important Interview Point

An abstract class represents a common base type, whereas an interface represents a contract or capability.

For example:

- Car is a Vehicle: inheritance.
- Car can be started: an interface such as IStartable.

6. Inheritance

6.1 What is Inheritance?

Inheritance is an OOP mechanism through which one class acquires the properties and behaviours of another class.

The class being inherited from is called:

- Base class
- Parent class
- Superclass

The class that inherits is called:

- Derived class
- Child class
- Subclass

Real-World Example

Consider an organization.

There is a common Employee type.

Different employees include:

- Manager
- Developer
- Tester

All employees may share:

- EmployeeId
- Name
- Department

However, their responsibilities differ.

Instead of repeating common properties in every class, we can define a common Employee class and inherit from it.

6.2 Inheritance in C#

csharp

public class Employee
{
    public int EmployeeId { get; set; }

    public string Name { get; set; }

    public void DisplayDetails()
    {
        Console.WriteLine(
            $"{EmployeeId} - {Name}");
    }
}


Derived class:

csharp

public class Developer : Employee
{
    public void WriteCode()
    {
        Console.WriteLine("Developer is writing code.");
    }
}


Usage:

csharp

Developer developer = new Developer();

developer.EmployeeId = 101;
developer.Name = "Rahul";

developer.DisplayDetails();
developer.WriteCode();


The Developer class automatically receives accessible members from Employee.

6.3 Types of Inheritance

Common inheritance structures include:

1. Single Inheritance

One child class inherits from one parent class.

text

Animal
   |
  Dog


csharp

public class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eating...");
    }
}

public class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Barking...");
    }
}


2. Multilevel Inheritance

A class inherits from a class that itself inherits from another class.

text

Animal
   |
 Mammal
   |
  Dog


csharp

public class Animal
{
    public void Eat() { }
}

public class Mammal : Animal
{
    public void Walk() { }
}

public class Dog : Mammal
{
    public void Bark() { }
}


3. Hierarchical Inheritance

Multiple child classes inherit from the same parent class.

text

       Animal
       /    \
      Dog   Cat


csharp

public class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eating...");
    }
}

public class Dog : Animal
{
    public void Bark() { }
}

public class Cat : Animal
{
    public void Meow() { }
}


4. Multiple Inheritance

Multiple inheritance means inheriting from multiple parent classes.

C# does not support multiple inheritance of classes.

The following is not valid:

csharp

public class C : A, B
{
}


However, C# supports implementing multiple interfaces.

csharp

public interface IWalkable
{
    void Walk();
}

public interface ISwimmable
{
    void Swim();
}

public class Duck : IWalkable, ISwimmable
{
    public void Walk()
    {
        Console.WriteLine("Duck walks.");
    }

    public void Swim()
    {
        Console.WriteLine("Duck swims.");
    }
}


6.4 Advantages of Inheritance

1. Code reusability.
2. Reduced duplication.
3. Common behaviour can be maintained in one place.
4. Supports runtime polymorphism.
5. Helps model genuine IS-A relationships.

6.5 Disadvantages of Inheritance

1. Tight coupling between parent and child classes.
2. Changes in the base class can affect derived classes.
3. Deep inheritance hierarchies become difficult to understand.
4. Inheritance can lead to incorrect class relationships.

Important: Do not use inheritance just to reuse code. Use it when a genuine IS-A relationship exists.

7. Polymorphism

7.1 What is Polymorphism?

Polymorphism means one interface or common operation can represent multiple forms of behaviour.

The word polymorphism comes from:

- Poly = Many
- Morph = Forms

In simple words:

The same method call can produce different behaviours depending on the object or arguments involved.

Real-World Example

Consider a person using a payment application.

The person selects Pay().

Payment may happen through:

- Credit Card
- Debit Card
- UPI
- Net Banking

The operation is the same: Pay().

But the implementation differs.

This is polymorphism.

7.2 Types of Polymorphism in C#

There are two commonly discussed types:

1. Compile-time polymorphism
2. Runtime polymorphism

7.3 Compile-Time Polymorphism

Compile-time polymorphism is achieved mainly through method overloading and operator overloading.

The compiler determines which method should be called based on the available method signatures and arguments.

Method Overloading

Method overloading means defining multiple methods with the same name but different parameter lists.

Differences can include:

- Number of parameters.
- Types of parameters.
- Order of parameter types.

Example:

csharp

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }

    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    public double Add(double a, double b)
    {
        return a + b;
    }
}


Usage:

csharp

Calculator calculator = new Calculator();

Console.WriteLine(calculator.Add(10, 20));

Console.WriteLine(calculator.Add(10, 20, 30));

Console.WriteLine(calculator.Add(10.5, 20.5));


Output:

text

30
60
31


Important Point

Changing only the return type does not create a valid method overload.

Invalid example:

csharp

public int Add(int a, int b)
{
    return a + b;
}

// Invalid overload: only return type differs.
public double Add(int a, int b)
{
    return a + b;
}


7.4 Runtime Polymorphism

Runtime polymorphism occurs when an overridden method is selected based on the actual runtime object.

It is achieved through:

- Inheritance
- Virtual methods
- Method overriding

Method Overriding

Method overriding means redefining a base class's virtual or abstract method in a derived class.

The derived class provides its own implementation.

Example:

csharp

public class Animal
{
    public virtual void Sound()
    {
        Console.WriteLine("Animal makes a sound.");
    }
}


Derived classes:

csharp

public class Dog : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Dog barks.");
    }
}

public class Cat : Animal
{
    public override void Sound()
    {
        Console.WriteLine("Cat meows.");
    }
}


Usage:

csharp

Animal animal1 = new Dog();
Animal animal2 = new Cat();

animal1.Sound();
animal2.Sound();


Output:

text

Dog barks.
Cat meows.


Notice something important:

The reference type is Animal, but the actual objects are Dog and Cat.

The runtime determines which overridden implementation should execute.

This is runtime polymorphism.

7.5 Overloading vs Overriding

Method Overloading | Method Overriding
Same method name with different signatures | Derived class redefines inherited virtual or abstract behaviour
Usually occurs within the same class | Requires inheritance
Compile-time polymorphism | Runtime polymorphism
Parameter list must differ | Signature must match the overridden method
Does not require virtual | Requires virtual, abstract, or an overridable inherited member
Compiler selects overload | Runtime dispatch selects override

7.6 Important Keywords

virtual

Allows a method to be overridden in a derived class.

csharp

public virtual void Display()
{
}


override

Provides a new implementation of an inherited virtual or abstract method.

csharp

public override void Display()
{
}


new

Hides an inherited member rather than overriding its virtual behaviour.

csharp

public class Parent
{
    public void Show()
    {
        Console.WriteLine("Parent");
    }
}

public class Child : Parent
{
    public new void Show()
    {
        Console.WriteLine("Child");
    }
}


The difference matters because method hiding is resolved differently from virtual dispatch.

8. Important OOP Concepts in C#

Now that we understand the four pillars, let's explore other important concepts that are frequently used in real-world C# applications.

8.1 Constructors

A constructor is a special member of a class that executes when an object is created.

Its main purpose is to initialize the object's state.

Characteristics:

- Has the same name as the class.
- Does not have a return type.
- Executes during object creation.
- Can be overloaded.

Default Constructor

csharp

public class Student
{
    public Student()
    {
        Console.WriteLine("Student object created.");
    }
}


Usage:

csharp

Student student = new Student();


Parameterized Constructor

csharp

public class Student
{
    public int Id { get; set; }

    public string Name { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }
}


Usage:

csharp

Student student = new Student(101, "Rahul");


Constructor Overloading

csharp

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; }

    public Employee()
    {
        Id = 0;
        Name = "Unknown";
    }

    public Employee(int id, string name)
    {
        Id = id;
        Name = name;
    }
}


Static Constructor

A static constructor initializes static data or performs static initialization.

csharp

public class Configuration
{
    public static string ApplicationName;

    static Configuration()
    {
        ApplicationName = "MyApplication";
    }
}


Characteristics:

- Has no access modifier.
- Takes no parameters.
- Executes automatically.
- Executes at most once per type initialization.

8.2 Destructor

A destructor is a special member that may be invoked by the garbage collector before an object is reclaimed.

In C#, destructors are called finalizers.

csharp

public class Demo
{
    ~Demo()
    {
        Console.WriteLine("Finalizer executed.");
    }
}


Important points:

- A destructor has the same name as the class prefixed with ~.
- It cannot be called directly.
- Its execution timing is not deterministic.
- It is not a substitute for disposing unmanaged resources.

For deterministic resource cleanup, C# provides IDisposable and the using statement.

Example:

csharp

using (var file = new FileStream(
    "test.txt",
    FileMode.OpenOrCreate))
{
    // Work with the file.
}


The Dispose() method is called when execution leaves the using scope.

8.3 Access Modifiers

Access modifiers control the visibility and accessibility of class members.

C# provides several access modifiers.

Modifier | Accessibility
public | Accessible from anywhere allowed by the type's visibility
private | Accessible only within the containing type
protected | Accessible within the containing type and derived types
internal | Accessible within the same assembly
protected internal | Same assembly OR derived types
private protected | Same assembly AND derived types

Example:

csharp

public class Employee
{
    public string Name;

    private decimal Salary;

    protected int EmployeeId;

    internal string Department;

    protected internal string Role;

    private protected int Grade;
}


Why Are Access Modifiers Important?

They support encapsulation by controlling which parts of a class can be accessed from outside.

A good practice is to expose only the members that consumers actually need.

8.4 Properties

Properties provide controlled access to fields.

They use get and set accessors.

csharp

public class Student
{
    private int _age;

    public int Age
    {
        get
        {
            return _age;
        }

        set
        {
            if (value < 0)
            {
                throw new ArgumentException(
                    "Age cannot be negative.");
            }

            _age = value;
        }
    }
}


Auto-Implemented Properties

When no additional logic is required:

csharp

public string Name { get; set; }


Read-Only Property

csharp

public string Name { get; }


It can be assigned in a constructor or initializer, subject to the applicable C# rules.

Private Setter

csharp

public int Id { get; private set; }


External code can read the Id but cannot directly assign it.

8.5 Static Members

Static members belong to the class itself rather than individual objects.

Example:

csharp

public class Employee
{
    public static int EmployeeCount = 0;

    public Employee()
    {
        EmployeeCount++;
    }
}


Usage:

csharp

Employee e1 = new Employee();
Employee e2 = new Employee();

Console.WriteLine(Employee.EmployeeCount);


Output:

text

2


Static members are shared across instances of the same type.

8.6 Sealed Class

A sealed class cannot be inherited.

csharp

public sealed class SecurityManager
{
    public void Authenticate()
    {
        Console.WriteLine("Authenticated.");
    }
}


The following is invalid:

csharp

public class CustomSecurity : SecurityManager
{
}


A method can also be sealed when overriding another method, preventing further overriding down the inheritance hierarchy.

8.7 Partial Class

A partial class allows a class definition to be split across multiple files.

File 1:

csharp

public partial class Employee
{
    public int Id { get; set; }
}


File 2:

csharp

public partial class Employee
{
    public string Name { get; set; }
}


The compiler combines these definitions into one class.

Partial classes are commonly used by code generators and UI frameworks.

9. Association, Aggregation, and Composition

These concepts explain relationships between objects.

They are particularly important when designing real-world applications.

9.1 Association

Association represents a relationship between two independent objects.

Example:

A Teacher teaches Students.

Both Teacher and Student can exist independently.

csharp

public class Teacher
{
    public void Teach(Student student)
    {
        Console.WriteLine("Teacher is teaching.");
    }
}

public class Student
{
    public string Name { get; set; }
}


The Teacher uses a Student object, but does not necessarily own its lifecycle.

9.2 Aggregation

Aggregation represents a weak HAS-A relationship.

The contained object can exist independently of the container.

Example:

A Department has Employees.

If the Department is removed, the Employees can still exist.

csharp

public class Employee
{
    public string Name { get; set; }
}

public class Department
{
    public List<Employee> Employees { get; set; }

    public Department(List<Employee> employees)
    {
        Employees = employees;
    }
}


The Employee objects are created independently and passed into the Department.

9.3 Composition

Composition represents a strong ownership relationship.

The containing object owns and manages the lifecycle of its component objects.

Example:

A House contains Rooms.

csharp

public class Room
{
    public string Name { get; set; }

    public Room(string name)
    {
        Name = name;
    }
}

public class House
{
    private readonly List<Room> _rooms;

    public House()
    {
        _rooms = new List<Room>
        {
            new Room("Bedroom"),
            new Room("Kitchen"),
            new Room("Living Room")
        };
    }
}


Here, House creates and manages its Room objects.

Note: C# does not enforce composition automatically. It is a design relationship established through ownership and lifecycle management.

9.4 Comparison

Association | Aggregation | Composition
General relationship | Weak HAS-A relationship | Strong ownership relationship
Objects are independent | Child can exist independently | Component lifecycle is tied to owner conceptually
No ownership implied | Shared or external ownership | Exclusive ownership is generally intended
Example: Teacher and Student | Department and Employee | House and Room

10. SOLID Principles

Now we come to one of the most important topics in object-oriented software design.

Understanding OOP is not enough to build maintainable enterprise applications.

We also need to understand how to organize classes and their dependencies properly.

This is where SOLID principles become important.

10.1 What Are SOLID Principles?

SOLID is an acronym representing five software design principles introduced and popularized in object-oriented software engineering.

The five principles are:

Letter | Principle
S | Single Responsibility Principle
O | Open/Closed Principle
L | Liskov Substitution Principle
I | Interface Segregation Principle
D | Dependency Inversion Principle

The main objective of SOLID is to make software:

- Maintainable
- Extensible
- Testable
- Reusable
- Flexible
- Less tightly coupled

Let's understand each principle using practical C# examples.

11. Single Responsibility Principle (SRP)

11.1 Definition

A class should have only one reason to change.

In simple words:

A class should have one clearly defined responsibility.

This does not mean a class should contain only one method.

It means that all the methods and properties inside a class should belong to one cohesive responsibility.

11.2 Real-World Example

Consider an Employee Management System.

Suppose we have an Employee class that:

1. Stores employee details.
2. Calculates salary.
3. Saves employee information to the database.
4. Generates employee reports.
5. Sends employee emails.

This class has too many responsibilities.

If the database changes, the class must change.

If the email service changes, the class must change.

If salary calculation changes, the class must change.

This creates a maintenance problem.

11.3 Bad Example: Violating SRP

csharp

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Salary { get; set; }

    public decimal CalculateSalary()
    {
        return Salary;
    }

    public void SaveToDatabase()
    {
        Console.WriteLine("Saving employee to database.");
    }

    public void GenerateReport()
    {
        Console.WriteLine("Generating employee report.");
    }

    public void SendEmail()
    {
        Console.WriteLine("Sending email.");
    }
}


The Employee class is responsible for:

- Employee data.
- Salary calculation.
- Database operations.
- Report generation.
- Email communication.

This violates SRP.

11.4 Good Example: Following SRP

Separate responsibilities into different classes.

Employee

csharp

public class Employee
{
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Salary { get; set; }
}


SalaryCalculator

csharp

public class SalaryCalculator
{
    public decimal Calculate(Employee employee)
    {
        return employee.Salary;
    }
}


EmployeeRepository

csharp

public class EmployeeRepository
{
    public void Save(Employee employee)
    {
        Console.WriteLine("Employee saved to database.");
    }
}


EmployeeReportGenerator

csharp

public class EmployeeReportGenerator
{
    public void Generate(Employee employee)
    {
        Console.WriteLine(
            $"Report generated for {employee.Name}");
    }
}


EmailService

csharp

public class EmailService
{
    public void SendEmail(string email)
    {
        Console.WriteLine($"Email sent to {email}");
    }
}


Now every class has a focused responsibility.

11.5 Benefits of SRP

1. Easier maintenance.
2. Better testability.
3. Reduced coupling.
4. Easier debugging.
5. Changes in one responsibility have less impact on other responsibilities.

11.6 When Should We Apply SRP?

Whenever a class starts handling multiple unrelated concerns, consider separating those concerns into dedicated classes.

However, do not create unnecessary classes for every small operation.

The goal is high cohesion, not maximum class count.

12. Open/Closed Principle (OCP)

12.1 Definition

Software entities such as classes, modules, and methods should be:

Open for extension but closed for modification.

In simple words:

We should be able to introduce new functionality without repeatedly changing stable, existing code.

12.2 Real-World Example

Imagine an e-commerce application supporting multiple payment methods.

Initially, the application supports:

- Credit Card
- UPI

Later, the business wants to support:

- PayPal
- Net Banking
- Wallet

A poor design requires modifying the same payment-processing method every time a new payment method is introduced.

A better design allows new payment implementations to be added independently.

12.3 Bad Example: Violating OCP

csharp

public class PaymentService
{
    public void Pay(string paymentType, decimal amount)
    {
        if (paymentType == "CreditCard")
        {
            Console.WriteLine("Credit card payment.");
        }
        else if (paymentType == "UPI")
        {
            Console.WriteLine("UPI payment.");
        }
        else if (paymentType == "PayPal")
        {
            Console.WriteLine("PayPal payment.");
        }
    }
}


Every time we add a new payment method, we must modify PaymentService.

As the number of payment methods increases, the class becomes difficult to maintain.

12.4 Good Example: Following OCP

First, create an abstraction.

csharp

public interface IPayment
{
    void Pay(decimal amount);
}


Implement different payment methods.

Credit Card

csharp

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine(
            $"Credit card payment: {amount}");
    }
}


UPI

csharp

public class UpiPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine(
            $"UPI payment: {amount}");
    }
}


PayPal

csharp

public class PayPalPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine(
            $"PayPal payment: {amount}");
    }
}


Payment service:

csharp

public class PaymentService
{
    public void ProcessPayment(
        IPayment payment,
        decimal amount)
    {
        payment.Pay(amount);
    }
}


Usage:

csharp

PaymentService service = new PaymentService();

IPayment payment = new UpiPayment();

service.ProcessPayment(payment, 1000);


Later, if we introduce NetBankingPayment, we simply create another class implementing IPayment.

The existing PaymentService does not need modification.

12.5 Benefits of OCP

1. New features can be added with fewer changes to existing code.
2. Reduces the risk of breaking existing functionality.
3. Encourages abstraction and polymorphism.
4. Improves extensibility.
5. Makes unit testing easier.

12.6 Important Point

OCP does not mean that existing code must never change.

Requirements, bugs, and architectural changes sometimes require modification.

The principle encourages designing stable parts of the system so that common extensions do not require modifying their core logic.

13. Liskov Substitution Principle (LSP)

13.1 Definition

Objects of a base class should be replaceable with objects of its derived classes without breaking the correctness of the application.

In simple words:

A child class should behave in a way that is consistent with the expectations established by its parent class.

13.2 Real-World Example

Consider a Bird class.

Every bird is expected to be able to fly.

Now suppose we create:

- Sparrow
- Eagle
- Penguin

A Sparrow can fly.

An Eagle can fly.

A Penguin cannot fly.

If Bird defines a Fly() method that every derived class is expected to support, Penguin cannot correctly fulfil that contract.

This indicates a poor inheritance design.

13.3 Bad Example: Violating LSP

csharp

public class Bird
{
    public virtual void Fly()
    {
        Console.WriteLine("Bird is flying.");
    }
}

public class Sparrow : Bird
{
    public override void Fly()
    {
        Console.WriteLine("Sparrow is flying.");
    }
}

public class Penguin : Bird
{
    public override void Fly()
    {
        throw new NotSupportedException(
            "Penguins cannot fly.");
    }
}


Now consider:

csharp

public void MakeBirdFly(Bird bird)
{
    bird.Fly();
}


Usage:

csharp

MakeBirdFly(new Sparrow());
MakeBirdFly(new Penguin());


The second call throws an exception.

The derived Penguin object cannot safely replace the Bird object in code that expects every Bird to fly.

This violates LSP.

13.4 Good Example: Following LSP

Separate general bird behaviour from flying behaviour.

csharp

public abstract class Bird
{
    public abstract void Eat();
}


Create a separate interface:

csharp

public interface IFlyable
{
    void Fly();
}


Sparrow:

csharp

public class Sparrow : Bird, IFlyable
{
    public override void Eat()
    {
        Console.WriteLine("Sparrow eats seeds.");
    }

    public void Fly()
    {
        Console.WriteLine("Sparrow is flying.");
    }
}


Penguin:

csharp

public class Penguin : Bird
{
    public override void Eat()
    {
        Console.WriteLine("Penguin eats fish.");
    }
}


Now:

- Sparrow is a Bird and can Fly.
- Penguin is a Bird but does not claim to be Flyable.

The design accurately represents the behaviour of each type.

13.5 Important Rules of LSP

A derived class should not:

1. Remove expected functionality from the parent class.
2. Unexpectedly throw exceptions for operations the parent contract promises to support.
3. Require stronger preconditions than the parent method.
4. Provide weaker postconditions than the parent method.
5. Break important invariants of the base class.

For example, if a base method accepts any positive amount, a derived implementation should not unexpectedly reject valid positive amounts without changing the contract.

13.6 Benefits of LSP

1. Reliable inheritance.
2. Predictable behaviour.
3. Better polymorphism.
4. Easier extension.
5. Fewer unexpected runtime errors.

14. Interface Segregation Principle (ISP)

14.1 Definition

Clients should not be forced to depend on interfaces they do not use.

In simple words:

Instead of creating one large interface containing many unrelated methods, create smaller, focused interfaces.

14.2 Real-World Example

Imagine a machine interface that contains:

- Print()
- Scan()
- Fax()

Now consider a simple printer that can only print.

If it implements the entire interface, it must provide implementations for Scan() and Fax(), even though it does not support them.

This creates unnecessary dependencies.

14.3 Bad Example: Violating ISP

csharp

public interface IMachine
{
    void Print();

    void Scan();

    void Fax();
}


A basic printer:

csharp

public class BasicPrinter : IMachine
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }

    public void Scan()
    {
        throw new NotSupportedException();
    }

    public void Fax()
    {
        throw new NotSupportedException();
    }
}


This class is forced to implement functionality it does not support.

14.4 Good Example: Following ISP

Split the interface into smaller interfaces.

csharp

public interface IPrinter
{
    void Print();
}

public interface IScanner
{
    void Scan();
}

public interface IFax
{
    void Fax();
}


Basic printer:

csharp

public class BasicPrinter : IPrinter
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }
}


Advanced printer:

csharp

public class AdvancedPrinter :
    IPrinter,
    IScanner,
    IFax
{
    public void Print()
    {
        Console.WriteLine("Printing...");
    }

    public void Scan()
    {
        Console.WriteLine("Scanning...");
    }

    public void Fax()
    {
        Console.WriteLine("Faxing...");
    }
}


Now every class implements only the functionality it actually supports.

14.5 Benefits of ISP

1. Smaller interfaces.
2. Reduced unnecessary dependencies.
3. Easier implementation.
4. Better testability.
5. More flexible application design.

14.6 Important Point

ISP is not about making every interface contain only one method.

It is about grouping methods according to the needs of their consumers.

A cohesive interface with several related methods is perfectly acceptable.

15. Dependency Inversion Principle (DIP)

15.1 Definition

High-level modules should not depend on low-level modules.

Both should depend on abstractions.

Abstractions should not depend on details. Details should depend on abstractions.

This is one of the most important SOLID principles in modern C# application development.

15.2 First Understand High-Level and Low-Level Modules

Consider an e-commerce application.

High-level module:

- OrderService

It contains important business logic.

Low-level modules:

- SqlOrderRepository
- EmailService
- SmsService

They perform implementation-specific operations.

If OrderService directly creates and depends on SqlOrderRepository, the business logic becomes tightly coupled to the database implementation.

If we later change SQL Server to MongoDB, OrderService may require changes.

DIP helps remove this dependency.

15.3 Bad Example: Violating DIP

csharp

public class SqlOrderRepository
{
    public void Save()
    {
        Console.WriteLine("Order saved in SQL Server.");
    }
}


csharp

public class OrderService
{
    private readonly SqlOrderRepository _repository;

    public OrderService()
    {
        _repository = new SqlOrderRepository();
    }

    public void CreateOrder()
    {
        _repository.Save();
    }
}


Problems:

- OrderService directly depends on SqlOrderRepository.
- Database implementation is tightly coupled.
- Replacing SQL Server becomes difficult.
- Unit testing becomes harder.
- The high-level business module controls its own infrastructure dependency.

15.4 Good Example: Following DIP

Step 1: Create an Abstraction

csharp

public interface IOrderRepository
{
    void Save();
}


Step 2: Implement the Abstraction

csharp

public class SqlOrderRepository : IOrderRepository
{
    public void Save()
    {
        Console.WriteLine("Order saved in SQL Server.");
    }
}


Another implementation:

csharp

public class MongoOrderRepository : IOrderRepository
{
    public void Save()
    {
        Console.WriteLine("Order saved in MongoDB.");
    }
}


Step 3: Inject the Abstraction into the High-Level Module

csharp

public class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public void CreateOrder()
    {
        _repository.Save();
    }
}


Step 4: Use Dependency Injection

csharp

IOrderRepository repository = new SqlOrderRepository();

OrderService service = new OrderService(repository);

service.CreateOrder();


Now OrderService depends on IOrderRepository rather than a concrete database implementation.

We can replace the repository without changing OrderService.

15.5 Benefits of DIP

1. Loose coupling.
2. Easier unit testing.
3. Flexible implementations.
4. Better maintainability.
5. Easier replacement of infrastructure components.
6. Supports dependency injection.

16. Dependency Inversion vs Dependency Injection

These two concepts are often confused.

They are related, but they are not the same.

16.1 Dependency Inversion Principle

DIP is a software design principle.

It tells us how dependencies should be structured.

High-level and low-level modules should depend on abstractions.

16.2 Dependency Injection

Dependency Injection (DI) is a technique used to provide an object's dependencies from outside rather than having the object create those dependencies itself.

In simple words:

Instead of a class creating the objects it needs, another component provides those objects.

Without Dependency Injection

csharp

public class OrderService
{
    private readonly EmailService _emailService;

    public OrderService()
    {
        _emailService = new EmailService();
    }
}


OrderService creates its own dependency.

With Dependency Injection

csharp

public interface IEmailService
{
    void SendEmail(string message);
}


csharp

public class EmailService : IEmailService
{
    public void SendEmail(string message)
    {
        Console.WriteLine(message);
    }
}


csharp

public class OrderService
{
    private readonly IEmailService _emailService;

    public OrderService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public void PlaceOrder()
    {
        _emailService.SendEmail("Order placed successfully.");
    }
}


The dependency is passed through the constructor.

This is called Constructor Injection.

17. Types of Dependency Injection

There are three commonly discussed forms of dependency injection.

17.1 Constructor Injection

Dependencies are passed through the constructor.

csharp

public class EmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(
        IEmployeeRepository repository)
    {
        _repository = repository;
    }
}


This is generally the preferred approach for required dependencies.

17.2 Property Injection

Dependencies are provided through public properties.

csharp

public class EmployeeService
{
    public IEmployeeRepository Repository { get; set; }
}


This can be useful for optional dependencies, although it requires ensuring the dependency is assigned before use.

17.3 Method Injection

Dependencies are passed directly to a method.

csharp

public class ReportService
{
    public void GenerateReport(
        IReportFormatter formatter)
    {
        formatter.Format();
    }
}


This is useful when a dependency is needed only for one particular operation.

17.4 Comparison

Constructor Injection | Property Injection | Method Injection
Passed through constructor | Passed through property | Passed through method
Best for required dependencies | Useful for optional dependencies | Useful for operation-specific dependencies
Makes dependencies explicit | Dependency may be assigned later | Dependency is explicit per operation
Commonly preferred | Used selectively | Used selectively

18. Dependency Injection in ASP.NET Core

ASP.NET Core provides a built-in dependency injection container.

We register dependencies in Program.cs.

Example:

csharp

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();

builder.Services.AddScoped<OrderService>();

var app = builder.Build();

app.Run();


Now ASP.NET Core can create OrderService and automatically provide the required IOrderRepository implementation.

Example service:

csharp

public class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public void CreateOrder()
    {
        _repository.Save();
    }
}


Example controller:

csharp

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public IActionResult CreateOrder()
    {
        _orderService.CreateOrder();

        return Ok("Order created.");
    }
}


The framework resolves the dependency chain automatically.

18.1 Dependency Injection Lifetimes

ASP.NET Core provides three commonly used service lifetimes.

Transient

csharp

builder.Services.AddTransient<IEmailService, EmailService>();


A new service instance is created each time the service is requested from the container.

Useful for lightweight, stateless services.

Scoped

csharp

builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();


A single instance is generally shared within one dependency injection scope.

In typical ASP.NET Core web applications, a scope is created for each HTTP request.

Useful for services such as request-scoped business services and Entity Framework Core DbContext.

Singleton

csharp

builder.Services.AddSingleton<IConfigurationService, ConfigurationService>();


A single instance is shared throughout the application's service provider lifetime.

Useful for services that are safe to share across threads and whose state is appropriately managed.

18.2 Lifetime Comparison

Lifetime | Instance Behaviour
Transient | New instance each time it is resolved
Scoped | One instance per scope
Singleton | One instance for the service provider lifetime

Important: Captive Dependency

A singleton should not directly depend on a scoped service in a way that causes the scoped service to be held for the singleton's lifetime.

For example, injecting a scoped DbContext directly into a singleton can create lifetime problems.

Always understand the lifetimes of dependencies before registering services.

19. Composition vs Inheritance

This is another important design concept.

19.1 Inheritance

Inheritance represents an IS-A relationship.

Example:

text

Car IS-A Vehicle
Dog IS-AN Animal
Developer IS-AN Employee


csharp

public class Vehicle
{
    public void Start()
    {
        Console.WriteLine("Vehicle started.");
    }
}

public class Car : Vehicle
{
}


19.2 Composition

Composition represents a HAS-A relationship.

Example:

text

Car HAS-A Engine
Computer HAS-A Processor
Order HAS-A PaymentDetails


csharp

public class Engine
{
    public void Start()
    {
        Console.WriteLine("Engine started.");
    }
}

public class Car
{
    private readonly Engine _engine;

    public Car()
    {
        _engine = new Engine();
    }

    public void StartCar()
    {
        _engine.Start();
    }
}


19.3 Why Prefer Composition Over Inheritance?

Inheritance can create strong dependencies between parent and child classes.

Composition allows behaviour to be delegated to separate objects.

Benefits:

- More flexibility.
- Easier replacement of behaviour.
- Better separation of concerns.
- Reduced inheritance complexity.
- Easier testing.

However, inheritance is still useful when there is a genuine IS-A relationship and the derived type can honour the base class contract.

The principle is:

Prefer composition over inheritance when it provides a more flexible and accurate design.

20. Relationship Between OOP and SOLID

OOP and SOLID are related, but they solve different problems.

OOP gives us the building blocks for designing software.

SOLID gives us guidelines for using those building blocks effectively.

OOP Concept | How SOLID Helps
Encapsulation | SRP helps organize encapsulated responsibilities
Abstraction | OCP and DIP use abstractions for extensibility and loose coupling
Inheritance | LSP ensures derived classes behave correctly
Polymorphism | OCP enables new implementations through polymorphism
Interfaces | ISP encourages smaller, focused interfaces
Classes and Objects | SRP encourages cohesive classes with clear responsibilities

Think of OOP as the foundation of object-oriented development and SOLID as a set of design guidelines that help us build better software on top of that foundation.

21. Common OOP and SOLID Design Mistakes

When developing real-world applications, developers commonly make the following mistakes.

21.1 Creating God Classes

A God Class performs too many responsibilities.

Example:

text

EmployeeManager
    - AddEmployee()
    - DeleteEmployee()
    - CalculateSalary()
    - SendEmail()
    - GenerateReport()
    - SaveToDatabase()
    - ValidateUser()


Problem:

The class becomes difficult to maintain and violates SRP.

Solution:

Separate responsibilities into focused services.

21.2 Excessive Inheritance

Creating deep inheritance hierarchies only to reuse code can make applications difficult to maintain.

Solution:

Consider composition and interfaces.

21.3 Using Concrete Dependencies Everywhere

Example:

csharp

private SqlOrderRepository _repository;


This creates a direct dependency on SQL Server implementation.

Solution:

Depend on an abstraction.

csharp

private IOrderRepository _repository;


21.4 Creating Large Interfaces

An interface with dozens of unrelated methods forces implementing classes to support unnecessary functionality.

Solution:

Split interfaces based on client requirements.

21.5 Using Interfaces Without a Purpose

Not every class needs an interface.

Creating an interface for every class without a design reason can introduce unnecessary complexity.

Use abstractions when they provide meaningful flexibility, substitution, isolation, or architectural boundaries.

21.6 Confusing Encapsulation with Abstraction

Encapsulation protects internal state and controls access.

Abstraction hides implementation details and exposes essential functionality.

They are related, but they are not the same.

21.7 Confusing DIP with DI

DIP is a design principle.

DI is a technique for supplying dependencies.

Dependency Injection can help implement Dependency Inversion, but they are not interchangeable terms.

22. Complete Real-World Example: E-Commerce Payment System

Now let's combine several OOP and SOLID concepts into one practical example.

Imagine we are building an e-commerce application.

The application must:

1. Create orders.
2. Process payments.
3. Save orders.
4. Send confirmation emails.

We want to support multiple payment providers without modifying the order-processing logic every time.

Step 1: Create the Order Model

csharp

public class Order
{
    public int Id { get; set; }

    public decimal Amount { get; set; }
}


Step 2: Create the Payment Abstraction

csharp

public interface IPayment
{
    void Pay(decimal amount);
}


Step 3: Create Payment Implementations

csharp

public class CreditCardPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine(
            $"Credit card payment: {amount}");
    }
}


csharp

public class UpiPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine(
            $"UPI payment: {amount}");
    }
}


Step 4: Create the Repository Abstraction

csharp

public interface IOrderRepository
{
    void Save(Order order);
}


Step 5: Implement the Repository

csharp

public class SqlOrderRepository : IOrderRepository
{
    public void Save(Order order)
    {
        Console.WriteLine(
            $"Order {order.Id} saved.");
    }
}


Step 6: Create Email Abstraction

csharp

public interface IEmailService
{
    void SendConfirmation(Order order);
}


Step 7: Implement Email Service

csharp

public class EmailService : IEmailService
{
    public void SendConfirmation(Order order)
    {
        Console.WriteLine(
            $"Confirmation email sent for order {order.Id}");
    }
}


Step 8: Create Order Service

csharp

public class OrderService
{
    private readonly IOrderRepository _repository;

    private readonly IEmailService _emailService;

    private readonly IPayment _payment;

    public OrderService(
        IOrderRepository repository,
        IEmailService emailService,
        IPayment payment)
    {
        _repository = repository;
        _emailService = emailService;
        _payment = payment;
    }

    public void PlaceOrder(Order order)
    {
        _payment.Pay(order.Amount);

        _repository.Save(order);

        _emailService.SendConfirmation(order);
    }
}


Step 9: Execute the Application

csharp

class Program
{
    static void Main()
    {
        IOrderRepository repository =
            new SqlOrderRepository();

        IEmailService emailService =
            new EmailService();

        IPayment payment =
            new UpiPayment();

        OrderService orderService =
            new OrderService(
                repository,
                emailService,
                payment);

        Order order = new Order
        {
            Id = 101,
            Amount = 5000
        };

        orderService.PlaceOrder(order);
    }
}


Output:

text

UPI payment: 5000
Order 101 saved.
Confirmation email sent for order 101


Step 10: Identify the SOLID Principles

SRP

Each component has a clear responsibility:

- Order represents order data.
- Payment classes handle payment operations.
- Repository classes handle persistence.
- EmailService handles email communication.
- OrderService coordinates the order workflow.

OCP

A new payment provider can be added by implementing IPayment.

OrderService does not need to know the payment implementation details.

LSP

Any valid IPayment implementation can be substituted as long as it honours the payment contract.

ISP

The interfaces are focused:

- IPayment handles payment.
- IOrderRepository handles persistence.
- IEmailService handles email.

DIP

OrderService depends on abstractions rather than concrete implementations.

Encapsulation

Each class controls its own implementation details.

Abstraction

The application uses interfaces instead of exposing implementation details.

Polymorphism

Different payment implementations can be used through the same IPayment reference.

Dependency Injection

Dependencies are provided to OrderService through its constructor.

This is the foundation of maintainable, extensible, object-oriented application design.

Note: This is an educational example. A production payment workflow would also need transaction handling, payment failure handling, idempotency, validation, and reliable order-state management.

23. Important C# Concepts Related to OOP

Let's quickly review some additional concepts that are frequently discussed in interviews and practical development.

23.1 Value Types vs Reference Types

C# has two broad categories of types.

Value Types

Examples:

- int
- double
- decimal
- bool
- char
- struct
- enum

Value-type variables contain their values directly.

csharp

int a = 10;
int b = a;

b = 20;

Console.WriteLine(a); // 10
Console.WriteLine(b); // 20


Changing b does not change a.

Reference Types

Examples:

- class
- string
- array
- interface
- delegate

Reference-type variables hold references to objects.

csharp

public class Student
{
    public string Name { get; set; }
}


csharp

Student s1 = new Student();

s1.Name = "Rahul";

Student s2 = s1;

s2.Name = "Amit";

Console.WriteLine(s1.Name);


Output:

text

Amit


Both variables refer to the same object.

Important: A reference type variable can also contain null.

23.2 Boxing and Unboxing

Boxing converts a value type into an object reference.

Unboxing extracts a value type from a boxed object.

csharp

int number = 10;

// Boxing
object obj = number;

// Unboxing
int result = (int)obj;


Boxing and unboxing can introduce runtime overhead and should be considered when writing performance-sensitive code.

23.3 The this Keyword

The this keyword refers to the current instance of a class.

csharp

public class Employee
{
    private int id;

    public Employee(int id)
    {
        this.id = id;
    }
}


It is commonly used to distinguish instance members from local variables or constructor parameters.

23.4 The base Keyword

The base keyword refers to the immediate base class.

csharp

public class Parent
{
    public virtual void Show()
    {
        Console.WriteLine("Parent");
    }
}

public class Child : Parent
{
    public override void Show()
    {
        base.Show();

        Console.WriteLine("Child");
    }
}


23.5 The is and as Operators

The is operator checks whether an object is compatible with a particular type.

csharp

if (obj is string)
{
    Console.WriteLine("Object is a string.");
}


The as operator attempts a reference or nullable conversion and returns null if the conversion fails.

csharp

object obj = "Hello";

string? value = obj as string;


For many modern C# scenarios, pattern matching with is is preferred.

csharp

if (obj is string text)
{
    Console.WriteLine(text);
}


24. Important Interview Questions and Answers

Q1. What are the four pillars of OOP?

The four pillars are:

1. Encapsulation
2. Abstraction
3. Inheritance
4. Polymorphism

They help us build reusable, secure, flexible, and maintainable applications.

Q2. What is the difference between abstraction and encapsulation?

Encapsulation focuses on protecting internal data and controlling access.

Abstraction focuses on hiding implementation complexity and exposing essential functionality.

Example:

- Encapsulation: Protecting a bank account balance.
- Abstraction: Using an ATM without understanding its internal processing.

Q3. Can we create an object of an abstract class?

No. We cannot directly instantiate an abstract class.

However, we can create a reference of an abstract class that points to an instance of a concrete derived class.

csharp

Animal animal = new Dog();


Q4. Can an interface contain method implementations?

Yes. Modern C# supports default interface implementations.

csharp

public interface ILogger
{
    void Log(string message)
    {
        Console.WriteLine(message);
    }
}


However, interfaces are still primarily used to define contracts.

Q5. Does C# support multiple inheritance?

C# does not support inheriting from multiple classes.

However, a class can implement multiple interfaces.

Q6. What is the difference between virtual and abstract methods?

A virtual method has an implementation in the base class and can be overridden.

An abstract method has no implementation in its declaration and must be implemented by a non-abstract derived class.

Q7. What is the difference between override and new?

Override provides a polymorphic replacement for an inherited virtual or abstract method.

New hides an inherited member.

Q8. Can we overload a method by changing only the return type?

No. The parameter list must differ in a way that creates a valid overload.

Q9. What is the difference between an abstract class and an interface?

An abstract class can provide shared implementation and instance state.

An interface primarily defines a contract and allows unrelated classes to implement common capabilities.

Q10. What is the Single Responsibility Principle?

A class should have one reason to change.

It should focus on one cohesive responsibility.

Q11. What is the Open/Closed Principle?

Software entities should be open for extension but closed for modification.

New functionality should ideally be introduced without changing stable existing code.

Q12. What is the Liskov Substitution Principle?

Derived classes should be usable wherever their base class is expected without breaking application correctness.

Q13. What is the Interface Segregation Principle?

Clients should not be forced to depend on methods they do not use.

Q14. What is the Dependency Inversion Principle?

High-level and low-level modules should depend on abstractions rather than depending directly on concrete implementations.

Q15. What is Dependency Injection?

Dependency Injection is a technique in which dependencies are supplied to a class from outside rather than created internally by that class.

Q16. Is Dependency Injection the same as Dependency Inversion?

No.

DIP is a design principle.

DI is a technique for supplying dependencies.

Q17. What are the three DI lifetimes in ASP.NET Core?

- Transient
- Scoped
- Singleton

Q18. What is composition?

Composition is a HAS-A relationship in which an object contains and manages other objects.

Q19. What is the difference between aggregation and composition?

Aggregation is a weaker ownership relationship where contained objects can exist independently.

Composition represents stronger ownership, where the component lifecycle is conceptually tied to the containing object.

Q20. Why should we prefer composition over inheritance?

Composition provides greater flexibility and reduces tight coupling caused by inheritance hierarchies.

However, inheritance remains appropriate for genuine IS-A relationships.

25. Final Revision: OOP and SOLID Cheat Sheet

OOP Principles

Concept | Meaning | Example
Class | Blueprint for creating objects | Employee
Object | Instance of a class | employee1
Encapsulation | Protecting internal data | Private bank balance
Abstraction | Hiding implementation details | ATM
Inheritance | Reusing and extending a base type | Car inherits Vehicle
Polymorphism | Same operation, different behaviour | Different payment methods

SOLID Principles

Principle | Meaning | Main Objective
SRP | Single Responsibility Principle | One reason to change
OCP | Open/Closed Principle | Extend without unnecessarily modifying existing code
LSP | Liskov Substitution Principle | Derived classes must honour base-class expectations
ISP | Interface Segregation Principle | Prefer focused interfaces
DIP | Dependency Inversion Principle | Depend on abstractions

Important C# Keywords

Keyword | Purpose
class | Declares a class
new | Creates an object
this | Refers to the current instance
base | Refers to the base class
abstract | Declares an abstract class or member
interface | Declares an interface
virtual | Allows overriding
override | Overrides an inherited virtual or abstract member
new | Hides an inherited member when used as a member modifier
sealed | Prevents inheritance or further overriding
static | Declares a type-level member
readonly | Restricts field assignment after initialization
const | Declares a compile-time constant
public | Accessible wherever the containing type permits
private | Accessible only within the containing type
protected | Accessible within the type and derived types

26. How to Think Like a Good OOP Developer

Understanding definitions is only the first step.

A good developer should be able to identify when and why to apply these principles.

Whenever you design a class, ask yourself the following questions:

Regarding SRP

- Does this class have multiple unrelated responsibilities?
- Would different kinds of changes require modifying this class?

Regarding OCP

- If I introduce a new implementation, will I need to modify stable existing business logic?
- Can I use an abstraction to support extensions?

Regarding LSP

- Can every derived class safely replace its base class?
- Does a derived class violate the expectations of its parent?

Regarding ISP

- Is my interface forcing classes to implement methods they do not need?
- Can I split unrelated responsibilities into smaller contracts?

Regarding DIP

- Is my business logic directly dependent on infrastructure implementations?
- Can I depend on an abstraction instead?

Regarding Encapsulation

- Is my object's internal state protected?
- Can invalid data enter the object?

Regarding Abstraction

- Am I exposing only the functionality consumers need?
- Are implementation details hidden behind a clear contract?

Regarding Inheritance

- Is this a genuine IS-A relationship?
- Would composition be a better design?

Regarding Polymorphism

- Can different implementations be used through the same abstraction?
- Can I add behaviour without introducing large conditional statements?

27. Recommended Learning Order

To develop a strong understanding of OOP and SOLID in C#, study these topics in the following order:

1. Classes and Objects
2. Fields, Properties, and Methods
3. Constructors
4. Access Modifiers
5. Encapsulation
6. Abstraction
7. Inheritance
8. Polymorphism
9. Abstract Classes and Interfaces
10. Method Overloading and Overriding
11. Association, Aggregation, and Composition
12. SRP
13. OCP
14. LSP
15. ISP
16. DIP
17. Dependency Injection
18. ASP.NET Core DI Container
19. Repository and Service Patterns
20. Real-world application design

Conclusion

Object-Oriented Programming provides the foundation for structuring software around classes and objects.

Its four pillars help us:

- Protect data through Encapsulation.
- Hide complexity through Abstraction.
- Reuse and extend behaviour through Inheritance.
- Support different implementations through Polymorphism.

SOLID principles take object-oriented design further by helping us organize responsibilities, manage dependencies, and build applications that can evolve without becoming difficult to maintain.

In modern C# development, particularly in ASP.NET Core applications, these concepts are fundamental to designing clean, maintainable, testable, and scalable software.

Remember:

Knowing OOP means understanding how to create classes and objects.

Knowing SOLID means understanding how to design those classes and objects properly.

Knowing how to apply both in real projects is what makes you a good software developer.

My recommendation for studying this material

Don't just memorize the five SOLID definitions. Practise identifying violations in code and refactoring them.

A particularly useful next step is to build a small C# Console-based E-commerce application implementing all four OOP pillars and all five SOLID principles, then gradually convert it into an ASP.NET Core Web API. This will help connect the theory with actual software development.