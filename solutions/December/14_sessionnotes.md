# **TAP Session Notes – December 24, 2026**

## **Topic: Frontend Components and Fetch API Mechanics**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project:** React + TypeScript + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: How Does React Communicate with a Backend?**

Consider an Online Shopping Application.

A customer opens the Products page. React needs to retrieve product information from the backend and display it on the screen.

Where does this data come from?

It comes from a REST API exposed by the backend application.

The frontend does not directly access the backend database. Instead, it communicates through HTTP requests.

The basic flow is:

1. User opens the Products page.
2. React component requests product information.
3. ProductService invokes the REST API.
4. Backend processes the request.
5. API returns JSON data.
6. React updates its state.
7. React renders the products.

**Important concept:** React manages the user interface. The Web API provides the application data.

### **2. Understanding Frontend Application Structure**

A React application should organize its code according to responsibilities.

Example project structure:

```plaintext
TFL-React/
│
├── src/
│   │
│   ├── components/
│   │   ├── Login.tsx
│   │   ├── Register.tsx
│   │   ├── Products.tsx
│   │   └── ProductDetails.tsx
│   │
│   ├── services/
│   │   ├── AuthService.ts
│   │   └── ProductService.ts
│   │
│   ├── models/
│   │   └── Product.ts
│   │
│   ├── App.tsx
│   └── main.tsx
│
└── package.json
```

Responsibilities:

| Folder / File | Responsibility                           |
| ------------- | ---------------------------------------- |
| components    | UI rendering and user interactions       |
| services      | API communication and reusable functions |
| models        | TypeScript data structures               |
| App.tsx       | Application routes and composition       |
| main.tsx      | React application entry point            |

For example:

- `Login.tsx` displays the login form.
- `Products.tsx` displays the product catalog.
- `AuthService.ts` communicates with authentication APIs.
- `ProductService.ts` communicates with product APIs.

This is an example of **Separation of Concerns**.

### **3. Understanding the JavaScript Fetch Function**

JavaScript provides an inbuilt function called `fetch()`.

It is used to make HTTP requests to external resources, including REST APIs.

Example:

```javascript
fetch("http://localhost:5124/api/products");
```

This sends an HTTP GET request by default.

The server processes the request and eventually returns a response.

However, the response does not arrive immediately.

Why?

Because the request travels through the network, reaches the server, gets processed, and returns to the browser.

This introduces an important programming concept:

**Asynchronous Programming.**

### **4. Why Does Fetch Return a Promise?**

Imagine ordering food at a restaurant.

You place your order and receive a token. You do not stand at the counter blocking everyone until your food is ready.

You continue with other activities. When your order is ready, you collect it.

JavaScript works similarly.

When `fetch()` is called:

- The browser initiates the HTTP request.
- JavaScript continues executing other code.
- The server processes the request.
- A response arrives later.
- The Promise is fulfilled or rejected.

A Promise represents the eventual completion or failure of an asynchronous operation.

**Asynchronous Fetch Execution**

**React Component**

Calls `fetch()`

**Promise returned**

Request is in progress

**JavaScript**

Continues other work

**Web API**

Processes request

Server response arrives

**Promise fulfilled**

`.then()` executes the next operation.

### **5. Understanding the&#x20;**`.then()`**&#x20;Keyword**

The `.then()` method is used to execute logic after a Promise is fulfilled.

Basic example:

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => {
        console.log(response);
    });
```

What happens here?

1. `fetch()` initiates the request.
2. It returns a Promise.
3. `.then()` registers a callback.
4. When the response arrives, the callback executes.
5. The response object becomes available inside the callback.

This is why we cannot immediately use the response as if it were already available.

Incorrect approach:

```javascript
const products = fetch("http://localhost:5124/api/products");

console.log(products);
```

This variable contains a Promise, not the actual product collection.

### **6. Understanding response.json()**

The Fetch API initially provides a Response object.

The actual JSON body must be read separately.

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => {
        return response.json();
    })
    .then(data => {
        console.log(data);
    });
```

Notice that `response.json()` also returns a Promise.

Why?

Because reading and parsing the response body is asynchronous.

Therefore, we have two asynchronous operations:

1. Fetch the HTTP response.
2. Read and parse the JSON response body.

The second `.then()` receives the parsed JavaScript data.

### **7. Building a Reusable ProductService**

Instead of writing fetch logic repeatedly inside React components, we can encapsulate it inside a service.

**ProductService.ts**

```typescript
const API_URL = "http://localhost:5124/api/products";

export const ProductService = {

    getAll: () => {

        return fetch(API_URL)
            .then(response => {

                if (!response.ok) {
                    throw new Error("Unable to fetch products");
                }

                return response.json();
            });
    }
};
```

The `getAll()` function returns a Promise.

Any React component can reuse this function.

Benefits:

- API communication is centralized.
- Components remain easier to understand.
- Duplicate code is reduced.
- API endpoints can be changed in one place.
- Testing and maintenance become easier.

### **8. Consuming ProductService Inside a React Component**

Now let us connect the service to the React UI.

**Products.tsx**

```typescript
import { useEffect, useState } from "react";
import { ProductService } from "../services/ProductService";

interface Product {
    id: number;
    name: string;
    price: number;
}

function Products() {

    const [products, setProducts] = useState<Product[]>([]);

    useEffect(() => {

        ProductService.getAll()
            .then(data => {
                setProducts(data);
            })
            .catch(error => {
                console.error(error);
            });

    }, []);

    return (
        <div>
            <h2>Product Catalog</h2>

            {products.map(product => (
                <p key={product.id}>
                    {product.name} - ₹{product.price}
                </p>
            ))}
        </div>
    );
}

export default Products;
```

Let's understand the important concepts.

| React feature             | Responsibility                   |
| ------------------------- | -------------------------------- |
| `useState()`              | Maintains product collection     |
| `useEffect()`             | Initiates API request            |
| `ProductService.getAll()` | Fetches products                 |
| `.then()`                 | Processes successful response    |
| `setProducts()`           | Updates React state              |
| `.catch()`                | Handles request failures         |
| `.map()`                  | Creates UI elements for products |

### **9. Understanding Dynamic Rendering with map()**

Suppose the backend returns three products:

```javascript
const products = [
    { id: 1, name: "Laptop", price: 55000 },
    { id: 2, name: "Mobile", price: 25000 },
    { id: 3, name: "Keyboard", price: 1500 }
];
```

We do not need to write three separate paragraphs manually.

React's `map()` function dynamically creates elements based on the number of products.

```typescript
<div>
    {products.map(product => (
        <p key={product.id}>
            {product.name} - ₹{product.price}
        </p>
    ))}
</div>
```

If the API returns:

- 3 products → React renders 3 paragraphs.
- 5 products → React renders 5 paragraphs.
- 10 products → React renders 10 paragraphs.

The rendering is driven by the data collection.

**This is dynamic UI rendering.**

The number of UI elements depends on the number of records available in the collection.

### **10. Complete Data Flow: API to React UI**

## **Product Catalog – End-to-End Flow**

**ASP.NET Core Web API**

`GET /api/products`

JSON response

**ProductService.getAll()**

`fetch()` → `.then()` → `response.json()`

**Products Component**

`useEffect()` invokes the service

**React State**

`setProducts(data)`

**Dynamic UI**

`products.map()` renders product elements

### **11. Practical Lab: Build a Product Listing Component**

**Problem statement:** Create a React component that fetches product data from an ASP.NET Core REST API and displays the collection dynamically.

Tasks:

1. Create a `Product` TypeScript interface.
2. Create `ProductService.ts`.
3. Implement the `getAll()` function using `fetch()`.
4. Create `Products.tsx`.
5. Use `useState()` to maintain product data.
6. Use `useEffect()` to invoke the service.
7. Use `.then()` to process the response.
8. Use `.catch()` to handle errors.
9. Use `map()` to render the product collection.
10. Verify the application through the browser Network tab.

**Challenge:** Modify the backend API to return a different number of products. Observe how the React UI automatically adjusts to the collection size.

### **12. Learning Outcomes**

After this session, students should be able to:

- Understand React component and service organization.
- Explain the purpose of JavaScript's `fetch()` function.
- Understand asynchronous programming and Promises.
- Explain why API responses arrive after a delay.
- Use `.then()` to process asynchronous results.
- Understand `response.json()`.
- Build reusable API service functions.
- Connect React components with REST APIs.
- Manage collections using `useState()`.
- Fetch data using `useEffect()`.
- Dynamically render elements using `map()`.

### **Mentor's Takeaway**

A beginner thinks that calling an API means writing one line of `fetch()`.

An engineer understands the complete journey:

- A request is initiated.
- A Promise represents the pending operation.
- The server processes the request.
- A response arrives asynchronously.
- JSON is converted into JavaScript data.
- React state is updated.
- The UI is rendered again.

**The important lesson is not just learning&#x20;**`fetch()`**&#x20;or&#x20;**`.then()`**. It is understanding how asynchronous data flows through a software application.**

Remember:

> The API provides the data. The service manages communication. React state manages the data used by the UI. Components render that data.