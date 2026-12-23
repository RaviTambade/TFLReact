# **Transflower TAP – React Routing Classroom Notes**

23 December 2026 | React + TypeScript | Application Navigation

**Session theme: From Single Component to Multi-Screen React Application**

## **1. What is React Routing?**

Imagine developing an e-commerce application.

The application contains different screens:

- Login
- Register
- Product Catalog
- Product Details
- Edit Product
- Shopping Cart
- Customer Profile

Should we write all these screens inside one component?

No!

We need a mechanism to navigate between different screens based on user actions.

This mechanism is called **UI Routing**.

React Router allows us to associate URLs with React components and render the appropriate component when the URL changes.

### **Real-world analogy**

Think about a shopping mall.

- Each shop has its own location.
- Customers decide which shop to visit.
- Navigation signs guide customers.
- Customers can move from one shop to another.

Similarly:

| Shopping mall     | React application   |
| ----------------- | ------------------- |
| Shop              | Component           |
| Shop location     | URL path            |
| Navigation sign   | Link                |
| Mall directory    | Route configuration |
| Customer movement | Navigation          |

## **2. Why do we need React Routing?**

Traditional HTML navigation uses anchor tags.

```html
<a href="/products">Products</a>
<a href="/login">Login</a>
```

Clicking an anchor normally causes the browser to navigate to another document, potentially reloading the page.

In a Single Page Application (SPA), we generally want to change the displayed component without a full page reload.

React Router provides this capability.

**Important distinction:**

- HTML anchor navigation generally performs document navigation.
- React Router's `Link` performs client-side navigation.
- The browser URL changes while React renders the corresponding route.

## **3. Install React Router**

For a React TypeScript application created using Vite:

```bash
npm create vite@latest MyReactApp -- --template react-ts

cd MyReactApp

npm install

npm install react-router-dom

npm run dev
```

The dependency is added to `package.json`.

```json
{
  "dependencies": {
    "react-router-dom": "^7"
  }
}
```

The exact version installed will depend on the current package version.

## **4. Understand the basic routing architecture**

React Router provides important building blocks.

| Component     | Responsibility                            |
| ------------- | ----------------------------------------- |
| BrowserRouter | Provides browser-based routing context    |
| Routes        | Contains route definitions                |
| Route         | Maps a URL path to a component            |
| Link          | Navigates to another route                |
| NavLink       | Navigation link with active-state support |
| Navigate      | Performs declarative navigation           |
| Outlet        | Displays a matched nested child route     |
| useNavigate   | Navigates programmatically                |
| useParams     | Reads URL parameters                      |

## **5. Create simple React components**

Create the following files inside `src/components`.

**Login.tsx**

```typescript
function Login() {
    return (
        <div>
            <h2>Login Page</h2>
            <p>Welcome to Transflower Retail Store</p>
        </div>
    );
}

export default Login;
```

**Register.tsx**

```typescript
function Register() {
    return (
        <div>
            <h2>Register Page</h2>
            <p>Create your account</p>
        </div>
    );
}

export default Register;
```

**Counter.tsx**

```typescript
import { useState } from "react";

function Counter() {

    const [count, setCount] = useState(0);

    return (
        <div>
            <h2>Counter Component</h2>

            <h3>{count}</h3>

            <button onClick={() => setCount(count + 1)}>
                Increment
            </button>
        </div>
    );
}

export default Counter;
```

## **6. Configure routing using App.tsx**

This is the central place where we define our application's navigation.

```typescript

import { BrowserRouter, Routes, Route, Link, Navigate } from "react-router-dom";

import Login from "./components/Login";
import Register from "./components/Register";
import Counter from "./components/Counter";

function App() {

    return (
        <BrowserRouter>
            <h1>Transflower Retail Store</h1>
            <nav>
                <Link to="/login">Login</Link> |
                <Link to="/register">Register</Link> |
                <Link to="/counter">Counter</Link>
            </nav>
            <hr />

            <Routes>
                <Route path="/" element={<Navigate to="/login" replace />} />
                <Route path="/login" element={<Login />} />
                <Route path="/register" element={<Register />} />
                <Route path="/counter" element={<Counter />} />
            </Routes>
        </BrowserRouter>
    );
}

export default App;

```

### **Understand the execution**

When the user visits:

`http://localhost:5173/login`

React Router matches `/login` and renders the `Login` component.

When the user clicks Register:

`http://localhost:5173/register`

React Router renders the `Register` component. The browser does not need to reload the entire application.

## **7. Understand Link and NavLink**

Both are used for navigation.

### **Link component**

```typescript
<Link to="/products">Products</Link>
```

It navigates to the specified route without a full browser page reload.

### **NavLink component**

```typescript
<NavLink to="/products">
    Products
</NavLink>
```

It additionally provides an active state when its route matches the current URL. Example:

```typescript
<NavLink
    to="/products"
    className={({ isActive }) =>
        isActive ? "active" : ""
    }
>
    Products
</NavLink>
```

**Classroom discussion:** What is the difference between `<a>` and `<Link>`?

- `<a>` performs normal browser navigation.
- `<Link>` performs React Router client-side navigation.

## **8. Navigate component**

Sometimes we want to redirect users automatically. Example: When users visit the root URL, redirect them to Login.

```typescript
import { Navigate } from "react-router-dom";

<Route path="/" element={<Navigate to="/login" replace />} />
```

Understand the `replace` property.

- Without `replace`: navigation normally adds a new browser history entry.
- With `replace`: the current browser history entry is replaced.

It does not replace a React component or data object.

### **Practical use cases**

- Redirect root URL to Login.
- Redirect unauthorized users.
- Redirect after successful login.
- Redirect unknown routes to a fallback page.

## **9. Nested Routing**

Now let's consider an e-commerce application.

The Product section has multiple screens:

- Product List
- Product Details
- Edit Product
- Add Product

Instead of treating every screen as completely independent, we can organize related screens under a common parent route.

This is called **Nested Routing**.

### **Route structure**

```plaintext
/
|
+-- login
|
+-- register
|
+-- products
     |
     +-- /              Product List
     |
     +-- /:id           Product Details
     |
     +-- /:id/edit      Edit Product
     |
     +-- /new           Add Product
|
+-- cart
|
+-- counter
```

### **Step 1: Create Product components**

**Products.tsx**

```typescript
import { Link, Outlet } from "react-router-dom";

function Products() {

    return (
        <div>
            <h2>Product Management</h2>

            <nav>
                <Link to="/products">Product List</Link>
                {" | "}
                <Link to="/products/new">Add Product</Link>
            </nav>

            <hr />
            <Outlet />
        </div>
    );
}

export default Products;
```

The important concept here is `Outlet`.

`Outlet` is the placeholder where the matched child route component will be rendered.

**ProductList.tsx**

```typescript
import { Link } from "react-router-dom";

function ProductList() {

    const products = [
        { id: 1, name: "Rose", price: 20 },
        { id: 2, name: "Gerbera", price: 30 },
        { id: 3, name: "Jasmine", price: 15 }
    ];

    return (
        <div>
            <h3>Product List</h3>

            {products.map(product => (
                <div key={product.id}>
                    <p> {product.name} - ₹{product.price}</p>
                    <Link to={`/products/${product.id}`}>View Details</Link>
                    {" | "}
                    <Link to={`/products/${product.id}/edit`}>Edit</Link>
                </div>
            ))}
        </div>
    );
}

export default ProductList;
```

### **Step 2: Define nested routes**

```typescript
<Routes>

    <Route path="/products" element={<Products />}>
        <Route index element={<ProductList />} />
        <Route path="new" element={<AddProduct />} />
        <Route path=":id" element={<ProductDetails />} />
        <Route path=":id/edit" element={<EditProduct />} />
    </Route>

</Routes>
```

Notice something important:

```typescript
<Route path=":id/edit" />
```

We are using a relative path inside the parent route. We do not write `/products/:id/edit` again.

### **How does nested routing work?**

When the user visits:

`/products/2/edit`

React Router:

1. Matches the parent `/products` route.
2. Renders the `Products` component.
3. Matches the child `:id/edit` route.
4. Renders `EditProduct` inside the parent's `Outlet`.

**Nested component rendering**

**Products Component**

Parent route

Outlet

**EditProduct Component**

Child route: :id/edit

## **10. URL Parameters – useParams()**

How can we identify which product the customer wants to view?

For example:

```plaintext
/products/1
/products/2
/products/3
```

The product ID is changing dynamically.

We use URL parameters.

**ProductDetails.tsx**

```typescript
import { useParams } from "react-router-dom";

function ProductDetails() {
    const { id } = useParams();

    return (
        <div>
            <h2>Product Details</h2>

            <p>Selected Product ID: {id}</p>
        </div>
    );
}

export default ProductDetails;
```

The route configuration:

```typescript
<Route path=":id" element={<ProductDetails />} />
```

If the URL is `/products/23`, then:

```typescript
const { id } = useParams();
```

The value of `id` will be `"23"`.

Remember: URL parameters are strings. Convert them into numbers when required.

```typescript
const productId = Number(id);
```

### **Find a matching product**

```typescript
const products = [
    { id: 1, name: "Rose", price: 20 },
    { id: 2, name: "Gerbera", price: 30 },
    { id: 3, name: "Jasmine", price: 15 }
];

const product = products.find(
    item => item.id === Number(id)
);

if (!product) {
    return <h2>Product not found</h2>;
}
```

`find()` returns the matching object or `undefined` if no matching product exists.

## **11. Programmatic Navigation – useNavigate()**

Sometimes navigation should happen because of a business event rather than a link click.

Example: After successful login, redirect the user to the dashboard.

```typescript
import { useNavigate } from "react-router-dom";

function Login() {

    const navigate = useNavigate();

    function handleLogin() {
        // Perform login validation here
        navigate("/dashboard");
    }

    return (
        <div>
            <h2>Login</h2>
            <button onClick={handleLogin}>
                Login
            </button>
        </div>
    );
}

export default Login;
```

We can also replace the current history entry:

```typescript
navigate("/dashboard", { replace: true });
```

Difference:

| Navigation  | Purpose                           |
| ----------- | --------------------------------- |
| Link        | Navigation through UI link        |
| NavLink     | Navigation with active state      |
| Navigate    | Declarative redirection           |
| useNavigate | Navigation from application logic |

## **12. Application folder structure**

As the application grows, organize components by business feature.

```plaintext
src/
|
+-- components/
|    |
|    +-- Login.tsx
|    +-- Register.tsx
|    +-- Counter.tsx
|
+-- features/
|    |
|    +-- products/
|    |    +-- Products.tsx
|    |    +-- ProductList.tsx
|    |    +-- ProductDetails.tsx
|    |    +-- EditProduct.tsx
|    |    +-- AddProduct.tsx
|    |
|    +-- cart/
|    |    +-- Cart.tsx
|    |
|    +-- customers/
|         +-- CustomerProfile.tsx
|
+-- routes/
|    +-- AppRoutes.tsx
|
+-- services/
|
+-- entities/
|
+-- App.tsx
|
+-- main.tsx
```

The objective is to keep related functionality together and make the application easier to maintain.

## **13. Understanding main.tsx and App.tsx**

Students often get confused about where `BrowserRouter` should be configured.

A clean approach is to configure it once in `main.tsx`.

**main.tsx**

```typescript
import React from "react";
import ReactDOM from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import App from "./App";

ReactDOM.createRoot(
    document.getElementById("root")!
).render(
    <BrowserRouter>
        <App />
    </BrowserRouter>
);
```

**App.tsx**

```typescript
import { Routes, Route, Navigate } from "react-router-dom";

import Login from "./components/Login";
import Register from "./components/Register";
import Counter from "./components/Counter";
import Products from "./features/products/Products";
import ProductList from "./features/products/ProductList";
import ProductDetails from "./features/products/ProductDetails";
import EditProduct from "./features/products/EditProduct";
import AddProduct from "./features/products/AddProduct";

function App() {
    return (
        <Routes>
            <Route path="/" element={<Navigate to="/login" replace />} />
            <Route path="/login" element={<Login />} />
            <Route path="/register" element={<Register />} />
            <Route path="/counter" element={<Counter />} />
            <Route path="/products" element={<Products />}>
                <Route index element={<ProductList />} />
                <Route path="new" element={<AddProduct />} />
                <Route path=":id" element={<ProductDetails />} />
                <Route path=":id/edit" element={<EditProduct />} />
            </Route>
        </Routes>
    );
}

export default App;
```

The individual component files must be created with their respective default exports.

## **14. Important routing mistakes to avoid**

| Mistake                                  | Correct approach                       |
| ---------------------------------------- | -------------------------------------- |
| Using `href` for SPA navigation          | Use `Link`                             |
| Forgetting BrowserRouter                 | Configure router once                  |
| Forgetting Outlet                        | Add Outlet in parent for nested routes |
| Using absolute child paths unnecessarily | Use relative child paths               |
| Comparing string ID with numeric ID      | Convert using `Number()`               |
| Rendering duplicate routes               | Organize route configuration           |
| Forgetting fallback route                | Add a `*` route                        |

For unknown URLs:

```typescript
<Route
    path="*"
    element={<h2>404 - Page Not Found</h2>}
/>
```

## **15. Practical classroom assignment – Transflower Retail Store**


**Problem statement**

Build a simple e-commerce frontend using React and TypeScript.

Functional requirements:

| Module          | Routes                |
| --------------- | --------------------- |
| Authentication  | `/login`, `/register` |
| Products        | `/products`           |
| Product Details | `/products/:id`       |
| Edit Product    | `/products/:id/edit`  |
| Add Product     | `/products/new`       |
| Shopping Cart   | `/cart`               |
| Customer        | `/customer/profile`   |

**Student implementation checklist**

- Install React Router.
- Create Login and Register components.
- Configure BrowserRouter.
- Create Routes and Route definitions.
- Implement Link and NavLink.
- Implement Navigate and replace.
- Create nested product routes.
- Implement Outlet.
- Read product ID using useParams.
- Implement programmatic navigation using useNavigate.
- Handle invalid URLs.
- Test browser Back and Forward navigation.

## **16. Knowledge assessment**

**React Routing – Mini Test**

0/5 answered

**1. Which component provides browser-based routing context?**

Route

BrowserRouter

Outlet

Link

**2. Which component renders nested child routes?**

Navigate

Link

Outlet

Routes

**3. Which hook reads URL parameters?**

useState

useEffect

useNavigate

useParams

**4. What does Navigate with replace do?**

Deletes a component

Replaces the current history entry

Reloads the page

Deletes the URL

**5. Which method is useful for navigation after successful login?**

useParams

useNavigate

useState

useEffect

Submit answers

## **17. Mentor's concluding thoughts**

Today's important transition is from writing independent React components to building a navigable application.

Think about three levels of learning:

1. **Component thinking:** How do I build Login, Product and Cart components?
2. **Navigation thinking:** How do I connect these components through routes?
3. **Architecture thinking:** How do I organize features, services, entities and routing?

> A component represents a screen. A route represents an address. A router connects the address to the screen.

**Next logical session:** React Routing + Local Storage + Product Service + CRUD operations + REST API integration.

