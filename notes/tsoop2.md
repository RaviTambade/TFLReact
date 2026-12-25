# **TAP Session: TypeScript – SOLID Design Principles**

**Theme:** From writing working code to designing maintainable software.

## **1. The story: Building a software engineering team**

Imagine Transflower is developing a **Student Management Portal**.

Initially, one developer writes everything inside one large class:

- Register students
- Validate student details
- Save student records
- Generate reports
- Send emails
- Manage attendance

The application works. But after a few months, a small change in attendance affects reporting, registration and email functionality.

What went wrong?

The problem is not necessarily the programming language. The problem is the **design of the software**.

Object-Oriented Programming gives us classes, objects, inheritance, interfaces and abstraction. But using OOP does not automatically guarantee good design.

This is where SOLID principles help.

## **2. What is SOLID?**

SOLID is a collection of five design principles that help us build software that is easier to maintain, extend, test and understand.

# **S**

**Single Responsibility Principle**

One class should have one primary responsibility.

# **O**

**Open/Closed Principle**

Extend behavior without repeatedly modifying stable code.

# **L**

**Liskov Substitution Principle**

A subtype should work wherever its base type is expected.

# **I**

**Interface Segregation Principle**

Prefer small, focused interfaces over large interfaces.

# **D**

**Dependency Inversion Principle**

High-level business logic should depend on abstractions, not concrete implementations.

Let's understand each principle using TypeScript and a practical application.

## **3. S – Single Responsibility Principle (SRP)**

**Definition:** A class should have one reason to change.

Think about a college:

- Admission department handles admissions.
- Examination department handles examinations.
- Accounts department handles fees.
- Placement department handles recruitment activities.

Why separate these responsibilities?

Because each department has a different reason to change.

### **Bad design – One class doing everything**

```typescript
class Student {
    constructor(
        public name: string,
        public email: string
    ) {}

    saveStudent() {
        console.log("Saving student to database");
    }

    generateReport() {
        console.log("Generating student report");
    }

    sendEmail() {
        console.log("Sending email");
    }
}
```

What happens if the email provider changes? We modify the Student class.

What happens if the report format changes? We modify the Student class again.

The Student class has too many responsibilities.

### **Better design – Separate responsibilities**

```typescript
class Student {
    constructor(public name: string,public email: string ) {}
}

class StudentRepository {
    save(student: Student) {
        console.log("Saving student:", student.name);
    }
}

class StudentReport {
    generate(student: Student) {
        console.log("Generating report:", student.name);
    }
}

class EmailService {
    send(student: Student) {
        console.log("Sending email to:", student.email);
    }
}
```

Now each class has a focused responsibility.

**Responsibility separation**

```plaintext
           Student
              |
     +--------+--------+
     |        |        |
     v        v        v
  Student  Student   Email
 Repository Report   Service
     |        |        |
     v        v        v
  Database   PDF     Email
```

**Mentor's observation:** A class is not better because it has more methods. A class is better when its responsibilities are clear.

## **4. O – Open/Closed Principle (OCP)**

**Definition:** Software entities should be open for extension but closed for modification.

Imagine our Transflower Retail Store supports three payment methods:

- Credit Card
- UPI
- Net Banking

### **Bad design – Repeatedly modifying existing code**

```typescript
class PaymentService {
    pay(type: string, amount: number) {
        if (type === "card") {
            console.log("Paying by card:", amount);
        }
        else if (type === "upi") {
            console.log("Paying by UPI:", amount);
        }
        else if (type === "netbanking") {
            console.log("Paying by Net Banking:", amount);
        }
    }
}
```

Suppose tomorrow we introduce Wallet Payment.

We need to modify the existing `PaymentService` class.

As the number of payment methods increases, the conditional logic grows.

### **Better design – Extend through an interface**

```typescript
interface IPayment {
    pay(amount: number): void;
}

class CardPayment implements IPayment {
    pay(amount: number): void {
        console.log("Card payment:", amount);
    }
}

class UpiPayment implements IPayment {
    pay(amount: number): void {
        console.log("UPI payment:", amount);
    }
}

class NetBankingPayment implements IPayment {
    pay(amount: number): void {
        console.log("Net Banking payment:", amount);
    }
}

class WalletPayment implements IPayment {
    pay(amount: number): void {
        console.log("Wallet payment:", amount);
    }
}

class CheckoutService {
    constructor(private payment: IPayment) {}

    checkout(amount: number) {
        this.payment.pay(amount);
    }
}
```

Usage:

```typescript
const payment = new UpiPayment();

const checkout = new CheckoutService(payment);

checkout.checkout(2500);
```

To add Wallet Payment, we create another implementation. The checkout logic remains unchanged.

**Important:** OCP does not mean never modifying existing code. It means designing stable areas so that common extensions do not require risky modifications to their core logic.

## **5. L – Liskov Substitution Principle (LSP)**

**Definition:** Objects of a derived class should be usable wherever objects of the base class are expected, without breaking expected behavior.

Let's understand this with a payment example.

Suppose every payment method implements this contract:

```typescript
interface IPayment {
    pay(amount: number): void;
}
```

A checkout service expects every implementation to successfully process a valid payment amount according to the contract.

```typescript
class CardPayment implements IPayment {
    pay(amount: number): void {
        if (amount <= 0) {
            throw new Error("Amount must be positive");
        }

        console.log("Card payment processed:", amount);
    }
}

class UpiPayment implements IPayment {
    pay(amount: number): void {
        if (amount <= 0) {
            throw new Error("Amount must be positive");
        }

        console.log("UPI payment processed:", amount);
    }
}
```

Both implementations respect the same basic expectations.

### **A substitution problem**

Consider a class that claims to implement the same contract but cannot handle ordinary valid payments:

```typescript
class BrokenPayment implements IPayment {
    pay(amount: number): void {
        throw new Error("Payment is not supported");
    }
}
```

It satisfies the TypeScript interface syntactically, but it violates the behavioral expectation of the payment contract.

### **Visualize the principle**

```plaintext
          CheckoutService
                 |
                 v
              IPayment
                 |
          +------+------+
          |             |
          v             v
      CardPayment    UpiPayment
          |             |
          +------+------+
                 |
          Same expected
          payment behavior
```

**Remember:** Inheritance or interface implementation is not enough. The derived implementation must preserve the behavior expected by its callers.

A famous teaching example is the Rectangle–Square problem: making Square inherit from Rectangle can violate assumptions about independently changing width and height. The deeper lesson is that inheritance should represent genuine behavioral substitutability, not merely a relationship between names.

## **6. I – Interface Segregation Principle (ISP)**

**Definition:** Clients should not be forced to depend on methods they do not use.

Imagine a college software system with one large interface:

```typescript
interface IUserOperations {
    login(): void;
    teach(): void;
    submitAssignment(): void;
    evaluateAssignment(): void;
    manageFees(): void;
}
```

A Student does not need to teach or evaluate assignments.

A Mentor does not necessarily need to manage fees.

Why force every class to implement irrelevant methods?

### **Better design – Small, focused interfaces**

```typescript
interface ICanLogin {
    login(): void;
}

interface ICanTeach {
    teach(): void;
}

interface ICanSubmitAssignment {
    submitAssignment(): void;
}

interface ICanEvaluateAssignment {
    evaluateAssignment(): void;
}
```

Now implement only the capabilities required.

```typescript
class Student implements
    ICanLogin,
    ICanSubmitAssignment {

    login() {
        console.log("Student logged in");
    }

    submitAssignment() {
        console.log("Assignment submitted");
    }
}

class Mentor implements
    ICanLogin,
    ICanTeach,
    ICanEvaluateAssignment {

    login() {
        console.log("Mentor logged in");
    }

    teach() {
        console.log("Mentor teaching");
    }

    evaluateAssignment() {
        console.log("Evaluating assignment");
    }
}
```

**Focused capability model**

```plaintext
          User Capabilities
                 |
        +--------+--------+
        |                 |
        v                 v
      Student           Mentor
        |                 |
     +--+--+          +---+---+
     |     |          |   |   |
    Login Submit     Login Teach Evaluate
```

**Mentor's observation:** An interface is a contract. Keep the contract small enough that implementing it makes sense.

## **7. D – Dependency Inversion Principle (DIP)**

**Definition:** High-level modules should not depend directly on low-level modules. Both should depend on abstractions.

This is one of the most important principles for enterprise application architecture.

Imagine our Retail Store checkout process.

The business requirement is:

> Process an order and collect payment.

Should the checkout business logic know whether payment happens through UPI, a bank, a card provider or a mock payment service?

No. It should depend on a payment contract.

### **Bad design – Tight coupling**

```typescript
class UpiPaymentGateway {
    pay(amount: number) {
        console.log("UPI payment:", amount);
    }
}

class OrderService {
    private gateway = new UpiPaymentGateway();

    placeOrder(amount: number) {
        this.gateway.pay(amount);
        console.log("Order placed");
    }
}
```

The OrderService directly creates a UpiPaymentGateway.

If we want to use a card gateway, we must modify OrderService.

### **Better design – Depend on abstraction**

```typescript
interface IPaymentGateway {
    processPayment(amount: number): void;
}

class UpiPaymentGateway implements IPaymentGateway {
    processPayment(amount: number) {
        console.log("UPI payment:", amount);
    }
}

class CardPaymentGateway implements IPaymentGateway {
    processPayment(amount: number) {
        console.log("Card payment:", amount);
    }
}

class OrderService {
    constructor(
        private gateway: IPaymentGateway
    ) {}

    placeOrder(amount: number) {
        this.gateway.processPayment(amount);

        console.log("Order placed successfully");
    }
}
```

Usage:

```typescript
const gateway = new UpiPaymentGateway();

const orderService = new OrderService(gateway);

orderService.placeOrder(5000);
```

We can replace the implementation without changing OrderService.

### **Architecture diagram**

```plaintext
     High-level business logic
         OrderService
               |
               v
        IPaymentGateway
          (abstraction)
               ^
        +------+------+
        |             |
        v             v
    UpiGateway    CardGateway
    (low-level)   (low-level)
```

The business logic depends on the contract, not on a particular payment provider.

This technique is commonly called **Dependency Injection** when the dependency is supplied from outside.

In TypeScript, interfaces are compile-time contracts. At runtime, we pass actual objects such as `UpiPaymentGateway` or `CardPaymentGateway`.

## **8. SOLID principles – One integrated view**

| Principle | Main question                                      | Design improvement            |
| --------- | -------------------------------------------------- | ----------------------------- |
| SRP       | Does this class have too many responsibilities?    | Separate responsibilities     |
| OCP       | Can we add behavior without changing stable logic? | Extend through abstractions   |
| LSP       | Can this implementation safely replace another?    | Preserve behavioral contracts |
| ISP       | Does this class need every interface method?       | Split large interfaces        |
| DIP       | Does business logic depend on concrete classes?    | Depend on abstractions        |

## **9. SOLID and real-world application architecture**

Let's connect these principles to the technologies used in TAP.

**Transflower full-stack architecture**

```plaintext
     React Components
            |
            v
     React Services
            |
        HTTP / JSON
            |
            v
     ASP.NET Core API
            |
     +------+------+
     |             |
     v             v
 Business       Repository
  Services       Interface
     |             ^
     |             |
     +-------> Database Adapter
```

- **SRP:** Components, services and repositories have distinct responsibilities.
- **OCP:** New payment or notification implementations can be introduced through contracts.
- **LSP:** Implementations must preserve the expected behavior of their contracts.
- **ISP:** Use focused service interfaces rather than oversized contracts.
- **DIP:** Business services depend on repository and gateway abstractions.

In ASP.NET Core, dependency injection is built into the framework. A conceptual registration looks like this:

```csharp
builder.Services.AddScoped<
    IPaymentGateway,
    UpiPaymentGateway>();
```

The same design idea applies in TypeScript, React service layers and backend services.

## **10. TAP Hands-on Lab – Refactor the Student Management System**



Practical assignment

Intermediate



**Problem statement**

Your team has developed a Student Management Portal. The existing implementation contains registration, attendance, report generation, email notifications and database operations inside one large class.

Your responsibility is to refactor the application using all five SOLID principles.

### **Suggested project structure**

```plaintext
StudentManagement/
│
├── models/
│   └── Student.ts
│
├── interfaces/
│   ├── IStudentRepository.ts
│   ├── INotificationService.ts
│   └── IReportGenerator.ts
│
├── repositories/
│   └── StudentRepository.ts
│
├── services/
│   ├── StudentService.ts
│   ├── EmailNotification.ts
│   └── SmsNotification.ts
│
├── reports/
│   ├── PdfReport.ts
│   └── ExcelReport.ts
│
└── main.ts
```

### **Implementation requirements**

1. Create a `Student` model with ID, name and email.
2. Create a repository abstraction for saving and retrieving students.
3. Implement an in-memory student repository.
4. Create separate notification implementations for Email and SMS.
5. Create separate PDF and Excel report generators.
6. Make `StudentService` depend on abstractions through constructor injection.
7. Add a new notification implementation without modifying the existing student business logic.

### **Acceptance criteria**

- StudentService does not directly create repository objects.
- Student registration and report generation are separate responsibilities.
- New notification types can be added through an abstraction.
- Every implementation respects its interface's behavioral contract.
- Classes implement only the capabilities they need.
- The application can use a mock repository for testing.

### **Suggested evaluation rubric**

| Evaluation area                   | Marks   |
| --------------------------------- | ------- |
| SRP – Responsibility separation   | 20      |
| OCP – Extensibility               | 20      |
| LSP – Behavioral substitutability | 20      |
| ISP – Focused interfaces          | 20      |
| DIP – Dependency injection        | 20      |
| **Total**                         | **100** |

## **11. Important distinctions to remember**

Two concepts often confuse beginners:

**Dependency Inversion vs Dependency Injection**

- Dependency Inversion is a design principle.
- Dependency Injection is a technique used to provide dependencies from outside a class.

**OOP vs SOLID**

- OOP gives us building blocks such as classes, inheritance and interfaces.
- SOLID guides us in organizing those building blocks into maintainable designs.

And one important warning: SOLID is not a rule to create an interface for every class. Apply it where it reduces coupling, improves clarity or makes future changes safer. Overengineering is also poor design.

## **12. Mentor's closing message**

Students,

When you learn a programming language, you learn how to write instructions.

When you learn OOP, you learn how to organize those instructions into objects.

When you learn SOLID, you learn how to organize objects into a maintainable software system.

A good developer asks:

\- Does this code work?

A good software engineer additionally asks:

- Can another developer understand it?
- Can we test it independently?
- Can we extend it without breaking existing functionality?
- Can we replace one implementation without disturbing the business logic?

Remember:

> **Coding is about making software work. Software engineering is about making software continue to work as requirements change.**

AI coding assistants can generate classes and interfaces quickly. But understanding SOLID helps you decide whether the generated architecture is actually good.

 