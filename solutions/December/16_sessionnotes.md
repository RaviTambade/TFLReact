# **TAP Session Notes – December 24, 2026**

## **Topic: HTTP Methods, Payloads, and Authentication Logic**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project:** React + TypeScript + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: Understanding HTTP Communication**

Imagine an online shopping application.

A customer wants to:

- View products.
- Register an account.
- Log in.
- Update product information.
- Remove a product.

How does the frontend communicate these requirements to the backend?

Through HTTP methods and REST APIs.

HTTP provides a standard communication mechanism between frontend and backend applications.

The four important HTTP methods discussed in this session are:

| HTTP Method | Purpose              | Example        |
| ----------- | -------------------- | -------------- |
| GET         | Retrieve information | Fetch products |
| POST        | Create information   | Register user  |
| PUT         | Update information   | Edit product   |
| DELETE      | Remove information   | Delete product |

### **2. Understanding HTTP Methods with an Online Shopping Example**

**GET – Retrieve Products**

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => response.json())
    .then(data => console.log(data));
```

GET retrieves information from the backend.

**POST – Register a User**

```javascript
const user = {
    username: "admin",
    password: "1234"
};

fetch("http://localhost:5124/api/auth/login", {
    method: "POST",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(user)
});
```

POST sends information to the backend.

**PUT – Update a Product**

```javascript
const product = {
    id: 101,
    name: "Laptop",
    price: 60000
};

fetch("http://localhost:5124/api/products/101", {
    method: "PUT",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(product)
});
```

PUT submits updated resource information.

**DELETE – Remove a Product**

```javascript
fetch("http://localhost:5124/api/products/101", {
    method: "DELETE"
});
```

DELETE requests removal of a resource.

### **3. Understanding HTTP Headers and JSON Payloads**

When sending data to a Web API, we need to communicate the format of the request body.

Example:

```javascript
headers: {
    "Content-Type": "application/json"
}
```

This tells the backend that the request body contains JSON data.

Consider this JavaScript object:

```javascript
const credential = {
    username: "admin",
    password: "1234"
};
```

JavaScript objects and JSON strings are different representations.

To convert the JavaScript object into JSON text, we use:

```javascript
JSON.stringify(credential);
```

Result:

```json
{
    "username": "admin",
    "password": "1234"
}
```

**Remember:**

- JavaScript object: Application data structure.
- `JSON.stringify()`: Converts an object into JSON text.
- HTTP body: Carries the JSON text to the backend.
- `Content-Type`: Describes the request body format.

### **4. Authentication Logic: Login as a Service**

Ravi Sir emphasized separating authentication logic from the React UI.

A Login component should not contain all the authentication and communication logic.

Instead, we delegate authentication to a reusable service.

Suggested structure:

```plaintext
src/
│
├── components/
│   ├── Login.tsx
│   ├── Register.tsx
│   └── Products.tsx
│
├── services/
│   ├── AuthService.ts
│   └── ProductService.ts
│
└── App.tsx
```

Responsibilities:

| Component         | Responsibility                                       |
| ----------------- | ---------------------------------------------------- |
| Login.tsx         | Collect username and password                        |
| AuthService.ts    | Send credentials and process authentication response |
| ProductService.ts | Retrieve and manage product data                     |
| App.tsx           | Compose application routes and components            |

### **5. Implementing AuthService**

For classroom demonstration, Ravi Sir discussed validating credentials such as:

- Username: `admin`
- Password: `1234`

We can initially demonstrate this logic using a service.

**AuthService.ts**

```typescript
export const AuthService = {

    authenticate: (credential: {
        username: string;
        password: string;
    }) => {

        if (
            credential.username === "admin" &&
            credential.password === "1234"
        ) {
            return Promise.resolve(true);
        }

        return Promise.resolve(false);
    }
};
```

This is a simulated authentication service. In a real application, credentials must be sent to the backend and validated securely.

### **6. Login Component and State Management**

The Login component collects credentials and maintains login status.

**Login.tsx**

```typescript
import { useState } from "react";
import { AuthService } from "../services/AuthService";

function Login() {

    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");

    const [status, setStatus] = useState(false);
    const [message, setMessage] = useState("");

    const handleLogin = () => {

        const credential = {
            username: username,
            password: password
        };

        AuthService.authenticate(credential)
            .then(data => {

                if (data) {
                    setStatus(true);
                    setMessage("Login successful");
                }
                else {
                    setStatus(false);
                    setMessage("Incorrect username or password");
                }

            })
            .catch(error => {
                setStatus(false);
                setMessage("Authentication failed");
                console.error(error);
            });
    };

    return (
        <div>
            <h2>Login</h2>

            <input
                type="text"
                placeholder="Username"
                value={username}
                onChange={e => setUsername(e.target.value)}
            />

            <br />

            <input
                type="password"
                placeholder="Password"
                value={password}
                onChange={e => setPassword(e.target.value)}
            />

            <br />

            <button onClick={handleLogin}>
                Login
            </button>

            <p>{message}</p>

            {status && <h3>Welcome, {username}</h3>}
        </div>
    );
}

export default Login;
```

### **7. Understanding React Login State**

The component uses React state to track the authentication result.

```typescript
const [status, setStatus] = useState(false);
```

Initially:

```plaintext
status = false
```

After successful authentication:

```plaintext
status = true
```

React automatically re-renders the component when state changes.

**Login State Flow**

**Login Form**

Username + Password

**AuthService.authenticate()**

Success

`status = true`

Welcome message

Failure

`status = false`

Error message

**Important distinction:** A boolean login state in a React component is useful for demonstrating conditional rendering. It is not secure authentication by itself. A production application needs backend authentication, secure session or token handling, and protected API endpoints.

### **8. Divide-and-Rule Principle in Software Engineering**

Ravi Sir highlighted the divide-and-rule principle.

Imagine building a large Online Shopping Application.

Instead of developing everything together, divide the problem into smaller independent responsibilities.

For example:

- Authentication
- Product Catalog
- Shopping Cart
- Order Management
- Database Management
- Frontend Components

Each module can be designed, developed, tested, and integrated independently.

This reduces complexity and supports parallel team development.

### **9. Seven Technology Areas Used in Application Development**

Ravi Sir outlined the different languages, technologies, and syntaxes students encounter while building an end-to-end application.

## **Seven Technology Areas**

1. **HTML**

   Defines the structure of web pages and elements.
2. **JavaScript / React**

   Implements frontend logic, components, events, and state management.
3. **C#**

   Implements backend business logic, classes, objects, and services.
4. **ASP.NET MVC**

   Organizes web application responsibilities through Model, View, and Controller.
5. **ASP.NET Web API**

   Exposes HTTP endpoints for communication between applications.
6. **Serialization**

   Converts objects into formats such as JSON and reconstructs objects from received data.
7. **Database / SQL**

   Defines tables, relationships, queries, and persistent data storage.

### **10. Understanding the Complete Application Architecture**

These seven areas collaborate to build one working software product.

```plaintext
                 USER
                  |
                  v
             HTML / React
                  |
                  v
          JavaScript / State
                  |
                  v
          Authentication Service
                  |
                  v
             HTTP Request
                  |
                  v
          ASP.NET Core Web API
                  |
                  v
              C# Logic
                  |
                  v
          Serialization / JSON
                  |
                  v
             Database / SQL
```

Each technology has a defined responsibility.

A student does not need to master every framework at once. The important thing is to understand how these technologies collaborate.

### **11. Practical Lab: Authentication and Product Management**

**Problem statement:** Build a React application with login functionality and product management APIs.

**Part A – Authentication**

- Create a Login component.
- Capture username and password.
- Create an AuthService.
- Demonstrate credential validation.
- Maintain login status using `useState()`.
- Display success and failure messages.

**Part B – HTTP Methods**

- Use GET to fetch products.
- Use POST to add a product.
- Use PUT to update a product.
- Use DELETE to remove a product.
- Send JSON payloads using `JSON.stringify()`.

**Part C – Architecture**

- Keep authentication logic inside AuthService.
- Keep product communication inside ProductService.
- Keep UI rendering inside React components.
- Keep backend business logic inside the API.
- Store persistent data in the database.

### **12. Learning Outcomes**

After this session, students should be able to:

- Differentiate GET, POST, PUT, and DELETE.
- Understand HTTP request headers and body payloads.
- Convert JavaScript objects into JSON strings.
- Design reusable authentication services.
- Implement login state using React hooks.
- Understand conditional rendering.
- Separate frontend responsibilities from backend responsibilities.
- Recognize the seven technology areas involved in full-stack development.
- Apply divide-and-rule thinking to software architecture.

### **Mentor's Takeaway**

A large software application may appear complicated because many technologies are involved.

But look carefully.

HTML structures the page. React manages the interface. JavaScript handles interactions. C# implements business logic. ASP.NET Core exposes APIs. Serialization transports data. SQL stores information.

Each technology solves a particular problem.

This is the divide-and-rule principle applied to software engineering.

**Don't try to understand the entire application as one giant program. Break it into responsibilities, understand each responsibility, and then understand how the pieces communicate.**

> A good full-stack engineer is not someone who knows many syntaxes. A good full-stack engineer understands how different technologies work together to solve one business problem.