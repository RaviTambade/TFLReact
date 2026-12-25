# **TAP Classroom Notes: Invoking REST APIs from React**

**Topic:** React + TypeScript + REST API Integration

**Learning objective:** Understand how a React application communicates with backend REST APIs, retrieves data, handles asynchronous operations, and displays the results.

These notes follow the uploaded classroom material, with TypeScript examples and practical improvements for the current React learning journey.

## **1. The story: React application as a customer**

Imagine a Transflower Retail Store. A customer visits the store and asks the receptionist:

"Show me all available products."

The receptionist contacts the inventory department, gets the product details and displays them to the customer.

A React application works similarly.

- React component = Customer-facing interface.
- REST API = Communication channel.
- ASP.NET Core Web API = Backend department.
- Database = Permanent storage.

**React to REST API communication**

```plaintext
     React Component
            |
            | HTTP Request
            v
       REST API
            |
            v
     ASP.NET Core
            |
            v
        Database
            |
            v
      JSON Response
            |
            v
     React Component
            |
            v
       UI Rendering
```

## **2. What is a REST API?**

REST stands for Representational State Transfer.

A REST API allows different applications to communicate through HTTP.

For example:

| HTTP Method | Purpose          | Example              |
| ----------- | ---------------- | -------------------- |
| GET         | Retrieve data    | Get all products     |
| POST        | Create data      | Add a product        |
| PUT         | Update data      | Update product       |
| PATCH       | Partially update | Change product price |
| DELETE      | Delete data      | Remove a product     |

Example API endpoints:

```plaintext
GET     /api/products
GET     /api/products/101
POST    /api/products
PUT     /api/products/101
DELETE  /api/products/101
```

The server typically exchanges JSON data with the React application.

## **3. Invoking REST APIs using Fetch API**

The browser provides a built-in API called `fetch()`.

It allows JavaScript and TypeScript applications to send HTTP requests.

### **Basic example**

```typescript
const response = await fetch("https://api.example.com/products");
const products = await response.json();
console.log(products);
```

Understand the execution:

1. `fetch()` sends an HTTP request.
2. The server processes the request.
3. The server sends an HTTP response.
4. `response.json()` reads and parses the response body.
5. The resulting JavaScript object or array can be used by React.

**Important:** `fetch()` returns a Promise. It does not automatically reject when the server returns HTTP 404 or 500. Always check `response.ok`.

## **4. Fetching data when a component mounts**

Suppose we want to display products when the React application starts.

First, define a TypeScript model.

```typescript
export interface Product {
    id: number;
    name: string;
    price: number;
}
```

Now create a component.

**ProductList.tsx**

```typescript
import { useEffect, useState } from "react";
import type { Product } from "./Product";

function ProductList() {

    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] =useState<string | null>(null);

    useEffect(() => {

        async function fetchProducts() {

            try {
                const response = await fetch("https://localhost:7001/api/products");
                if (!response.ok) {
                    throw new Error(`HTTP Error: ${response.status}` );
                }
                const data: Product[] = await response.json();
                setProducts(data);
            }
            catch (err) {
                setError(err instanceof Error ? err.message : "Something went wrong" );
            }
            finally {   setLoading(false); }
        }

        fetchProducts();
    }, []);

    if (loading) { return <h3>Loading products...</h3>;  }

    if (error) { return <p>Error: {error}</p>; }

    return (
        <div>
            <h2>Product Catalog</h2>

            {
              products.map(product => (
                <div key={product.id}>
                    <h3>{product.name}</h3>
                    <p>Price: ₹{product.price}</p>
                </div>
            ))}
        </div>
    );
}

export default ProductList;
```

### **Understand the React Hooks**

| Hook        | Responsibility                                    |
| ----------- | ------------------------------------------------- |
| useState    | Maintain component data                           |
| useEffect   | Synchronize with external systems, such as an API |
| setProducts | Update product state                              |
| setLoading  | Update loading state                              |
| setError    | Update error state                                |

Why do we use `useEffect`?

Because retrieving products is an external operation. We want to synchronize our component with the API when the component is mounted.

The empty dependency array means the effect is scheduled after the initial mount. In development Strict Mode, React may perform an additional setup and cleanup cycle.

## **5. Fetch API vs Axios**

The uploaded notes demonstrate two approaches.

**Fetch API**

Built in

- No installation required.
- Native browser support.
- Manual HTTP error checking.
- Supports AbortController.

**Axios**

External library

- Requires installation.
- Automatic JSON transformation.
- Rejects on non-2xx HTTP responses by default.
- Supports interceptors.

Install Axios:

```bash
npm install axios
```

Example:

```typescript
import axios from "axios";
import type { Product } from "./Product";

async function getProducts(): Promise<Product[]> {

    const response = await axios.get<Product[]>("https://localhost:7001/api/products");
    return response.data;
}
```

Notice the difference:

```typescript
// Fetch
const response = await fetch(url);
const data = await response.json();

// Axios
const response = await axios.get(url);
const data = response.data;
```

## **6. Fetching data based on a user action**

Not every API call needs to happen when the component mounts.

Imagine a button:

**Fetch Products**

When the user clicks it, the application invokes the REST API.

```typescript
import { useState } from "react";
import type { Product } from "./Product";

function ProductFetcher() {

    const [products, setProducts] =useState<Product[]>([]);

    const [loading, setLoading] =   useState(false);

    const [error, setError] =  useState<string | null>(null);

    async function fetchProducts() {
        setLoading(true);
        setError(null);

        try {

            const response = await fetch("https://localhost:7001/api/products");

            if (!response.ok) {
                throw new Error(`HTTP Error: ${response.status}` );
            }

            const data: Product[] = await response.json();
            setProducts(data);

        }
        catch (err) {
            setError(err instanceof Error  ? err.message : "Unable to retrieve products");
        }
        finally {
            setLoading(false);
        }
    }

    return (
        <div>

            <h2>Product Fetcher</h2>
            <button onClick={fetchProducts} disabled={loading} > {loading ? "Fetching..." : "Fetch Products"} </button>

            {error && <p>{error}</p>}

            {
              products.map(product => (
                <p key={product.id}>
                    {product.name} - ₹{product.price}
                </p>
              ))
            }
        </div>
    );
}

export default ProductFetcher;
```

**Mentor's observation:** An API request triggered by a user action belongs in the event handler. An API request used to synchronize component data with an external system can belong in an effect.

## **7. Fetching multiple REST APIs**

Now consider a Student Management Portal. The dashboard needs:

- Student profile.
- Course information.
- Attendance information.

These are three independent API requests. We can execute them sequentially or concurrently.

### **Sequential execution**

```typescript
const studentResponse = await fetch("/api/students/101");

const student = await studentResponse.json();

const courseResponse = await fetch("/api/courses");

const courses = await courseResponse.json();

const attendanceResponse =await fetch("/api/attendance/101");

const attendance = await attendanceResponse.json();
```

Each request waits for the previous one.

### **Parallel execution using Promise.all()**

```typescript
const [ studentResponse, courseResponse, attendanceResponse] = await Promise.all([
    fetch("/api/students/101"),
    fetch("/api/courses"),
    fetch("/api/attendance/101")
]);
```

Then process the responses:

```typescript
if ( !studentResponse.ok || !courseResponse.ok || !attendanceResponse.ok) {
    throw new Error("One or more API requests failed");
}

const [ student,courses, attendance] = await Promise.all([
    studentResponse.json(),
    courseResponse.json(),
    attendanceResponse.json()]);
```

The advantage is that independent requests can be started together.

**Sequential vs parallel**

```plaintext
SEQUENTIAL
Student API  ──────>
                     Course API ──────>
                                        Attendance API ──────>

PARALLEL
Student API     ──────>
Course API      ──────>
Attendance API  ──────>
```

Illustrative timing: actual network and server response times vary.

Remember:

- `Promise.all()` rejects if one of its promises rejects.
- It preserves the input order of successful results.
- It does not automatically cancel other requests.
- For independent operations where individual failures should not block the others, consider `Promise.allSettled()`.

## **8. Combining data from multiple sources**

This is an important real-world development problem.

Suppose we have two APIs.

**API 1 – Users**

```json
[
  { "id": 1,"name": "Amit" },
  { "id": 2, "name": "Sneha"}
]
```

**API 2 – Posts**

```json
[
  { "id": 101,  "userId": 1,  "title": "Learning React" },
  { "id": 102,  "userId": 1,  "title": "Learning TypeScript"},
  { "id": 103,  "userId": 2,  "title": "Learning ASP.NET Core"}
]
```

Our requirement:

Display users along with their posts.

### **TypeScript models**

```typescript
interface User {
    id: number;
    name: string;
}

interface Post {
    id: number;
    userId: number;
    title: string;
}

interface UserWithPosts extends User {
    posts: Post[];
}
```

### **Combining the data**

```typescript
const users: User[] = await usersResponse.json();
const posts: Post[] = await postsResponse.json();

const combinedData: UserWithPosts[] =
    users.map(user => ({
        ...user,
        posts: posts.filter(
            post => post.userId === user.id
        )

    }));
```

### **Understand the logic**

```plaintext
Users
  |
  +-- Amit (ID: 1)
  |       |
  |       +-- Learning React
  |       +-- Learning TypeScript
  |
  +-- Sneha (ID: 2)
          |
          +-- Learning ASP.NET Core
```

The `map()` method creates a new collection. The `filter()` method finds the posts belonging to each user. The spread operator `...user` copies the existing user properties into the new object.

**Engineering observation:** For large datasets, repeatedly filtering all posts for every user can be expensive. A lookup map indexed by `userId` can make data combination more efficient.

## **9. Environment variables**

The uploaded notes introduce environment variables for API URLs. For a modern Vite + React + TypeScript project, use:

**.env**

```env
VITE_API_URL=https://localhost:7001/api
```

Access it using:

```typescript
const API_URL = import.meta.env.VITE_API_URL;
```

Important security rule:

Environment variables prefixed with `VITE_` are exposed to the browser bundle.

Therefore:

- API base URLs can be stored there.
- Public configuration can be stored there.
- Private API keys, database passwords and server secrets must never be placed there.

## **10. Recommended React project architecture**

As the application grows, avoid writing every API request directly inside components.

Separate the responsibilities.

```plaintext
src/
│
├── models/
│   ├── Product.ts
│   ├── User.ts
│   └── Post.ts
│
├── services/
│   ├── ProductService.ts
│   ├── UserService.ts
│   └── PostService.ts
│
├── components/
│   ├── ProductList.tsx
│   ├── UserList.tsx
│   └── UserPosts.tsx
│
├── App.tsx
└── main.tsx
```

The communication flow:

```plaintext
      ProductList.tsx
              |
              v
      ProductService.ts
              |
              v
          fetch()
              |
              v
      ASP.NET Core Web API
              |
              v
           Database
```

This structure connects directly to the SOLID principles we just studied:

- Components handle UI responsibilities.
- Services handle API communication.
- Models describe data contracts.
- Backend services handle business rules and persistence.

## **11. TAP Practical Assignment – Student Dashboard**

Hands-on lab

Build a Student Dashboard that retrieves data from three REST API endpoints.

| Endpoint          | Purpose                |
| ----------------- | ---------------------- |
| `/api/students`   | Student information    |
| `/api/courses`    | Course information     |
| `/api/attendance` | Attendance information |

**Requirements:**

1. Create TypeScript interfaces for Student, Course and Attendance.
2. Create three separate service modules.
3. Retrieve the three datasets using `Promise.all()`.
4. Display loading and error messages.
5. Combine student information with attendance and course data.
6. Display the dashboard using reusable React components.
7. Add a Refresh button to retrieve the latest data.
8. Handle an API failure gracefully.

### **Assessment checklist**

- Understand HTTP GET.
- Understand JSON responses.
- Use Fetch API.
- Use async/await.
- Use useEffect correctly.
- Handle loading and errors.
- Use Promise.all.
- Combine data using map and filter.
- Separate components and services.
- Test using browser developer tools.

## **12. Quick knowledge check**

**1. Which browser API can invoke a REST endpoint without installing an external library?**

Axios

Fetch API

React Router

TypeScript interface



**2. What does response.ok indicate?**

The response has a successful HTTP status

The JSON body is always valid

The server has stored the data

The request was sent in parallel



**3. Which method starts independent Promise-based operations and waits for all to fulfill?**

Promise.race()

Promise.reject()

Promise.all()

Promise.resolve()



**4. Where should an API request triggered by a button click normally be initiated?**

Inside the button event handler

Inside the TypeScript interface

Inside the CSS file

Inside the component's JSX expression



Check answers

## **Mentor's closing message**

Students,

A React application is not just a collection of components.

It is a system that communicates with external services, exchanges data, manages asynchronous operations and presents information to users.

Understand the complete journey:

**Component → Service → HTTP Request → REST API → Database → JSON Response → React State → UI**

Do not just learn how to call an API.

Learn how data travels through a software system.

> AI can generate a fetch statement. An engineer must understand the complete request-response architecture.

