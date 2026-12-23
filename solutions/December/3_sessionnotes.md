# **TAP Session Notes – December 23, 2026**

Transflower Acceleration Program (TAP) | React.js | TypeScript | REST API Integration

**Session conducted by:** Ravi Tambade\
**Participants:**  TAP students\
**Topic:** React Application – Fetching REST API Data and Implementing CRUD Operations

## **1. Session Objectives**

The objective was to help students understand how a frontend React application communicates with a backend REST API.

Key learning objectives:

1. Set up a basic React application.
2. Understand communication between React and REST APIs.
3. Use JavaScript `fetch()` to retrieve server-side data.
4. Understand React Hooks: `useState()` and `useEffect()`.
5. Render collections using JavaScript `map()`.
6. Separate API communication into dedicated service modules.
7. Implement CRUD operations using HTTP methods.
8. Understand Promises, Async/Await and error handling.

## **2. Topics Covered**

### **A. React Application Setup**

- Created a blank React application.
- Started the Products REST API running on port `5124`.
- Established communication between React frontend and backend API.

Architecture:

```plaintext
       React Application
              |
              |
          App.tsx
              |
          fetch()
              |
              |
       HTTP Request
              |
              v
      Products REST API
       localhost:5124
              |
              v
          Database
```

### **B. Fetching Data Using React Hooks**

Demonstrated how to retrieve products from a REST API using JavaScript `fetch()`.

Important concepts:

- `useState()` maintains application data.
- `useEffect()` executes API calls when the component loads.
- `fetch()` sends HTTP requests.
- `response.json()` converts the response into JavaScript objects.

Example:

```typescript
const [products, setProducts] = useState([]);

useEffect(() => {
    fetch("http://localhost:5124/products")
        .then(response => response.json())
        .then(data => setProducts(data))
        .catch(error => console.log(error));
}, []);
```

### **C. Rendering Products Using map()**

Discussed how JavaScript array functions help render dynamic UI elements.

```typescript
<div>
    {products.map(product => (
        <p key={product.id}>
            {product.name}
        </p>
    ))}
</div>
```

**Important learning:** Instead of hardcoding HTML elements, React generates UI dynamically using application data.

### **D. Separation of Concerns – Product Service**

Discussed why REST API communication should not be directly embedded in every React component.

Introduced a dedicated service layer.

Suggested project structure:

```plaintext
ReactApplication
│
├── src
│   │
│   ├── components
│   │     ├── ProductList.tsx
│   │     ├── ProductDetails.tsx
│   │     └── ProductForm.tsx
│   │
│   ├── services
│   │     └── productService.ts
│   │
│   ├── models
│   │     └── Product.ts
│   │
│   ├── App.tsx
│   └── main.tsx
```

The responsibilities are separated:

| Layer      | Responsibility          |
| ---------- | ----------------------- |
| Components | UI rendering            |
| Services   | REST API communication  |
| Models     | Data structure          |
| App.tsx    | Application composition |

### **E. Product Service Implementation**

Introduced exporting and importing service functions.

Example:

```typescript
// productService.ts

export function getAllProducts() {
    return fetch("http://localhost:5124/products")
        .then(response => response.json());
}
```

Using the service inside `App.tsx`:

```typescript
import { useEffect, useState } from "react";
import { getAllProducts } from "./services/productService";

function App() {

    const [products, setProducts] = useState([]);

    useEffect(() => {
        getAllProducts()
            .then(data => setProducts(data))
            .catch(error => console.log(error));
    }, []);

    return (
        <>
            <h1>Product List</h1>

            {products.map(product => (
                <p key={product.id}>
                    {product.name}
                </p>
            ))}
        </>
    );
}

export default App;
```

### **F. CRUD Operations Using Fetch API**

Discussed different HTTP methods used for communication between frontend and backend.

| Operation | HTTP Method | Purpose                    |
| --------- | ----------- | -------------------------- |
| Create    | POST        | Add a new product          |
| Read      | GET         | Retrieve products          |
| Update    | PUT         | Modify an existing product |
| Delete    | DELETE      | Remove a product           |

Example – POST:

```typescript
fetch("http://localhost:5124/products", {
    method: "POST",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(product)
});
```

Example – PUT:

```typescript
fetch("http://localhost:5124/products/1", {
    method: "PUT",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(product)
});
```

Example – DELETE:

```typescript
fetch("http://localhost:5124/products/1", {
    method: "DELETE"
});
```

### **G. Async/Await and Error Handling**

Introduced modern asynchronous programming patterns.

```typescript
export async function getAllProducts() {

    try {
        const response = await fetch(
            "http://localhost:5124/products"
        );

        if (!response.ok) {
            throw new Error("Unable to fetch products");
        }

        return await response.json();

    }
    catch (error) {
        console.log(error);
        throw error;
    }
}
```

Important concepts:

- Promise-based programming.
- `async` and `await`.
- `try-catch` error handling.
- HTTP response status checking.
- JSON serialization and deserialization.

### **H. Additional Concepts Introduced**

- Bearer token authentication for secured REST API endpoints.
- Custom HTTP headers.
- jQuery AJAX as an alternative historical approach to AJAX communication.
- Moving API calls from UI components into service modules.

## **3. Key Architectural Learning**

**Separation of UI and Business Communication**

**React Components**

ProductList | ProductDetails | ProductForm

**Product Service Layer**

getAllProducts | addProduct | updateProduct | deleteProduct

**REST API**

GET | POST | PUT | DELETE

**Backend and Database**

**Mentor's message:**

A React component should focus on presentation and user interaction. A service should focus on communicating with external systems.

This separation makes applications easier to maintain, test, reuse and extend.

## **4. Student Practical Assignments**

Students should independently implement the following exercises:

1. Create a React application that fetches products from the REST API.
2. Display products using `map()`.
3. Create a separate `productService.ts` module.
4. Implement GET and display all products.
5. Implement POST to add a product.
6. Implement PUT to update a product.
7. Implement DELETE to remove a product.
8. Add loading and error messages.
9. Refactor the application into reusable components.

## **5. Important Learning Outcomes**

By the end of this session, students should understand:

- How frontend applications communicate with backend REST APIs.
- How to consume REST APIs using JavaScript Fetch.
- How React Hooks manage application state and lifecycle.
- How arrays are transformed into dynamic UI using `map()`.
- How to organize React applications using components and services.
- How CRUD operations work over HTTP.
- How asynchronous programming works using Promises and Async/Await.


## **6. Mentor's Closing Thought**

> Learning React is not just about writing components. It is about understanding how components communicate, how data flows, how services interact with backend systems, and how an application is architected.

**Today's journey:**

`HTML → React Components → Hooks → Fetch API → Services → REST API → CRUD → Application Architecture`

**Transflower TAP – Learn. Apply. Build. Deploy.**
