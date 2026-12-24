# **TAP Session Notes – December 24, 2026**

## **Topic: Product Backend Structure and React State Management**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project Context:** React + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: Organizing an Application by Features**

As an application grows, writing all code inside `App.tsx` becomes difficult to maintain.

A better approach is to organize the application into meaningful folders and components.

For an Online Shopping Application, we can separate:

- Application routing
- Authentication
- Product catalog
- Product listing
- Product services
- Shared models and types

The objective is to make each part independently understandable, reusable, and testable.

### **2. Suggested React Project Structure**

```plaintext
TFL-React/
│
└── src/
    ├── components/
    │   ├── Login.tsx
    │   ├── Register.tsx
    │   └── ProductList.tsx
    │
    ├── pages/
    │   ├── Home.tsx
    │   └── Products.tsx
    │
    ├── services/
    │   ├── AuthService.ts
    │   └── ProductService.ts
    │
    ├── models/
    │   └── Product.ts
    │
    ├── App.tsx
    └── main.tsx
```

**Separation of responsibilities:**

| File or folder | Responsibility                                |
| -------------- | --------------------------------------------- |
| `App.tsx`      | Application structure and route configuration |
| `components/`  | Reusable UI components                        |
| `pages/`       | Page-level components                         |
| `services/`    | API communication and data operations         |
| `models/`      | TypeScript interfaces and data types          |
| `main.tsx`     | React application entry point                 |

### **3. Application Routing and Feature Components**

The application uses routes to navigate between different features.

Example `App.tsx`:

```typescript
import { BrowserRouter, Routes, Route } from "react-router-dom";

import Login from "./components/Login";
import Register from "./components/Register";
import ProductList from "./components/ProductList";

function App() {
    return (
        <BrowserRouter>
            <Routes>
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/products" element={<ProductList />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;
```

Each route points to a component responsible for a particular application feature.

### **4. Product Model: Defining the Data Structure**

Before fetching or inserting products, define what a Product looks like.

`models/Product.ts`

```typescript
export interface Product {
    id: number;
    name: string;
    price: number;
    description?: string;
}
```

This interface establishes the expected structure of product data in the React application.

It also helps TypeScript identify incorrect property names and data types during development.

### **5. ProductService: Separating Data Operations**

The ProductService encapsulates communication with the backend API.

`services/ProductService.ts`

```typescript
import type { Product } from "../models/Product";

const API_URL = "http://localhost:5124/api/products";

export const ProductService = {

    getProducts: async (): Promise<Product[]> => {

        const response = await fetch(API_URL);

        if (!response.ok) {
            throw new Error("Unable to fetch products");
        }

        return await response.json();
    },

    addProduct: async (product: Omit<Product, "id">): Promise<Product> => {

        const response = await fetch(API_URL, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(product)
        });

        if (!response.ok) {
            throw new Error("Unable to add product");
        }

        return await response.json();
    }
};
```

Two important operations are available:

| Function        | Responsibility                       |
| --------------- | ------------------------------------ |
| `getProducts()` | Fetch products from the API          |
| `addProduct()`  | Insert a new product through the API |

The component does not need to know the HTTP request details. It simply invokes the appropriate service function.

### **6. React State Management: Managing Product Collections**

Suppose the API returns three products.

```json
[
    { "id": 1, "name": "Laptop", "price": 55000 },
    { "id": 2, "name": "Mobile", "price": 25000 },
    { "id": 3, "name": "Keyboard", "price": 1500 }
]
```

React needs a place to maintain this collection.

That is the responsibility of `useState()`.

```typescript
const [products, setProducts] = useState<Product[]>([]);
```

Here:

- `products` contains the current product collection.
- `setProducts` updates that collection.
- Initially, the collection is empty.

When the API returns products, update the state:

```typescript
ProductService.getProducts()
    .then(data => {
        setProducts(data);
    });
```

React detects the state update and re-renders the component.

**Important concept:** Do not directly modify the existing state array using `push()`. Create a new array and update state using the setter function.

### **7. Displaying Products Using the Array map() Function**

The JavaScript `map()` function transforms each array element into a corresponding React element.

Example:

```typescript
{products.map(product => (
    <p key={product.id}>
        {product.name} - ₹{product.price}
    </p>
))}
```

If the collection contains three products, React creates three paragraph elements.

If it contains five products, React creates five paragraph elements.

The number of rendered product elements depends on the number of items in the array.

## **Dynamic Product Rendering**

**Input collection**

# **3**

Products

**Rendered output**

# **3**

Paragraph elements

**Browser output**

Laptop – ₹55000

Mobile – ₹25000

Keyboard – ₹1500

One array element produces one rendered product row.

### **8. Handling Empty Product Collections**

What happens when the API returns an empty array?

The application should display a meaningful message rather than an empty screen.

```typescript
<div>
    <h2>Product Catalog</h2>

    {products.length === 0 ? (
        <p>No products available.</p>
    ) : (
        products.map(product => (
            <p key={product.id}>
                {product.name} - ₹{product.price}
            </p>
        ))
    )}
</div>
```

Here we use:

- `products.length` to determine the number of available elements.
- Conditional rendering to display an appropriate message.
- `map()` to render each product dynamically.

### **9. Complete ProductList Component**

Let's combine state management, service invocation, and dynamic rendering.

`components/ProductList.tsx`

```typescript
import { useEffect, useState } from "react";

import { ProductService } from "../services/ProductService";
import type { Product } from "../models/Product";

function ProductList() {

    const [products, setProducts] = useState<Product[]>([]);
    const [error, setError] = useState("");

    useEffect(() => {

        ProductService.getProducts()
            .then(data => {
                setProducts(data);
            })
            .catch(() => {
                setError("Unable to load products");
            });

    }, []);

    return (
        <div>
            <h2>Product Catalog</h2>

            {error && <p>{error}</p>}

            <p>Total Products: {products.length}</p>

            {products.length === 0 && !error ? (
                <p>No products available.</p>
            ) : (
                products.map(product => (
                    <p key={product.id}>
                        {product.name} - ₹{product.price}
                    </p>
                ))
            )}
        </div>
    );
}

export default ProductList;
```

### **10. Understanding the Complete Data Flow**

## **React Product Management Flow**

**ProductList Component**

User interface

**React Hooks**

useEffect() and useState()

**ProductService**

getProducts() / addProduct()

HTTP GET / POST

**ASP.NET Core Products API**

Database operations

**Response and rendering**

API JSON → setProducts() → React re-render → map() → Product elements

### **11. Practical Assignment**

**Problem Statement: Build a Dynamic Product Catalog in React.**

Requirements:

1. Create a Product interface.
2. Create a ProductService.
3. Implement `getProducts()` using Fetch API.
4. Implement `addProduct()` using POST.
5. Maintain product data using `useState()`.
6. Fetch products using `useEffect()`.
7. Display products using `map()`.
8. Display the total number of products using `.length`.
9. Display a message when the product collection is empty.
10. Add a product and refresh the displayed collection.

**Challenge:** After inserting a product successfully, update the React collection without refreshing the browser.

Hint:

```typescript
setProducts(previousProducts => [
    ...previousProducts,
    newProduct
]);
```

### **12. Learning Outcomes**

Students should be able to:

- Organize React applications using feature-oriented folders.
- Understand routes, components, models, and services.
- Define TypeScript interfaces for product data.
- Separate API communication from UI rendering.
- Use `useState()` to manage collections.
- Use `useEffect()` to fetch external data.
- Understand JavaScript `map()` and `.length`.
- Render dynamic elements based on collection size.
- Handle empty collections using conditional rendering.
- Update React state after inserting new data.

### **Mentor's Takeaway**

Consider a Product Catalog as a collection of objects.

The backend provides the collection. The ProductService transports the data. React state maintains the current collection. The `map()` function transforms every product into a UI element.

This is the important connection between JavaScript fundamentals and React development.

**An array is data. State makes that data reactive. map() converts data into UI.**

Understand these three ideas, and dynamic React applications become much easier to build.