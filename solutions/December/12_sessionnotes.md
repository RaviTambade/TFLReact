# **TAP Session Notes – December 24, 2026**

## **Topic: Sprint Organization, Environment Setup, and Frontend Execution**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project Context:** React + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: From Product Backlog to Working MVP**

In the previous discussion, we identified the major backlog items of an Online Shopping Application:

- User Login
- User Registration
- Product Entry
- Product Edit
- Product Removal

The next question is: **How do we organize this work into executable development cycles?**

Ravi Sir introduced the idea of organizing development around MVPs (Minimum Viable Products).

An MVP is the smallest usable version of a product that delivers meaningful business value.

Instead of developing every feature before demonstrating anything, the team builds a working application incrementally.

For example:

| MVP   | Features                                | Expected result                   |
| ----- | --------------------------------------- | --------------------------------- |
| MVP 1 | Product API + React product listing     | Users can view products           |
| MVP 2 | Registration + Login APIs + React forms | Users can register and log in     |
| MVP 3 | Product Entry, Edit, Remove             | Administrator can manage products |

The objective is to produce a working, demonstrable increment at the end of each sprint.

### **2. Organizing Work Around Dependencies**

Not every development task can start independently.

Consider the Product Listing feature.

- Backend developer defines the product API contract.
- Database developer prepares the product data structure.
- Frontend developer builds the product listing component.
- Integration developer connects the frontend to the running API.

Some work can happen in parallel, but the team must agree on the contract and shared assumptions.

A useful dependency model:

**Product Listing – Sprint Work**

**Database**

Products table

**Backend**

GET `/api/products`

Agreed API contract and available test endpoint

**Frontend**

React ProductList component

**Integration and Demonstration**

Products displayed from the backend API

### **3. Understanding Dependency Injection**

Dependency Injection (DI) is an important software design principle used in ASP.NET Core.

Instead of creating every dependency manually inside a class, the application provides the required objects through a dependency injection container.

For example:

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
```

This registration tells ASP.NET Core:

- `IProductService` is the abstraction.
- `ProductService` is its implementation.
- A scoped instance is provided within the request scope.

A controller can receive the service through constructor injection:

```csharp
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service)
    {
        _service = service;
    }
}
```

DI helps achieve loose coupling, testability, and maintainability.

**Mentor's connection:** Just as team members have defined responsibilities in a sprint, software components should also have clearly defined responsibilities and dependencies.

### **4. Understanding the Development Environment**

A project becomes easier to manage when the frontend and backend are organized into separate folders.

During the session, Ravi Sir referred to the December API and TFL React project folders.

An illustrative workspace structure:

```plaintext
December-Online-Shopping/
│
├── December-API/
│   ├── Controllers/
│   ├── Models/
│   ├── Services/
│   ├── Repositories/
│   └── Program.cs
│
└── TFL-React/
    ├── src/
    │   ├── components/
    │   ├── services/
    │   ├── models/
    │   ├── App.tsx
    │   └── main.tsx
    │
    ├── package.json
    └── index.html
```

**Why separate folders?**

- Backend developers can work on the API independently.
- Frontend developers can work on React independently.
- Each project manages its own dependencies.
- Both applications can be built and executed separately.
- Integration happens through HTTP APIs.

### **5. Understanding the Dependency Management System**

Every application depends on external libraries and packages.

For example:

**React application dependencies**

- React
- React DOM
- React Router DOM
- TypeScript
- Vite

These dependencies are declared in `package.json`.

Example:

```json
{
  "scripts": {
    "dev": "vite",
    "build": "tsc -b && vite build"
  },
  "dependencies": {
    "react": "^19.0.0",
    "react-dom": "^19.0.0",
    "react-router-dom": "^7.0.0"
  },
  "devDependencies": {
    "typescript": "~5.7.0",
    "vite": "^6.0.0"
  }
}
```

The actual versions depend on the project setup.

To install dependencies:

```bash
npm install
```

This reads `package.json` and installs the required packages into `node_modules`.

### **6. Executing the React Application**

Ravi Sir demonstrated how to launch the React application using the command prompt.

Open the terminal and navigate to the React project folder.

```bash
cd TFL-React
```

Install dependencies if they are not already installed:

```bash
npm install
```

Start the development server:

```bash
npm run dev
```

Vite starts the React development server.

**React Development Server**

Running

# **5173**

Default Vite development port

**Local application URL**

`http://localhost:5173/`

Students can open this URL in a browser and see their React application.

Note: Vite may choose another available port if 5173 is already occupied. Check the terminal output for the actual URL.

### **7. React Fetching Product Data Directly from the API**

An important practical point in this session was that the React application retrieves product data directly from the Products API rather than using LocalStorage as its product data source.

There are two different approaches:

| Approach     | Data source         | Typical use                                  |
| ------------ | ------------------- | -------------------------------------------- |
| LocalStorage | Browser storage     | Cart persistence, temporary client-side data |
| REST API     | Backend application | Shared product catalog and business data     |

For the product catalog, the API should be the source of truth.

Example ProductService:

```typescript
const API_URL = "http://localhost:5124/api/products";

export const ProductService = {

    getProducts: async () => {

        const response = await fetch(API_URL);

        if (!response.ok) {
            throw new Error("Unable to fetch products");
        }

        return await response.json();
    }
};
```

React component:

```typescript
import { useEffect, useState } from "react";
import { ProductService } from "./services/ProductService";

interface Product {
    id: number;
    name: string;
    price: number;
}

function Products() {

    const [products, setProducts] = useState<Product[]>([]);

    useEffect(() => {

        ProductService.getProducts()
            .then(data => setProducts(data))
            .catch(error => console.error(error));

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

The component uses:

- `useState()` to maintain product data.
- `useEffect()` to fetch data when the component mounts.
- `ProductService` to isolate API communication.
- `fetch()` to invoke the backend endpoint.
- `map()` to render the returned products.

### **8. End-to-End Execution Flow**

## **React + ASP.NET Core Execution**

**ASP.NET Core API**

December-API

`http://localhost:5124/api/products`

HTTP GET / JSON response

**React ProductService**

Invokes fetch() and receives JSON

**Products Component**

useEffect() → ProductService → useState()

**Browser UI**

Product catalog rendered on screen

The complete execution sequence:

1. Start the ASP.NET Core backend.
2. Verify that `/api/products` returns JSON.
3. Open the React project in the terminal.
4. Execute `npm run dev`.
5. Open the browser at `http://localhost:5173`.
6. React invokes the Product API.
7. The API returns product data.
8. React displays the products.

**Important integration consideration:** Since React and ASP.NET Core run on different development ports, configure CORS in ASP.NET Core to allow requests from the React development origin.

### **9. Practical Lab: Execute and Integrate Two Applications**

**Problem statement:** Run an independently developed React application and ASP.NET Core Web API and connect them.

**Backend tasks**

- Open the December API project.
- Execute `dotnet build`.
- Execute `dotnet run`.
- Verify the Products API.
- Return product information as JSON.

**Frontend tasks**

- Open the TFL React project.
- Install dependencies using `npm install`.
- Execute `npm run dev`.
- Create a ProductService.
- Invoke the Products API using `fetch()`.
- Display products using React components.

**Integration tasks**

- Verify both applications are running.
- Check the browser Network tab.
- Verify the API response.
- Resolve CORS or connection errors if they occur.
- Demonstrate product listing using backend data.

### **10. Learning Outcomes**

Students should be able to:

- Understand MVP-oriented sprint organization.
- Identify dependencies between development tasks.
- Understand dependency injection in ASP.NET Core.
- Organize frontend and backend projects independently.
- Understand `package.json` and npm dependency management.
- Execute a React application using `npm run dev`.
- Understand Vite's development server and port 5173.
- Fetch product data directly from a REST API.
- Distinguish API data from LocalStorage data.
- Integrate React with ASP.NET Core Web API.

### **Mentor's Takeaway**

A software project is not just a collection of source code files.

It is a collection of independently developed components, dependencies, execution environments, and communication contracts.

The backend has its own build process. The frontend has its own dependency management and development server. Both collaborate through REST APIs.

**Build independently. Run independently. Test independently. Integrate continuously.**

The real milestone is not that React runs or .NET builds successfully. The real milestone is when the React application displays live data coming from your own backend API.