# **TAP Session Notes – December 24, 2026**

## **Project Development: Authentication, API Design and React Architecture**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Focus:** Building a scalable web application through user stories, REST APIs and React components.

### **1. Session Overview**

Today's session focused on developing a real-world application by following a project-based learning approach.

Students explored how to translate business requirements into user stories, define acceptance criteria, design backend APIs and integrate them with React frontend components.

The session emphasized three important engineering principles:

1. Understand requirements before writing code.
2. Design reusable APIs before integrating frontend components.
3. Separate responsibilities to support scalable application development.

### **2. User Authentication and Registration**

**User Story 1: User Login**

Business requirement:

As an existing user, I want to log in using my username and password so that I can access the application.

**Acceptance Criteria:**

- Login form should contain username and password fields.
- Both fields should be validated.
- Credentials should be submitted to the Web API.
- Backend should authenticate the user.
- Application should handle successful and unsuccessful login attempts.
- Network errors and server failures should be handled gracefully.

**Expected API interaction:**

```http
POST /api/auth/login
Content-Type: application/json
```

Request payload:

```json
{
  "username": "student",
  "password": "password123"
}
```

Expected outcomes:

- Successful authentication.
- Invalid credentials.
- Server error.
- Network failure.

Reference: 00:05:17 – User Login Story

**User Story 2: User Registration**

Business requirement:

As a new visitor, I want to register an account so that I can access the application.

**Acceptance Criteria:**

The registration form should capture:

| Field          | Description           |
| -------------- | --------------------- |
| First Name     | User's first name     |
| Last Name      | User's last name      |
| Username       | Unique login identity |
| Password       | Account password      |
| Email          | Email address         |
| Contact Number | Mobile number         |

Implementation requirements:

- Validate all mandatory fields.
- Validate email and contact number.
- Submit registration information using HTTP POST.
- Backend should validate and store user information.
- Return an appropriate response after registration.

Expected API:

```http
POST /api/auth/register
```

Reference: 00:13:44 – User Registration Story

### **3. Architecture and REST API Design**

Students explored how to organize backend functionality into reusable APIs.

**Important concepts:**

- ASP.NET Core Web API
- MVC architecture
- HTTP request and response
- JSON data exchange
- RESTful endpoint design
- Authentication and authorization
- Separation of concerns

**Proposed API organization:**

```plaintext
                 React Application
                        |
                HTTP / JSON Requests
                        |
              ASP.NET Core Web API
                        |
             +----------+----------+
             |                     |
        AuthController       ProductController
             |                     |
        AuthService          ProductService
             |                     |
        User Database       Product Database
```

**Squad Development Approach**

Backend responsibilities can be divided into independent development areas.

| Squad                | Responsibility               |
| -------------------- | ---------------------------- |
| Authentication Squad | Login and registration APIs  |
| Product Squad        | Product catalog APIs         |
| Frontend Squad       | React components and routing |
| Integration Squad    | API integration and testing  |

This separation enables parallel development and independent testing.

### **4. React Frontend Architecture**

Students discussed how React applications should be structured for maintainability and scalability.

Key concepts:

- Component-based architecture.
- UI routing.
- Service layer separation.
- REST API integration.
- Dynamic data rendering.
- Asynchronous programming.

**Suggested React structure:**

```plaintext
src/
 |
 +-- components/
 |     +-- Login.tsx
 |     +-- Register.tsx
 |     +-- ProductList.tsx
 |
 +-- services/
 |     +-- AuthService.ts
 |     +-- ProductService.ts
 |
 +-- App.tsx
 +-- main.tsx
```

**Why introduce a service layer?**

React components should concentrate on user interface responsibilities, while service classes/functions should handle communication with backend APIs.

For example:

```plaintext
Login Component
      |
      v
AuthService
      |
      v
fetch()
      |
      v
ASP.NET Core Web API
      |
      v
Authentication Response
      |
      v
Update React UI
```

### **5. Asynchronous Operations in React**

Students explored asynchronous communication between frontend and backend applications.

Important concepts:

- JavaScript Promises.
- `then()` and `catch()`.
- `async` and `await`.
- Fetch API.
- HTTP response handling.
- Delayed server responses.

Example:

```typescript
const handleLogin = async () => {

    try {

        const response = await fetch(
            "http://localhost:5124/api/auth/login",
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    username,
                    password
                })
            }
        );

        if (!response.ok) {
            throw new Error("Login failed");
        }

        const data = await response.json();

        console.log(data);

    } catch (error) {

        console.error(error);

    }
};
```

The important learning was that HTTP communication is asynchronous. The application must wait for the server response before deciding what to display.

### **6. Key Learning Outcomes**

By the end of this session, students should understand:

1. How to convert business requirements into user stories.
2. How to define acceptance criteria.
3. How to design authentication and registration APIs.
4. How MVC architecture organizes backend responsibilities.
5. How JSON enables frontend-backend communication.
6. How React components communicate through service functions.
7. How Promises and Fetch API handle asynchronous operations.
8. How independent squads can work on reusable APIs.

### **7. Practical Assignment**

Hands-on exercise

**Build an Authentication Module for Transflower Retail Store.**

Students should implement:

- Login component.
- Registration component.
- AuthService.
- ASP.NET Core authentication endpoints.
- Form validation.
- API integration.
- Error handling.
- Navigation after successful login.

**Expected deliverable:** A working React frontend integrated with ASP.NET Core Web API.

### **8. Mentor's Message**

> Software engineering is not about writing individual components or APIs. It is about understanding how different components collaborate to solve a business problem.

A login screen is not just a React component. It is a complete interaction involving user experience, validation, HTTP communication, backend authentication, database access and application navigation.

**Think in terms of user stories. Design in terms of components. Implement in terms of services. Validate through working software.**

— Ravi Tambade\
Chief Mentor, Transflower Learning

**Next learning milestone:** Integrate Login and Registration with React Router, protect application routes and implement role-based dashboard navigation.