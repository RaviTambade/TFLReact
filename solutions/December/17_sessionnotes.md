# **TAP Session Notes – December 24, 2026**

## **Foundational Knowledge and Comprehensive Software Development Skills**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project Context:** React + TypeScript + ASP.NET Core Web API – Online Shopping Application

## **1. The Importance of Strong Foundations**

During the session, the mentor emphasized one important principle:

> A software developer should not become a person who simply writes code. A developer must understand the engineering principles behind the code.

Software development is not about memorizing syntax or blindly following instructions from coding tools. It is about understanding how different components work together to build a reliable application.

### **The house construction analogy**

Imagine constructing a house.

[Judul Default Website](https://images.openai.com/static-rsc-4/D7LtVYSC7n8hT9rXZTLw9RrsXYfUyZYCVLr_DYV8TYBCPjN7VBR1ES_o5SZtTVzMnTMwrAdxWBUcbsKRdtb1CTQI1dPVhajCpTs_DGbfXrNtpRqt8hQwZ9KxekXKbW-BKosQrBCxLGrtn6JtDGxXhykkd8mIS5cNSbEQfPXb2zA?purpose=inline)

[depossbangunan.com](https://depossbangunan.com/blog/mengenal-sloof-kolom-dan-ring-balok-tiga-struktur-penting-yang-menentukan-kekuatan-rumah?utm_source=chatgpt.com)

A house requires several interconnected activities:

1. **Foundation:** Provides stability to the structure.
2. **Columns:** Carry structural loads.
3. **Beams:** Transfer loads between columns.
4. **Walls:** Divide and enclose spaces.
5. **Plaster and paint:** Provide finishing and protection.
6. **Electrification:** Provides power and connectivity.
7. **Plumbing:** Provides water supply and drainage.

Can a construction worker build a reliable house without understanding these activities?

Similarly, can a software developer build a reliable application without understanding its foundations?

A developer should understand not only how to write a component but also how the component communicates with services, APIs, databases, and other system components.

**The lesson:** Do not become a code operator. Become a software engineer.

## **2. Software Development Is an Engineering Discipline**

Consider our Online Shopping application.

**Online Shopping Application – Engineering Layers**

**Presentation Layer**

React Components, TypeScript, Routing

**Application / Service Layer**

ProductService, AuthService, Business Logic

**Backend Layer**

ASP.NET Core Web API, C#, OOP, Dependency Injection

**Data Layer**

SQL, Tables, Relationships, Stored Procedures

Every layer has a responsibility.

A developer must understand how information travels through these layers.

For example, when a customer clicks the **Add Product** button:

1. React captures the user action.
2. A component invokes ProductService.
3. ProductService sends an HTTP request.
4. ASP.NET Core receives the request.
5. C# business logic processes it.
6. The database stores the information.
7. The API returns a response.
8. React updates the user interface.

Understanding this complete journey is more important than memorizing individual code snippets.

## **3. Core Knowledge Every Software Developer Should Master**

Ravi Sir highlighted several foundational areas that students should strengthen.

| Foundation                   | What should you understand?                                             |
| ---------------------------- | ----------------------------------------------------------------------- |
| Programming Fundamentals     | Variables, data types, conditions, loops, functions, arrays             |
| Object-Oriented Programming  | Classes, objects, inheritance, polymorphism, abstraction, encapsulation |
| Web Application Architecture | Client-server model, HTTP, REST APIs, routing                           |
| Design Principles            | SOLID, separation of concerns, modularity, reusability                  |
| Database Concepts            | Tables, keys, relationships, normalization, transactions                |
| Stored Procedures            | SQL procedures, parameters, input/output, execution                     |
| Synchronous Programming      | Sequential execution, method calls, return values                       |
| Asynchronous Programming     | Promises, callbacks, async/await, non-blocking operations               |

These concepts are not isolated academic topics. They are tools that help developers solve practical engineering problems.

## **4. Programming Fundamentals: Learn to Think**

Before learning React, C#, or ASP.NET Core, understand the basic building blocks of programming.

Consider this simple problem:

**Problem:** Calculate the total price of products in a shopping cart.

```javascript
const prices = [100, 200, 300];

let total = 0;

for (let i = 0; i < prices.length; i++) {
    total = total + prices[i];
}

console.log(total);
```

Output:

```plaintext
600
```

The important concepts are:

- Variables store values.
- Arrays store collections.
- Loops process collections.
- Conditions help make decisions.
- Functions encapsulate reusable logic.

Now consider the same problem using the array `reduce()` method:

```javascript
const total = prices.reduce(
    (sum, price) => sum + price,
    0
);

console.log(total);
```

A developer should understand both approaches.

Why?

Because frameworks and libraries may change, but the underlying programming concepts remain useful.

## **5. Object-Oriented Programming: Model the Real World**

An online shopping application contains real-world entities:

- Customer
- Product
- Shopping Cart
- Order
- Payment
- Shipment

We can represent these entities using classes.

```csharp
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public decimal CalculateTotal()
    {
        return Price * Quantity;
    }
}
```

Usage:

```csharp
Product product = new Product();

product.Id = 101;
product.Name = "Keyboard";
product.Price = 1500;
product.Quantity = 2;

decimal total = product.CalculateTotal();

Console.WriteLine(total);
```

Output:

```plaintext
3000
```

The important learning is that a class represents a concept, an object represents an instance, and methods represent behavior.

OOP helps us organize business logic into understandable and reusable units.

## **6. Design Principles: Think Before Coding**

Suppose we are developing a shopping application.

Should login logic, product management, cart management, and order processing all be written inside one React component?

Certainly not.

We should separate responsibilities.

```plaintext
OnlineShopping/
│
├── components/
│   ├── Login.tsx
│   ├── ProductList.tsx
│   ├── Cart.tsx
│   └── OrderList.tsx
│
├── services/
│   ├── AuthService.ts
│   ├── ProductService.ts
│   ├── CartService.ts
│   └── OrderService.ts
│
├── models/
│   ├── Product.ts
│   ├── Customer.ts
│   └── Order.ts
│
└── App.tsx
```

This demonstrates **Separation of Concerns**.

Each module has a specific responsibility.

For example:

- `Login.tsx` manages login interaction.
- `AuthService.ts` communicates with authentication APIs.
- `ProductList.tsx` displays products.
- `ProductService.ts` communicates with product APIs.

This makes the application easier to test, maintain, extend, and understand.

## **7. Database Concepts: Understand Where Data Lives**

A software application needs persistent storage.

Consider a simple Product table.

| Id  | Name     | Price | Quantity |
| --- | -------- | ----- | -------- |
| 101 | Keyboard | 1500  | 10       |
| 102 | Mouse    | 800   | 20       |
| 103 | Monitor  | 12000 | 5        |

SQL can retrieve product information:

```sql
SELECT *
FROM Products;
```

We can also encapsulate database operations using stored procedures.

```sql
CREATE PROCEDURE GetAllProducts
AS
BEGIN
    SELECT Id, Name, Price, Quantity
    FROM Products;
END;
```

Execute it:

```sql
EXEC GetAllProducts;
```

Students should understand:

- Tables and records
- Primary and foreign keys
- One-to-one, one-to-many, and many-to-many relationships
- Joins
- Constraints
- Transactions
- Stored procedures
- CRUD operations

A developer should know how data is stored, retrieved, modified, and protected.

## **8. Synchronous and Asynchronous Programming**

Another important foundation is understanding program execution.

### **Synchronous execution**

In synchronous programming, statements execute sequentially.

```javascript
console.log("Start");

function calculate() {
    console.log("Calculating...");
}

calculate();

console.log("End");
```

Output:

```plaintext
Start
Calculating...
End
```

Each operation completes before the next statement proceeds.

### **Asynchronous execution**

In web applications, API calls may take time.

We should not block the user interface while waiting for the server.

```javascript
console.log("Start");

fetch("http://localhost:5124/products")
    .then(response => response.json())
    .then(products => {
        console.log(products);
    });

console.log("End");
```

The browser can continue executing other JavaScript while the network request is pending.

The conceptual flow:

```plaintext
React Component
      |
      | fetch()
      v
Product API
      |
      | Database Query
      v
Database
      |
      | JSON Response
      v
Promise Fulfilled
      |
      v
Update React State
      |
      v
Render Product List
```

Students should understand both synchronous and asynchronous programming because both are essential to application development.

## **9. The Role of AI Coding Agents**

AI coding agents can generate code, suggest solutions, create components, and help debug errors.

But there is an important risk.

Imagine a student asking an AI agent:

"Create a complete shopping application using React and ASP.NET Core."

The agent may generate hundreds of lines of code.

But can the student explain:

- Why is `useEffect()` required?
- Why does `fetch()` return a Promise?
- Why do we need a ProductService?
- Why is dependency injection used?
- Why do we separate controllers and services?
- Why do we need database relationships?
- How does authentication work?

If the student cannot answer these questions, the generated code has not necessarily created engineering capability.

**The right relationship with AI**

**AI Coding Agent**

Suggests

**Software Engineer**

Understands and decides

AI can accelerate implementation, but the developer remains responsible for correctness, architecture, security, testing, and maintainability.

**Remember:** AI should strengthen your learning, not replace your thinking.

## **10. Practical Assignment for TAP Students**

**Assignment: Build a Product Management Module**

Develop a small product management application using React, TypeScript, ASP.NET Core Web API, and SQL Server.

### **Functional requirements**

1. Display all products.
2. Add a new product.
3. Edit an existing product.
4. Delete a product.
5. Store products in the database.
6. Use separate frontend components and service modules.
7. Implement REST API endpoints.
8. Explain the complete request-response flow.

### **Suggested API contract**

| HTTP Method | Endpoint             | Responsibility        |
| ----------- | -------------------- | --------------------- |
| GET         | `/api/products`      | Retrieve all products |
| GET         | `/api/products/{id}` | Retrieve one product  |
| POST        | `/api/products`      | Add a product         |
| PUT         | `/api/products/{id}` | Update a product      |
| DELETE      | `/api/products/{id}` | Delete a product      |

### **Questions students must answer**

1. What is the difference between a class and an object?
2. Why do we need ProductService?
3. What is the responsibility of a Web API?
4. What is JSON serialization?
5. What is the difference between synchronous and asynchronous execution?
6. Why do we use primary and foreign keys?
7. What is the purpose of a stored procedure?
8. How can AI help us develop this application?

## **11. Learning Outcomes**

By the end of this learning journey, students should be able to:

- Explain programming fundamentals with practical examples.
- Design applications using OOP concepts.
- Understand frontend, backend, and database architecture.
- Build reusable REST APIs.
- Apply separation of concerns and design principles.
- Work with SQL queries and stored procedures.
- Understand synchronous and asynchronous execution.
- Use AI coding agents while retaining engineering ownership.

## **Mentor's Takeaway**

> A person who knows only how to operate tools may complete a task. A person who understands engineering principles can design, build, debug, and improve an entire system.

In house construction, we do not want people who merely know how to apply paint. We need people who understand the foundation, columns, beams, electrical wiring, and plumbing.

Likewise, in software engineering, do not become someone who merely copies code generated by AI.

**Understand the foundation. Design the structure. Build the application. Test the behavior. Own the outcome.**

That is the journey from a programmer to a software engineer.