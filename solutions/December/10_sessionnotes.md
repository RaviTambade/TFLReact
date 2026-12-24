# **TAP Session Notes – December 24, 2026**

## **Topic: Authentication Endpoints and API Execution**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Application Context:** React + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: Connecting Authentication with Application APIs**

Consider an online shopping application.

Before a customer can access personalized features, the application needs to identify the customer.

The customer enters:

- Username
- Password

The React application sends these credentials to an authentication API. The backend validates them and returns an appropriate HTTP response.

This is the beginning of API-driven application development.

The important architectural idea discussed in the session is:

**Authentication APIs and Product APIs should have separate responsibilities.**

### **2. Understanding Authentication Credentials**

A login request contains user credentials represented as a JSON object.

Example:

```json
{
    "username": "nitish",
    "password": "pass@123"
}
```

The frontend sends this payload to the backend using an HTTP POST request.

```http
POST /api/auth/login
Content-Type: application/json
```

The backend receives the credentials, validates them, and returns a response.

Example successful response:

```http
HTTP/1.1 200 OK
Content-Type: application/json
```

```json
{
    "message": "Login successful",
    "username": "nitish"
}
```

**Important:** HTTP 200 indicates that the request was successfully processed. It does not, by itself, prove that authentication was successful. The application must also validate the credentials and return an appropriate result.

For invalid credentials, a typical response is:

```http
HTTP/1.1 401 Unauthorized
```

### **3. Designing Authentication Endpoints**

Authentication functionality can be organized into separate API endpoints.

| HTTP Method | Endpoint             | Responsibility                                |
| ----------- | -------------------- | --------------------------------------------- |
| POST        | `/api/auth/register` | Register a new user                           |
| POST        | `/api/auth/login`    | Authenticate user credentials                 |
| GET         | `/api/auth/profile`  | Retrieve authenticated user's profile         |
| POST        | `/api/auth/logout`   | End the application session, where applicable |

Why POST for login and registration?

Because these operations submit information to the server through the HTTP request body.

### **4. ASP.NET Core Web API – Login and Register**

A simple Minimal API demonstration:

```csharp
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapPost("/api/auth/login", (LoginRequest request) =>
{
    if (request.Username == "nitish" &&
        request.Password == "pass@123")
    {
        return Results.Ok(new
        {
            message = "Login successful"
        });
    }

    return Results.Unauthorized();
});

app.MapPost("/api/auth/register", (RegisterRequest request) =>
{
    return Results.Created(
        "/api/users/99",
        new
        {
            id = 99,
            username = request.Username,
            message = "Registration successful"
        });
});

app.Run();

public record LoginRequest(
    string Username,
    string Password);

public record RegisterRequest(
    string Username,
    string Password,
    string Email);
```

This is a teaching demonstration. A production authentication system should use password hashing, database-backed user validation, input validation, and secure token or cookie handling. Never store plain-text passwords.

### **5. Product API – A Separate Responsibility**

Authentication and product management are different business capabilities.

A shopping application should not mix login logic with product retrieval logic.

For example:

```csharp
var products = new[]
{
    new { Id = 1, Name = "Laptop", Price = 55000 },
    new { Id = 2, Name = "Mobile", Price = 25000 },
    new { Id = 3, Name = "Keyboard", Price = 1500 }
};

app.MapGet("/api/products", () =>
{
    return Results.Ok(products);
});
```

The frontend can independently invoke this endpoint to fetch product information.

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => response.json())
    .then(data => {
        console.log(data);
    })
    .catch(error => {
        console.error(error);
    });
```

### **6. Application Architecture: Separate APIs, Shared Application**

## **Online Shopping Application**

**React Frontend**

Login | Register | Products | Cart

HTTP requests carrying JSON payloads

**ASP.NET Core Web API**

**Authentication API**

/api/auth/login

/api/auth/register

**Product API**

/api/products

/api/products/{id}

**Business Logic and Data Layer**

User Repository | Product Repository | Database

This separation allows different development squads to work independently.

For example:

- Squad 1: Authentication and Registration.
- Squad 2: Product Catalog.
- Squad 3: Shopping Cart.
- Squad 4: Order Management.

Each squad works against agreed API contracts.

### **7. Specification-Driven Programming**

Ravi Sir emphasized working according to specifications.

Before implementing an API, developers should understand:

1. What is the endpoint?
2. Which HTTP method should be used?
3. What request payload is expected?
4. What validation rules apply?
5. What response should be returned?
6. Which HTTP status code is appropriate?

Example API contract:

| Specification       | Login API             |
| ------------------- | --------------------- |
| Endpoint            | `/api/auth/login`     |
| Method              | POST                  |
| Input               | Username and password |
| Success             | 200 OK                |
| Invalid credentials | 401 Unauthorized      |
| Content type        | application/json      |

This contract becomes a shared agreement between frontend and backend developers.

**Design the contract first. Implement the API next. Integrate the components afterward.**

### **8. Building and Running the .NET Application**

The backend must be compiled and executed before the React frontend can communicate with it.

Common .NET CLI commands:

```bash
# Restore dependencies
dotnet restore

# Compile the application
dotnet build

# Execute the application
dotnet run
```

Typical execution flow:

1. **Open the .NET solution**

   Locate the ASP.NET Core Web API project.
2. **Build the project**

   Check compilation errors and warnings.
3. **Run the application**

   Start the backend server using `dotnet run`.
4. **Verify the API endpoint**

   Use Swagger or Postman to test login and product APIs.
5. **Connect React frontend**

   Invoke backend endpoints using the Fetch API.

### **9. Practical Assignment**

**Problem Statement: Build Authentication and Product APIs for an Online Shopping Application.**

Backend requirements:

- Create a .NET Web API project.
- Implement POST `/api/auth/register`.
- Implement POST `/api/auth/login`.
- Implement GET `/api/products`.
- Implement GET `/api/products/{id}`.
- Return appropriate HTTP status codes.
- Test endpoints using Swagger or Postman.

Frontend requirements:

- Create Login and Register components.
- Send credentials using POST requests.
- Fetch product data using GET requests.
- Display products in a React component.
- Show appropriate messages for successful and failed operations.

### **10. Learning Outcomes**

After this session, students should understand:

- How authentication credentials travel through JSON payloads.
- How to design login and registration endpoints.
- Why authentication and product APIs have separate responsibilities.
- How HTTP status codes communicate API outcomes.
- How specification-driven programming helps frontend and backend integration.
- How to build and execute an ASP.NET Core application.
- How React components consume multiple REST API endpoints.

### **Mentor's Takeaway**

Think of an application as a collection of cooperating business capabilities.

Authentication identifies the customer. Product Catalog provides products. Shopping Cart manages selections. Order Management processes purchases.

Each capability exposes APIs through well-defined contracts.

**A good software engineer does not start by writing code. A good software engineer first understands the requirement, defines the contract, builds the component, and verifies its execution.**

*One requirement. One API contract. One independently testable component. One integrated application.*

