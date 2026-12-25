# **TAP Session: TypeScript – Object-Oriented Programming (OOP)**

**Topic:** Classes, Objects, Constructors, Interfaces, Inheritance, Encapsulation and Polymorphism

**By Ravi Tambade – Chief Mentor, Transflower Learning**

## **1. Introduction: Why do we need Object-Oriented Programming?**

Imagine we are developing a Student Management System.

Our application needs to manage hundreds of students.

Every student has certain characteristics:

- Student ID
- Name
- Email
- Course

Every student can perform certain activities:

- Register
- Attend a session
- Submit an assignment
- View results

How do we represent these real-world entities in software?

We use **Object-Oriented Programming (OOP)**.

OOP is a programming approach that organizes software around objects containing data and behavior.

Think of a student as an object.

```plaintext
          STUDENT
             |
      +------+------+
      |             |
      v             v
    DATA         BEHAVIOR
      |             |
      v             v
   StudentId      Register()
   Name           Attend()
   Email          SubmitAssignment()
   Course         ViewResults()
```

This approach helps us model real-world business entities in software.

## **2. Understanding Class and Object**

A class is a blueprint or template used to create objects.

An object is an instance of a class.

Think about a building.

- Building plan = Class
- Actual constructed building = Object

One building plan can produce many buildings.

Similarly, one class can create many objects.

[Part 1:Building Software Like You Build a House: Python OOP Explained | by Laya Myadam | Medium](https://images.openai.com/static-rsc-4/GVXEiRaJTwgVyqjqMKfAc9Ya996tZ7Fys4A9sAO_UHher_oqq_o0sC6VvZm-0cHlnaFouNAb9NiijnjcSv4ax0uodpI65mxD_ADv-yFa9pNTNeJbBb5iS1bt1I8kQ242_hSU6hVR4YhriEjMEzL6YkHda08B9gX9l_ooWKZVDvc?purpose=inline)

[medium.com](https://medium.com/%40layamyadam8/building-software-like-you-build-a-house-python-oop-explained-6829aea18599?utm_source=chatgpt.com)

### **TypeScript example**

```typescript
class Student {

    id: number;
    name: string;
    course: string;

    display(): void {
        console.log(this.id, this.name, this.course);
    }
}
```

Creating objects:

```typescript
const student1 = new Student();

student1.id = 101;
student1.name = "Rahul";
student1.course = "React";

const student2 = new Student();

student2.id = 102;
student2.name = "Priya";
student2.course = "TypeScript";

student1.display();
student2.display();
```

**Output:**

```plaintext
101 Rahul React
102 Priya TypeScript
```

### **What is&#x20;**`this`**?**

The `this` keyword refers to the current object instance.

For example:

```typescript
this.name = "Rahul";
```

It means assigning a value to the `name` property of the current object.

## **3. Constructors – Initializing objects**

Consider creating a student object.

We need to assign its ID, name and course.

Instead of assigning each property separately, we can initialize the object through a constructor.

A constructor is a special method executed when an object is created using `new`.

```typescript
class Student {

    id: number;
    name: string;
    course: string;

    constructor(id: number, name: string, course: string) {

        this.id = id;
        this.name = name;
        this.course = course;

    }

    display(): void {

        console.log(
            `ID: ${this.id}, Name: ${this.name}, Course: ${this.course}`
        );

    }
}

const student = new Student(101, "Rahul", "React");

student.display();
```

### **Simplified TypeScript syntax: Parameter properties**

TypeScript provides a convenient syntax for declaring and initializing class properties.

```typescript
class Student {

    constructor(
        public id: number,
        public name: string,
        public course: string
    ) {}

    display(): void {
        console.log(this.name, this.course);
    }
}

const student = new Student(101, "Rahul", "React");

student.display();
```

Here, `public` automatically declares and initializes the properties.

## **4. Encapsulation – Protecting object data**

Imagine a bank account.

Should anyone be allowed to directly modify its balance?

For example:

```typescript
account.balance = -50000;
```

That would be dangerous.

We need to control how data is accessed and modified.

This concept is called **Encapsulation**.

Encapsulation combines data and behavior while controlling access to internal state.

### **TypeScript example**

```typescript
class BankAccount {

    private balance: number = 0;

    deposit(amount: number): void {

        if (amount <= 0) {
            throw new Error("Invalid deposit amount");
        }

        this.balance += amount;

    }

    getBalance(): number {
        return this.balance;
    }
}

const account = new BankAccount();

account.deposit(5000);

console.log(account.getBalance());
```

The following operation is not allowed:

```typescript
// Compile-time error:
// account.balance = 100000;
```

Why?

Because `balance` is declared as `private`.

### **Access modifiers**

| Modifier    | Accessibility                                  |
| ----------- | ---------------------------------------------- |
| `public`    | Accessible from anywhere                       |
| `private`   | Accessible only inside the declaring class     |
| `protected` | Accessible inside the class and its subclasses |

**Mentor's observation:** Encapsulation is not just hiding variables. It is about protecting business rules.

For example, an account should not allow an invalid withdrawal.

## **5. Inheritance – Reusing existing functionality**

Imagine our education application has different types of users:

- Student
- Mentor
- Administrator

All users have common properties:

- ID
- Name
- Email

However, each user has different responsibilities.

Instead of writing the same properties repeatedly, we can create a common base class.

This is called **Inheritance**.

[Inheritance and STL](https://images.openai.com/static-rsc-4/SFk2-P7JwnxGYVaKO80xMXsMgUrEieU6mctTBU-dTMaSyWi0717WskVdUrlSWIQRWuhfp1Hp8WkaGdy_nRGFHP-dzwVkSqsl0mrjRUrJRIiT3EICYTkZIWKxsuECzhrLGKtlZuUZmWQVk04SG_m8XjSbLMKme0Gz319G-2CP5DY?purpose=inline)

[bytes.usc.edu](https://bytes.usc.edu/cs104/labs/lab4/?utm_source=chatgpt.com)

### **TypeScript example**

```typescript
class User {

    constructor(
        public id: number,
        public name: string,
        public email: string
    ) {}

    login(): void {
        console.log(`${this.name} logged in`);
    }
}

class Student extends User {

    constructor(
        id: number,
        name: string,
        email: string,
        public course: string
    ) {
        super(id, name, email);
    }

    attendClass(): void {
        console.log(`${this.name} is attending ${this.course}`);
    }
}

class Mentor extends User {

    constructor(
        id: number,
        name: string,
        email: string,
        public expertise: string
    ) {
        super(id, name, email);
    }

    guideStudents(): void {
        console.log(`${this.name} is mentoring students`);
    }
}
```

Creating objects:

```typescript
const student = new Student(
    101,
    "Rahul",
    "rahul@example.com",
    "React"
);

const mentor = new Mentor(
    201,
    "Ravi",
    "ravi@example.com",
    "Full Stack Development"
);

student.login();
student.attendClass();

mentor.login();
mentor.guideStudents();
```

### **Understanding&#x20;**`extends`**&#x20;and&#x20;**`super`

- `extends` establishes an inheritance relationship.
- `super()` invokes the parent class constructor.
- A derived class can reuse accessible parent properties and methods.

```plaintext
              User
               |
        +------+------+
        |             |
        v             v
     Student        Mentor
        |             |
     attendClass   guideStudents
```

## **6. Polymorphism – One interface, multiple behaviors**

The word polymorphism means many forms.

Consider a common method called `work()`.

- Student performs assignments.
- Mentor guides students.
- Administrator manages the portal.

The same method name can have different implementations.

### **TypeScript example**

```typescript
class User {

    work(): void {
        console.log("User is performing work");
    }
}

class Student extends User {

    override work(): void {
        console.log("Student is completing assignments");
    }
}

class Mentor extends User {

    override work(): void {
        console.log("Mentor is guiding students");
    }
}
```

Now:

```typescript
const users: User[] = [
    new Student(),
    new Mentor()
];

users.forEach(user => {
    user.work();
});
```

Output:

```plaintext
Student is completing assignments
Mentor is guiding students
```

Notice something interesting.

The collection is declared as `User[]`, but each object executes its own implementation of `work()`.

This is runtime polymorphism through method overriding.

### **Important distinction**

| Concept            | Meaning                                                                  |
| ------------------ | ------------------------------------------------------------------------ |
| Method overriding  | Derived class provides its own implementation of an inherited method     |
| Method overloading | Multiple method signatures represent different ways to call an operation |

TypeScript supports method overload signatures, but unlike languages such as C#, it does not support multiple runtime method implementations with the same name. A single implementation handles the overloads.

## **7. Abstraction – Hiding implementation details**

Consider a vehicle.

Every vehicle should start, but different vehicles have different starting mechanisms.

- Car starts using an engine.
- Electric vehicle starts using an electric drive system.
- Motorcycle starts using its engine.

A user only needs to know that a vehicle can start.

The internal implementation can vary.

This is called **Abstraction**.

### **Abstract class example**

```typescript
abstract class Vehicle {

    constructor(public brand: string) {}

    abstract start(): void;

    stop(): void {
        console.log(`${this.brand} stopped`);
    }
}

class Car extends Vehicle {

    override start(): void {
        console.log(`${this.brand} car engine started`);
    }
}

class ElectricCar extends Vehicle {

    override start(): void {
        console.log(`${this.brand} electric drive started`);
    }
}
```

Usage:

```typescript
const car = new Car("Toyota");
const electricCar = new ElectricCar("Tesla");

car.start();
electricCar.start();
```

An abstract class cannot be instantiated directly.

```typescript
// Not allowed:
// const vehicle = new Vehicle("Generic");
```

### **Abstract class vs concrete class**

- Abstract class provides a common blueprint.
- Concrete class provides the required implementation.
- Abstract methods must be implemented by concrete subclasses.

## **8. Interfaces – Defining contracts**

An interface defines the structure that an object or class must follow.

Think of an interface as an agreement.

If a class implements an interface, it must provide the required members.

### **TypeScript example**

```typescript
interface IPayment {

    pay(amount: number): void;

    refund(amount: number): void;
}
```

Different payment methods can implement this contract.

```typescript
class CreditCardPayment implements IPayment {

    pay(amount: number): void {
        console.log(`Paid ₹${amount} using Credit Card`);
    }

    refund(amount: number): void {
        console.log(`Refunded ₹${amount} to Credit Card`);
    }
}

class UpiPayment implements IPayment {

    pay(amount: number): void {
        console.log(`Paid ₹${amount} using UPI`);
    }

    refund(amount: number): void {
        console.log(`Refunded ₹${amount} using UPI`);
    }
}
```

Usage:

```typescript
const payment: IPayment = new UpiPayment();

payment.pay(2500);
payment.refund(500);
```

### **Interface vs Abstract Class**

| Interface                                                        | Abstract Class                             |
| ---------------------------------------------------------------- | ------------------------------------------ |
| Defines a contract                                               | Defines a common base                      |
| Can be implemented by multiple classes                           | A class can extend only one class          |
| Cannot contain instance state or concrete method implementations | Can contain fields and implemented methods |
| Useful for capability contracts                                  | Useful for shared implementation           |

TypeScript also allows interfaces to describe object shapes without requiring classes.

```typescript
interface Product {
    id: number;
    name: string;
    price: number;
}

const product: Product = {
    id: 1,
    name: "Laptop",
    price: 55000
};
```

This is particularly useful in React applications.

## **9. Composition – Building objects using other objects**

Inheritance is not always the best way to reuse functionality.

Consider an e-commerce application.

An Order contains:

- Customer
- Products
- Payment
- Shipment

An Order is not a type of Customer or Payment.

Instead, it has relationships with these objects.

This is called **Composition**.

```typescript
class Customer {

    constructor(public name: string) {}

}

class Payment {

    pay(amount: number): void {
        console.log(`Payment completed: ₹${amount}`);
    }

}

class Order {

    constructor(
        public customer: Customer,
        public payment: Payment
    ) {}

    checkout(amount: number): void {

        console.log(`Order placed by ${this.customer.name}`);

        this.payment.pay(amount);

    }
}
```

Usage:

```typescript
const customer = new Customer("Rahul");
const payment = new Payment();

const order = new Order(customer, payment);

order.checkout(5000);
```

**Architecture:**

```plaintext
              Order
                |
         +------+------+
         |             |
         v             v
      Customer       Payment
```

Composition means building complex objects by combining smaller objects.

> Prefer composition when an object needs another object's functionality without being a specialized type of that object.

## **10. The four pillars of OOP**

## **Four pillars of Object-Oriented Programming**

**Encapsulation**

Protect data and control access.

**Inheritance**

Reuse and extend behavior.

**Polymorphism**

One contract, multiple behaviors.

**Abstraction**

Expose essential behavior, hide implementation details.

## **11. Applying OOP to a real-world application**

Let's consider the Transflower Retail Store.

The application has several business entities.

```plaintext
             Retail Store
                  |
       +----------+----------+
       |          |          |
       v          v          v
    Customer    Product     Order
                              |
                     +--------+--------+
                     |                 |
                     v                 v
                  Payment           Shipment
```

Possible design responsibilities:

| Class     | Responsibility                |
| --------- | ----------------------------- |
| Customer  | Customer information          |
| Product   | Product details and price     |
| Order     | Order creation and management |
| Payment   | Payment processing            |
| Shipment  | Delivery management           |
| Inventory | Stock management              |

The purpose of OOP is not to create as many classes as possible.

The purpose is to model business responsibilities and relationships clearly.

## **12. Practical TAP Lab – Design a Student Management System**

Hands-on assignment

Build a TypeScript-based Student Management System.

### **Requirements**

1. Create a base `User` class.
2. Create `Student`, `Mentor` and `Admin` classes.
3. Add common properties to `User`.
4. Add role-specific methods to each derived class.
5. Implement polymorphism using a common `work()` method.
6. Create an `IAssessment` interface.
7. Create a `BankAccount` class to demonstrate encapsulation.
8. Use composition to connect Student with Course.

### **Suggested architecture**

```plaintext
               User
                |
       +--------+--------+
       |        |        |
       v        v        v
    Student  Mentor    Admin
       |
       v
     Course

   IAssessment
       |
       v
   StudentAssessment
```

### **Student coding challenge**

Implement this class:

```typescript
class Student {

    // Add private fields

    // Add constructor

    // Add getter methods

    // Add registerCourse()

    // Add submitAssignment()

    // Add displayProfile()

}
```

Then create three student objects and demonstrate their behavior.

## **13. Knowledge Check**

**OOP Assessment**

0/5 answered

**1. What is a class?**

An instance of an object

A blueprint for creating objects

A database table



**2. What does private provide?**

Access from everywhere

Access only within the declaring class

Access from subclasses only



**3. Which keyword establishes class inheritance?**

implements

extends

interface



**4. What is polymorphism?**

One behavior in all classes

Same contract or method with different implementations

Hiding all fields



**5. What does an interface primarily define?**

A contract or shape

An object instance

A constructor implementation



Submit answers

## **14. Mentor's closing message**

Students, frameworks come and go.

Today we use React, TypeScript and ASP.NET Core. Tomorrow, the technology stack may change.

But the fundamental principles of software engineering remain relevant.

When you understand classes, objects, interfaces, inheritance, abstraction and polymorphism, you can understand the architecture of many software systems.

Remember:

- Classes help us model.
- Objects help us represent.
- Encapsulation protects.
- Inheritance reuses.
- Polymorphism provides flexibility.
- Abstraction simplifies.
- Composition connects responsibilities.

> **Do not become a programmer who only writes classes. Become an engineer who understands how objects collaborate to solve business problems.**

