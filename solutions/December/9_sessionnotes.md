# **TAP Session Notes – December 24, 2026**

## **Topic: Data Transportation and JSON Payloads**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)

### **1. Introduction: How Does Data Travel Between Applications?**

Imagine an online shopping application built using React. A customer registers by entering their name, email, and password.

Where does this information go?

- React collects the information through a form.
- The frontend prepares a request.
- The request carries data to a backend API.
- The backend receives and processes the data.
- The application stores the information in its database.

The important question is: **How can two applications built using different technologies communicate with each other?**

The answer is HTTP and JSON.

### **2. Understanding JSON as a Data Transportation Format**

JSON stands for **JavaScript Object Notation**.

It is a lightweight, text-based format used to exchange structured data between applications.

Example user data:

```json
{
    "id": 99,
    "name": "Nitish Kharat",
    "email": "nitish@example.com"
}
```

This JSON object represents a user.

The receiving application does not need to know which programming language created it.

The same JSON payload can be consumed by:

- Java Spring Boot REST API
- ASP.NET Core Web API
- Python FastAPI
- Node.js Express API

**Key concept:** JSON provides a common language for exchanging data across different technology stacks.

### **3. Sending JSON Through an HTTP POST Request**

A POST request is commonly used to submit new data to an API.

Example using JavaScript `fetch()`:

```javascript
const user = {
    id: 99,
    name: "Nitish Kharat",
    email: "nitish@example.com"
};

fetch("http://localhost:5000/api/users", {
    method: "POST",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
})
.then(response => {
    if (!response.ok) {
        throw new Error("Unable to add user");
    }

    return response.json();
})
.then(data => {
    console.log("User added successfully:", data);
})
.catch(error => {
    console.error(error);
});
```

**Important observations:**

- `method: "POST"` specifies the HTTP operation.
- `Content-Type: application/json` tells the API that the request body contains JSON.
- `JSON.stringify(user)` converts a JavaScript object into a JSON string.
- `body` carries the actual request payload.
- `response.json()` reads the JSON response returned by the API.

### **4. Understanding the Request and Response Flow**

## **JSON Data Transportation**

**React Application**

JavaScript user object

`id: 99, name: "Nitish Kharat"`

**JSON.stringify()**

Object converted into JSON text

**HTTP POST Request**

Content-Type: application/json

Request Body: JSON payload

**Backend REST API**

Java / .NET / Python / Node.js

Receives and deserializes JSON

**Data Processing and Storage**

Validate → Process → Add user

**HTTP Response**

**React Application**

User added successfully

### **5. Backend: Receiving JSON in ASP.NET Core**

An ASP.NET Core Minimal API can receive the same JSON payload.

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/api/users", (User user) =>
{
    Console.WriteLine($"User ID: {user.Id}");
    Console.WriteLine($"Name: {user.Name}");

    return Results.Ok(new
    {
        message = "User added successfully",
        user = user
    });
});

app.Run();

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
```

ASP.NET Core automatically deserializes the incoming JSON request body into the `User` object.

The same concept exists in other backend technologies:

| Technology       | JSON receiving mechanism             |
| ---------------- | ------------------------------------ |
| ASP.NET Core     | Model binding / JSON deserialization |
| Java Spring Boot | `@RequestBody`                       |
| Python FastAPI   | Pydantic request model               |
| Node.js Express  | `express.json()` middleware          |

### **6. Verify Successful Data Reception**

Sending a request is only half the job. A developer must also verify that the backend received and processed the expected information.

Verification can happen through:

1. Browser Developer Tools – Network tab.
2. Postman – inspect request and response.
3. Backend console logs – verify received values.
4. HTTP status code – check whether the operation succeeded.
5. Database – verify that the record was actually persisted.

Common HTTP response codes:

| Status code               | Meaning                        |
| ------------------------- | ------------------------------ |
| 200 OK                    | Request processed successfully |
| 201 Created               | New resource created           |
| 400 Bad Request           | Invalid request data           |
| 401 Unauthorized          | Authentication required        |
| 500 Internal Server Error | Server-side failure            |

Note: Returning a success response does not automatically prove that data was stored in a database. Verify persistence separately.

### **7. Hands-on Lab: Add a User Through a REST API**

**Problem statement:** Build a simple user registration workflow using React and ASP.NET Core Web API.

**Step 1 – Create a JSON payload**

```json
{
    "id": 99,
    "name": "Nitish Kharat",
    "email": "nitish@example.com"
}
```

**Step 2 – Send it using POST from React or Postman.**

**Step 3 – Receive the payload in ASP.NET Core.**

**Step 4 – Display the received user details in the backend console.**

**Step 5 – Return a success response to the frontend.**

**Step 6 – Extend the API to save the user in a database.**

### **8. Learning Outcomes**

After this session, students should be able to:

- Explain JSON as a universal data exchange format.
- Understand HTTP request and response payloads.
- Construct JSON objects in JavaScript.
- Send POST requests using the Fetch API.
- Understand `JSON.stringify()` and `response.json()`.
- Receive JSON data in ASP.NET Core Web API.
- Verify successful data transmission and processing.
- Recognize that frontend and backend technologies can be different.

### **Mentor's Takeaway**

A React developer does not need to know whether the backend is written in Java, .NET, Python, or Node.js to send a JSON request.

A backend developer does not need to know whether the frontend is React, Angular, Vue, or a mobile application to receive JSON.

**HTTP is the communication channel. JSON is the common data language. APIs are the contract between applications.**

Remember:

> Technology stacks may change, but the fundamentals of data transportation remain the same. Learn the communication contract before learning the framework.
