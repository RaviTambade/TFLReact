# **TAP Session Notes – December 24, 2026**

## **Topic: React Services and Separation of Concerns**

**Mentor:** Ravi Tambade – Transflower

### **1. Understanding Separation of Concerns**

Ravi Sir explained an important software engineering principle: **Separation of Concerns (SoC)**.

The idea is to divide an application into independent responsibilities rather than putting all application logic inside a single component.

In React applications:

- Components are responsible for UI rendering.
- Services are responsible for communicating with external systems.
- LocalStorage services manage browser-side persistence.
- Hooks manage component state and lifecycle-related operations.
- Event handlers respond to user interactions.

**Core idea:**

A React component should focus on what to display, while services should focus on where and how to obtain data.

### **2. Understanding React Application Architecture**

Consider an Online Shopping Application.

```plaintext
              REACT APPLICATION
                      |
                      v
                APP COMPONENT
                      |
          +-----------+-----------+
          |                       |
          v                       v
     LOGIN COMPONENT       PRODUCTS COMPONENT
                                  |
                                  v
                            useEffect()
                                  |
                                  v
                           PRODUCT SERVICE
                                  |
                    +-------------+-------------+
                    |                           |
                    v                           v
               WEB API                    LOCAL STORAGE
                    |                           |
                    v                           v
              ASP.NET CORE                 BROWSER STORAGE
                    |
                    v
                 MYSQL
```

The architecture separates UI rendering from data management.

### **3. Understanding Component Responsibilities**

A React component manages:

1. User interface rendering.
2. Component state.
3. User interactions.
4. Invoking service methods.
5. Updating the UI when data changes.

Example:

**ProductsList.tsx**

```typescript
import { useEffect, useState } from "react";
import ProductService from "../services/ProductService";

function ProductsList() {

    const [products, setProducts] = useState([]);

    useEffect(() => {

        ProductService.getProducts()
            .then(data => {
                setProducts(data);
            });

    }, []);

    return (
        <div>
            <h2>Products</h2>

            {products.map(product => (
                <p key={product.id}>
                    {product.name}
                </p>
            ))}
        </div>
    );
}

export default ProductsList;
```

Notice that the component does not directly implement HTTP communication.

It delegates that responsibility to ProductService.

### **4. Understanding Services in React**

A service is a separate JavaScript or TypeScript module that encapsulates reusable application operations.

For example:

- ProductService
- AuthService
- CartService
- UserService
- StorageService

**ProductService.ts**

```typescript
const API_URL = "http://localhost:5124/products";

class ProductService {

    static getProducts() {
        return fetch(API_URL)
            .then(response => {
                if (!response.ok) {
                    throw new Error("Unable to fetch products");
                }

                return response.json();
            });
    }

    static addProduct(product: any) {
        return fetch(API_URL, {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify(product)
        });
    }
}

export default ProductService;
```

Advantages:

- Reusability
- Maintainability
- Reduced code duplication
- Independent testing
- Clear separation of responsibilities

### **5. Understanding LocalStorage Services**

Ravi Sir also discussed browser LocalStorage as another source of application data.

LocalStorage allows an application to persist data inside the browser.

For example, we can store shopping cart information without making a backend API request every time.

**StorageService.ts**

```typescript
class StorageService {

    static save(key: string, data: any) {
        localStorage.setItem(
            key,
            JSON.stringify(data)
        );
    }

    static get(key: string) {

        const data = localStorage.getItem(key);

        return data ? JSON.parse(data) : null;
    }

    static remove(key: string) {
        localStorage.removeItem(key);
    }
}

export default StorageService;
```

Example usage:

```typescript
StorageService.save("cart", products);

const cart = StorageService.get("cart");
```

### **6. Understanding React Hooks and Data Flow**

The discussion highlighted the importance of React hooks, particularly:

- `useState()`
- `useEffect()`

**useState()**

Used to maintain component state.

```typescript
const [products, setProducts] = useState([]);
```

When the state changes, React schedules the component to render again.

**useEffect()**

Used to synchronize a component with external systems, such as fetching data from an API.

```typescript
useEffect(() => {

    ProductService.getProducts()
        .then(data => setProducts(data));

}, []);
```

The empty dependency array means this effect runs after the initial render, rather than after every render.

### **7. Understanding the Complete Data Flow**

Consider a customer opening the Products page.

```plaintext
       USER OPENS PRODUCTS PAGE
                  |
                  v
          ProductsList.tsx
                  |
                  v
             useEffect()
                  |
                  v
          ProductService
                  |
                  v
             fetch()
                  |
                  v
          ASP.NET CORE API
                  |
                  v
             MYSQL DB
                  |
                  v
          JSON RESPONSE
                  |
                  v
          ProductService
                  |
                  v
             setProducts()
                  |
                  v
          REACT STATE UPDATE
                  |
                  v
          COMPONENT RE-RENDERS
                  |
                  v
           PRODUCTS DISPLAYED
```

This demonstrates how data travels through different application layers.

### **8. Comparing Responsibilities**

| Responsibility           | React Component | Service           |
| ------------------------ | --------------- | ----------------- |
| Render HTML/UI           | Yes             | No                |
| Handle button clicks     | Yes             | No                |
| Maintain component state | Yes             | No                |
| Call REST API            | Delegates       | Yes               |
| Read LocalStorage        | Delegates       | Yes               |
| Reusable data operations | No              | Yes               |
| Display error messages   | Yes             | Can return errors |

### **9. Practical Assignment**

**Problem Statement: Build a React Product Management Application**

Create an application with the following structure:

```plaintext
src/
 |
 +-- components/
 |      |
 |      +-- ProductsList.tsx
 |      +-- ProductDetails.tsx
 |      +-- AddProduct.tsx
 |
 +-- services/
 |      |
 |      +-- ProductService.ts
 |      +-- StorageService.ts
 |
 +-- App.tsx
 +-- main.tsx
```

**Requirements:**

1. Fetch products from an ASP.NET Core Web API.
2. Display products using the React `map()` function.
3. Store selected products in LocalStorage.
4. Retrieve cart data from LocalStorage.
5. Implement Add to Cart functionality.
6. Use `useState()` to manage product and cart state.
7. Use `useEffect()` to load products.
8. Keep API communication inside services.

### **10. Key Learning Outcomes**

By the end of this session, students should understand:

1. What Separation of Concerns means.
2. Why UI components should not contain all application logic.
3. How to create reusable service classes.
4. How React components communicate with services.
5. How to fetch REST API data through services.
6. How LocalStorage supports browser-side persistence.
7. How `useState()` manages application state.
8. How `useEffect()` handles synchronization with external systems.
9. How state changes trigger UI updates.

### **11. Mentor's Takeaway**

> A component should not become a dumping ground for every piece of application logic.

Think like a software engineer.

When you develop an application, identify different responsibilities:

- Who renders the data?
- Who fetches the data?
- Who stores the data?
- Who manages the state?
- Who responds to user interactions?

Give each responsibility a clear place in your architecture.

**Remember: Components manage presentation. Services manage communication. Hooks manage React state and synchronization.**

That is how we move from writing React code to designing maintainable React applications.

**Next learning milestone:** Build a React Shopping Cart application using Components + Services + Hooks + LocalStorage + ASP.NET Core Web API.