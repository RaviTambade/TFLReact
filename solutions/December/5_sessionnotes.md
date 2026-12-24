# **TAP Session Notes – December 24, 2026**

## **Topic: Frontend, Backend Architecture and Web API Design**

**Mentor:** Ravi Tambade – Transflower

### **1. Architectural Overview**

The session focused on understanding how frontend applications communicate with backend services through REST APIs.

The discussion covered the responsibilities of frontend, backend, data storage, and API endpoints while building scalable web applications using React and ASP.NET Core.

**Core architectural flow:**

```plaintext
       USER
        |
        v
  REACT APPLICATION
  (Frontend / UI)
        |
        | HTTP Request
        | GET / POST / PUT / DELETE
        v
  ASP.NET CORE WEB API
  (Backend / Controllers)
        |
        v
   BUSINESS LOGIC
        |
        v
   DATA ACCESS LAYER
        |
        v
  +------------------+
  | JSON File / MySQL|
  +------------------+
```

### **2. Understanding Data Storage**

Ravi Sir discussed different approaches to storing application data.

| JSON File Storage                | MySQL Database                       |
| -------------------------------- | ------------------------------------ |
| Stores data in JSON format       | Stores data in relational tables     |
| Suitable for simple applications | Suitable for enterprise applications |
| Limited querying capabilities    | Supports SQL queries                 |
| Manual file handling             | Database management system           |
| Suitable for prototypes          | Suitable for scalable systems        |

**Key learning:** Storage decisions should depend on application requirements, data complexity, concurrency, and scalability.

### **3. Understanding MVC Architecture**

The discussion introduced the MVC architectural pattern.

- **Model:** Represents application data and business entities.
- **View:** Represents the user interface.
- **Controller:** Handles incoming requests and coordinates application operations.

In our application:

- React is responsible for frontend components and user interactions.
- ASP.NET Core Web API can implement MVC using controllers.
- Backend APIs expose functionality to frontend applications.

Note: React uses component-based architecture; MVC is a pattern that can be implemented in the backend.

### **4. Understanding Web API Endpoints**

A Web API endpoint is an address through which an external application communicates with backend functionality.

For example:

| HTTP Verb | Endpoint            | Purpose            |
| --------- | ------------------- | ------------------ |
| GET       | `/api/products`     | Retrieve products  |
| GET       | `/api/products/101` | Retrieve a product |
| POST      | `/api/products`     | Create a product   |
| PUT       | `/api/products/101` | Update a product   |
| DELETE    | `/api/products/101` | Delete a product   |

The frontend sends HTTP requests containing payloads, usually in JSON format.

Example POST payload:

```json
{
  "id": 101,
  "name": "Laptop",
  "price": 55000
}
```

### **5. Mapping HTTP Requests to Backend Methods**

The session discussed how HTTP requests are mapped to backend handler methods and controller action methods.

**Approach 1: ASP.NET Core Minimal API**

```csharp
app.MapGet("/products", () =>
{
    return Results.Ok(products);
});

app.MapPost("/products", (Product product) =>
{
    products.Add(product);
    return Results.Created("/products", product);
});
```

Here:

- `MapGet()` handles HTTP GET requests.
- `MapPost()` handles HTTP POST requests.
- Handler methods process incoming requests.
- Results are returned to the frontend.

**Approach 2: MVC Controller**

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost]
    public IActionResult Post(Product product)
    {
        return Ok(product);
    }
}
```

Here, HTTP verbs are mapped to controller action methods using attributes.

### **6. Key Learning Outcomes**

By the end of this discussion, students should understand:

1. How frontend and backend applications communicate.
2. Why APIs act as a bridge between React and ASP.NET Core.
3. Differences between JSON file storage and MySQL databases.
4. Fundamental concepts of MVC architecture.
5. How API URLs are mapped to backend methods.
6. How HTTP GET and POST requests work.
7. How JSON payloads are exchanged between applications.
8. Differences between Minimal APIs and MVC Controllers.

### **7. Practical Assignment**

**Problem Statement: Build a Product Catalog REST API**

Develop a simple ASP.NET Core Web API that supports:

- GET – Retrieve all products.
- GET – Retrieve a product using its ID.
- POST – Add a new product.
- PUT – Update an existing product.
- DELETE – Remove a product.

Initially, use an in-memory collection or JSON file for storage. Later, replace it with MySQL.

Connect this API to a React application using JavaScript `fetch()`.

### **8. Mentor's Takeaway**

> A frontend application does not need to know how data is stored in the backend. It only needs to understand the API contract.

React communicates with APIs. APIs coordinate business operations. The data access layer communicates with storage.

**Design the contract first, implement the backend next, and connect the frontend after that.**

That is how independent development squads can work together to build scalable software systems.

**Next learning milestone:** Build a complete React + ASP.NET Core Product Management application with CRUD operations, JSON payloads, API endpoints, and database integration.