# **TAP Session Notes – December 24, 2026**

## **Topic: Frontend Routing and Component Structure in React**

**Mentor:** Ravi Tambade – Transflower

### **1. Understanding Frontend Architecture**

Ravi Sir explained how to translate product backlog user stories into frontend application components.

The discussion focused on designing a React Single Page Application (SPA), organizing component files, and mapping application URLs to corresponding React components using routing.

The objective is to understand how a business requirement becomes a navigable frontend application.

### **2. Understanding React Application Structure**

A typical React application contains the following files and folders:

```plaintext
OnlineShopping/
       |
       +-- public/
       |     |
       |     +-- index.html
       |
       +-- src/
             |
             +-- main.tsx
             |
             +-- App.tsx
             |
             +-- routes/
             |     |
             |     +-- AppRoutes.tsx
             |
             +-- components/
             |     |
             |     +-- Login.tsx
             |     +-- Register.tsx
             |     +-- Counter.tsx
             |     +-- ProductsList.tsx
             |
             +-- services/
                   |
                   +-- AuthService.ts
                   +-- ProductService.ts
```

**Responsibilities:**

| File             | Responsibility                |
| ---------------- | ----------------------------- |
| index.html       | Root HTML document            |
| main.tsx         | React application entry point |
| App.tsx          | Root application component    |
| AppRoutes.tsx    | Defines application routes    |
| Login.tsx        | Login screen                  |
| Register.tsx     | Registration screen           |
| Counter.tsx      | Counter demonstration         |
| ProductsList.tsx | Displays product catalog      |
| Services         | Communicate with backend APIs |

### **3. Understanding Single Page Applications (SPA)**

A Single Page Application loads the main HTML document once and dynamically changes the displayed components based on navigation.

For example:

```plaintext
       Browser
          |
          v
      index.html
          |
          v
       main.tsx
          |
          v
        App.tsx
          |
          v
       AppRoutes
          |
     +----+-----+---------+
     |          |         |
     v          v         v
   /login    /register  /products
     |          |         |
     v          v         v
   Login     Register  ProductsList
  Component  Component  Component
```

The browser URL changes, but the application does not need to reload the entire HTML document for every navigation.

### **4. Understanding React Routing**

React Router helps us associate URL paths with React components.

Example:

| URL         | React Component  |
| ----------- | ---------------- |
| `/login`    | Login.tsx        |
| `/register` | Register.tsx     |
| `/counter`  | Counter.tsx      |
| `/products` | ProductsList.tsx |

**Installing React Router:**

```bash
npm install react-router-dom
```

### **5. Defining Routes in React**

Create an `AppRoutes.tsx` file.

```typescript
import { BrowserRouter, Routes, Route } from "react-router-dom";

import Login from "../components/Login";
import Register from "../components/Register";
import Counter from "../components/Counter";
import ProductsList from "../components/ProductsList";

function AppRoutes() {
    return (
        <BrowserRouter>
            <Routes>

                <Route path="/login" element={<Login />} />

                <Route path="/register" element={<Register />} />

                <Route path="/counter" element={<Counter />} />

                <Route path="/products" element={<ProductsList />} />

            </Routes>
        </BrowserRouter>
    );
}

export default AppRoutes;
```

### **6. Understanding App.tsx**

The root application component brings the routing configuration into the React application.

```typescript
import AppRoutes from "./routes/AppRoutes";

function App() {
    return (
        <div>
            <h1>Online Shopping Application</h1>

            <AppRoutes />
        </div>
    );
}

export default App;
```

### **7. Understanding Component-Based Development**

Each frontend screen is developed as an independent React component.

For example:

**Login.tsx**

```typescript
function Login() {
    return (
        <div>
            <h2>User Login</h2>

            <input placeholder="Username" />

            <input
                type="password"
                placeholder="Password"
            />

            <button>Login</button>
        </div>
    );
}

export default Login;
```

**ProductsList.tsx**

```typescript
function ProductsList() {
    return (
        <div>
            <h2>Products</h2>

            <p>Laptop</p>
            <p>Mobile</p>
            <p>Keyboard</p>
        </div>
    );
}

export default ProductsList;
```

The advantage is that components can be independently developed, tested, maintained, and reused.

### **8. Mapping User Stories to Frontend Components**

Consider the Online Shopping Application.

| User Story                         | Frontend Component | Backend API          |
| ---------------------------------- | ------------------ | -------------------- |
| User wants to log in               | Login.tsx          | POST /api/auth/login |
| User wants to register             | Register.tsx       | POST /api/users      |
| User wants to view products        | ProductsList.tsx   | GET /api/products    |
| User wants to view product details | ProductDetails.tsx | GET /api/products/   |
| User wants to add products to cart | ShoppingCart.tsx   | POST /api/cart       |

This mapping helps frontend and backend squads work independently.

### **9. Practical Assignment**

**Problem Statement: Develop an Online Shopping React SPA**

Create a React application with the following routes:

1. `/login` – User login screen.
2. `/register` – User registration screen.
3. `/counter` – Counter application.
4. `/products` – Product listing screen.
5. `/products/:id` – Product details screen.

Requirements:

- Create separate component files.
- Configure React Router.
- Navigate between components.
- Use reusable components wherever possible.
- Later integrate components with ASP.NET Core Web APIs.

### **10. Key Learning Outcomes**

Students should understand:

1. How to decompose user stories into frontend components.
2. The purpose of `index.html` and `main.tsx`.
3. The role of `App.tsx`.
4. Why routing is required in SPA applications.
5. How URL paths map to React components.
6. How to organize React source files.
7. How frontend and backend squads coordinate through API contracts.

### **11. Mentor's Takeaway**

> A URL represents a navigation request. A route maps that request to a component. A component represents a part of the application's user experience.

Think like a software architect:

- Business requirements become user stories.
- User stories become frontend screens.
- Screens become React components.
- Routes connect those components.
- Services connect components to backend APIs.

**Remember: Don't build one giant React component. Decompose the application into smaller components, define routes, and establish clear responsibilities.**

**Next milestone:** Build a complete React Online Shopping SPA with Login, Registration, Products, Product Details, Shopping Cart, and navigation using React Router.