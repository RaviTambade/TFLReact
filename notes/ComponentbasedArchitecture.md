# **Transflower Learning Session**

## **React Application Architecture – Components, Services, Routing and State Management**

TAP | NEXT STEP IN THE REACT LEARNING JOURNEY

**By Ravi Tambade – Chief Mentor, Transflower Learning**


## **1. Mentor's Opening: From Writing Components to Designing Applications**

I enter the classroom and ask students:

"Yesterday, we created a React application. We created components, applied CSS, tested and discussed deployment.

But let me ask you something.

**Can you build an application containing 50 components, 20 screens and 10 REST API endpoints?**

Students may say yes.

Then I ask:

"Where will you put your code? How will components communicate? Where will API calls happen? Who manages application data?"

This is where application architecture begins.

> Writing code is a programming activity. Organizing code to solve a business problem is software engineering.

## **2. Understanding the Application Architecture**

Let's consider our Transflower Retail Store.

We want to build:

- Product Catalog
- Product Details
- Shopping Cart
- Customer Login
- Order Management

Instead of writing everything inside App.tsx, we divide responsibilities.

## **React Application Architecture**

**React Application (App.tsx)**

Application composition

**Components**

Header, Footer, ProductCard, Cart

**Routing**

Home, Products, Details, Cart

**State Management**

useState, Context, useReducer

**Services**

ProductService, AuthService, CartService

**HTTP / Fetch API**

Communication boundary

**ASP.NET Core REST API**

Backend business capabilities

**Database**

## **3. Phase 1 – Component Architecture**

I tell students:

> A component should have a clear responsibility.

For example:

```plaintext
src/
 |
 +-- components/
 |     |
 |     +-- Header.tsx
 |     +-- Footer.tsx
 |     +-- ProductCard.tsx
 |     +-- ProductList.tsx
 |
 +-- pages/
 |     |
 |     +-- Home.tsx
 |     +-- Products.tsx
 |     +-- ProductDetails.tsx
 |     +-- Cart.tsx
 |
 +-- services/
 |
 +-- App.tsx
 +-- main.tsx
```

Let's build a ProductCard.

**ProductCard.tsx**

```typescript
interface Product {
    id: number;
    name: string;
    price: number;
}

interface Props {
    product: Product;
}

function ProductCard({ product }: Props) {

    return (
        <div>
            <h3>{product.name}</h3>
            <p>Price: ₹{product.price}</p>
        </div>
    );
}

export default ProductCard;
```

**ProductList.tsx**

```typescript
import ProductCard from './ProductCard';

function ProductList() {

    const products = [
        { id: 1, name: "Laptop", price: 55000 },
        { id: 2, name: "Mobile", price: 25000 },
        { id: 3, name: "Keyboard", price: 1500 }
    ];

    return (
        <div>
            {products.map(product => (
                <ProductCard
                    key={product.id}
                    product={product}
                />
            ))}
        </div>
    );
}

export default ProductList;
```

**Classroom discussion:**

Why did we create ProductCard separately?

Because the same component can be reused in different screens.

## **4. Phase 2 – Routing Architecture**

Now I ask:

"How can a user move from Product List to Product Details?"

We introduce React Router.

Install:

```bash
npm install react-router-dom
```

**App.tsx**

```typescript
import {
    BrowserRouter,
    Routes,
    Route
} from 'react-router-dom';

import Home from './pages/Home';
import Products from './pages/Products';
import ProductDetails from './pages/ProductDetails';
import Cart from './pages/Cart';

function App() {

    return (
        <BrowserRouter>

            <Routes>

                <Route path="/" element={<Home />} />

                <Route
                    path="/products"
                    element={<Products />}
                />

                <Route
                    path="/products/:id"
                    element={<ProductDetails />}
                />

                <Route
                    path="/cart"
                    element={<Cart />}
                />

            </Routes>

        </BrowserRouter>
    );
}

export default App;
```

The route map:

```plaintext
Browser URL
    |
    v
React Router
    |
    +---- /products
    |          |
    |          v
    |      Products.tsx
    |
    +---- /products/101
    |          |
    |          v
    |     ProductDetails.tsx
    |
    +---- /cart
               |
               v
             Cart.tsx
```

**Mentor insight:**

URL is not just an address. It represents the navigation state of an application.

## **5. Phase 3 – Understanding Services**

Now I ask:

"Should every component contain Fetch API code?"

Students usually say no.

Exactly.

We introduce the Service Layer.

A service is responsible for communication with external systems and encapsulating reusable application operations.

**services/ProductService.ts**

```typescript
const API_URL = "http://localhost:5124/products";

export async function getProducts() {

    const response = await fetch(API_URL);

    if (!response.ok) {
        throw new Error("Unable to fetch products");
    }

    return await response.json();
}
```

Now the component consumes the service.

**Products.tsx**

```typescript
import { useEffect, useState } from 'react';
import { getProducts } from '../services/ProductService';

function Products() {

    const [products, setProducts] = useState<any[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {

        getProducts()
            .then(data => setProducts(data))
            .catch(error => console.error(error))
            .finally(() => setLoading(false));

    }, []);

    if (loading) {
        return <p>Loading products...</p>;
    }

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

The important learning:

- Component manages presentation.
- Service manages API communication.
- Backend manages business operations.
- Database manages persistence.

## **6. Phase 4 – State Management**

I draw a simple diagram:

```plaintext
User clicks Add to Cart
          |
          v
    Event Handler
          |
          v
    Update State
          |
          v
    React Re-render
          |
          v
    Updated Cart UI
```

Start with `useState`.

```typescript
const [count, setCount] = useState(0);

function addToCart() {
    setCount(count + 1);
}
```

For shared state, introduce Context API.

Why?

Imagine:

```plaintext
          App
           |
    +------+------+
    |      |      |
 Header Products Cart
    |
 Cart Count
```

If the cart count needs to appear in Header and Cart, maintaining separate unrelated states can create inconsistencies.

Context allows multiple components to consume shared state.

For more complex state transitions, introduce `useReducer`.

> State is not simply a variable. It is the information that drives the behaviour of the UI.

## **7. Phase 5 – Understanding the Complete Data Flow**

This is the most important part of today's session.

Consider the user clicking the Products menu.

```plaintext
       USER
         |
         v
   Products Page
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
 ASP.NET Core API
         |
         v
     Database
         |
         v
    JSON Response
         |
         v
  setProducts(data)
         |
         v
   React Re-render
         |
         v
  Product List Display
```

Ask students:

1. Who initiates the request?
2. Who sends the HTTP request?
3. Who processes the request?
4. Who returns JSON?
5. Who updates the UI?

If students can answer these five questions, they are beginning to understand full-stack application flow.

## **8. Practical Lab – Build Transflower Retail Store**

TAP Engineering Assignment


**Business requirement**

Build a simple e-commerce application using React and ASP.NET Core Web API.

| Module         | Features               |
| -------------- | ---------------------- |
| Home           | Landing page           |
| Products       | Product catalog        |
| Details        | Product information    |
| Cart           | Add/remove products    |
| Authentication | Login and registration |
| Orders         | Order history          |

**Suggested folder structure**

```plaintext
src/
 |
 +-- components/
 |     +-- Header.tsx
 |     +-- Footer.tsx
 |     +-- ProductCard.tsx
 |
 +-- pages/
 |     +-- Home.tsx
 |     +-- Login.tsx
 |     +-- Products.tsx
 |     +-- ProductDetails.tsx
 |     +-- Cart.tsx
 |
 +-- services/
 |     +-- AuthService.ts
 |     +-- ProductService.ts
 |     +-- OrderService.ts
 |
 +-- context/
 |     +-- CartContext.tsx
 |
 +-- models/
 |     +-- Product.ts
 |     +-- Customer.ts
 |
 +-- App.tsx
 +-- main.tsx
```

## **9. Mentor's Assessment Checklist**

Students should demonstrate:

- Create reusable React components.
- Pass data using props.
- Implement nested routing.
- Read route parameters using `useParams`.
- Create reusable services.
- Fetch data from REST APIs.
- Manage state using `useState`.
- Share state using Context API.
- Explain the complete frontend-backend flow.
- Demonstrate a working application.

## **10. Mentor's Closing Message**

# **Think Beyond Components**

Yesterday, you learned how to create components.

Today, you learned how components collaborate.

Tomorrow, you will learn how an application communicates with the outside world.

**A component builds a UI. An architecture builds an application. An engineer understands the relationship between them.**

— Ravi Tambade, Chief Mentor, Transflower Learning

## **Next session: React CRUD Application – Connecting Frontend with ASP.NET Core Web API**

We will build the complete Create, Read, Update and Delete workflow.

Students will learn:

1. GET – Fetch products.
2. POST – Add products.
3. PUT – Update products.
4. DELETE – Remove products.
5. Connect React forms with REST API endpoints.
6. Handle loading, errors and successful responses.

**The objective: Move from a React UI developer to a full-stack application developer.**