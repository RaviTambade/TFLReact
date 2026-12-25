# **Transflower Learning Session**

## **React CRUD Application – Connecting React with ASP.NET Core Web API**

TAP | FULL-STACK DEVELOPMENT | HANDS-ON LAB

**By Ravi Tambade – Chief Mentor, Transflower Learning**

 
## **1. Mentor's Opening: From UI to Business Application**

I enter the classroom and ask:

"Yesterday, we learned how components, services, routing and state management work together.

Today, let us make our React application communicate with a real backend."

I write four words on the board:

- Create
- Read
- Update
- Delete

Then I ask:

"Can we manage products without directly modifying our React source code?"

That is the purpose of CRUD.

> A real application does not just display information. It allows users to manage business information.

## **2. Understanding CRUD Architecture**

Let's consider our Transflower Retail Store.

## **React CRUD Architecture**

**React Application**

ProductList | AddProduct | EditProduct

**ProductService.ts**

HTTP communication

**ASP.NET Core Web API**

GET | POST | PUT | DELETE

**Database**

Products table

## **3. Phase 1 – Understanding HTTP CRUD Operations**

| Operation | HTTP method | Endpoint      | Purpose              |
| --------- | ----------- | ------------- | -------------------- |
| Read      | GET         | `/products`   | Retrieve products    |
| Read one  | GET         | `/products/1` | Retrieve one product |
| Create    | POST        | `/products`   | Insert product       |
| Update    | PUT         | `/products/1` | Modify product       |
| Delete    | DELETE      | `/products/1` | Remove product       |

I explain:

> HTTP methods are the vocabulary through which frontend and backend applications communicate.

## **4. Phase 2 – Prepare the Backend**

Assume our ASP.NET Core API is running at:

`http://localhost:5124`

Example Product model:

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
```

Example controller:

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 55000 },
        new Product { Id = 2, Name = "Mobile", Price = 25000 }
    };

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(products);
    }

    [HttpPost]
    public IActionResult Add(Product product)
    {
        product.Id = products.Max(p => p.Id) + 1;
        products.Add(product);

        return Ok(product);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Product updatedProduct)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        product.Name = updatedProduct.Name;
        product.Price = updatedProduct.Price;

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound();

        products.Remove(product);

        return NoContent();
    }
}
```

This is a teaching example using in-memory data. A real application should use database persistence and appropriate validation.

## **5. Phase 3 – Create React Product Service**

Now I ask students:

"Should we write fetch() repeatedly inside every component?"

No.

We create a reusable service.

**src/models/Product.ts**

```typescript
export interface Product {
    id: number;
    name: string;
    price: number;
}
```

**src/services/ProductService.ts**

```typescript
import type { Product } from "../models/Product";

const API_URL = "http://localhost:5124/api/products";

// READ
export async function getProducts(): Promise<Product[]> {

    const response = await fetch(API_URL);

    if (!response.ok) {
        throw new Error("Unable to fetch products");
    }

    return response.json();
}

// CREATE
export async function addProduct(product: Omit<Product, "id">): Promise<Product> {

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

    return response.json();
}

// UPDATE
export async function updateProduct(product: Product): Promise<Product> {

    const response = await fetch(`${API_URL}/${product.id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(product)
    });

    if (!response.ok) {
        throw new Error("Unable to update product");
    }

    return response.json();
}

// DELETE
export async function deleteProduct(id: number): Promise<void> {

    const response = await fetch(`${API_URL}/${id}`, {
        method: "DELETE"
    });

    if (!response.ok) {
        throw new Error("Unable to delete product");
    }
}
```

**Mentor's explanation:**

Notice how we have four different functions.

Each function represents one business operation.

```plaintext
ProductService
      |
      +---- getProducts()
      |
      +---- addProduct()
      |
      +---- updateProduct()
      |
      +---- deleteProduct()
```

The component does not need to know the HTTP implementation details.

## **6. Phase 4 – Read Products (GET)**

Now we build our first screen.

**Products.tsx**

```typescript
import { useEffect, useState } from "react";
import type { Product } from "../models/Product";
import { getProducts } from "../services/ProductService";

function Products() {

    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {

        getProducts()
            .then(data => setProducts(data))
            .catch(err => setError(err.message))
            .finally(() => setLoading(false));

    }, []);

    if (loading) return <p>Loading products...</p>;

    if (error) return <p>{error}</p>;

    return (
        <div>
            <h2>Product Catalog</h2>

            {products.map(product => (
                <div key={product.id}>
                    <h3>{product.name}</h3>
                    <p>Price: ₹{product.price}</p>
                </div>
            ))}
        </div>
    );
}

export default Products;
```

### **Understand the data flow**

```plaintext
Component
   |
   v
useEffect()
   |
   v
getProducts()
   |
   v
fetch(GET)
   |
   v
ASP.NET Core API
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
Product List
```

I ask:

"Why do we use useEffect?"

Because we want to perform this initial data-fetching operation when the component is mounted, rather than initiating it directly during rendering.

## **7. Phase 5 – Create Products (POST)**

Now students should be able to add a new product.

**AddProduct.tsx**

```typescript
import { useState } from "react";
import { addProduct } from "../services/ProductService";

function AddProduct() {

    const [name, setName] = useState("");
    const [price, setPrice] = useState(0);

    async function handleSubmit( e: React.FormEvent<HTMLFormElement> ) {

        e.preventDefault();

        try {

            const product = await addProduct({name,price});
            alert(`Product added: ${product.name}`);
            setName("");
            setPrice(0);

        } catch (error) {
            alert("Unable to add product");
        }
    }

    return (
        <form onSubmit={handleSubmit}>

            <h2>Add Product</h2>

            <input
                value={name}
                placeholder="Product Name"
                onChange={e => setName(e.target.value)}
            />

            <input
                type="number"
                value={price}
                placeholder="Price"
                onChange={e => setPrice(Number(e.target.value))}
            />

            <button type="submit">
                Save Product
            </button>

        </form>
    );
}

export default AddProduct;
```

**Classroom question:**

Why do we write `e.preventDefault()`?

Answer: To prevent the browser's default form submission and page reload, allowing React to handle the submission.

## **8. Phase 6 – Update Products (PUT)**

Updating means finding an existing product and modifying its information.

```typescript
async function handleUpdate(product: Product) {

    try {

        const updated = await updateProduct({
            ...product,
            price: 60000
        });

        console.log("Updated:", updated);

    } catch (error) {

        console.error(error);

    }
}
```

I explain the spread operator:

```typescript
{
    ...product,
    price: 60000
}
```

It copies the existing product properties and replaces the price.

## **9. Phase 7 – Delete Products (DELETE)**

```typescript
async function handleDelete(id: number) {

    try {

        await deleteProduct(id);

        setProducts(previous =>
            previous.filter(product => product.id !== id)
        );

    } catch (error) {

        console.error(error);

    }
}
```

The important concept is:

`filter()` creates a new array without the deleted product.

React receives the new array through `setProducts()` and updates the UI.

## **10. Phase 8 – Bringing CRUD Operations Together**

Let's understand how the four operations collaborate.

## **Product Management Workflow**

**CREATE**

POST /products

Add a new product.

**READ**

GET /products

Display products.

**UPDATE**

PUT /products/1

Modify product.

**DELETE**

DELETE /products/1

Remove product.

The complete application interaction:

```plaintext
           USER
             |
             v
       React Application
             |
       +-----+------+
       |     |      |
       v     v      v
      GET   POST   PUT / DELETE
       |     |      |
       +-----+------+
             |
             v
       ProductService
             |
             v
       Fetch API
             |
             v
    ASP.NET Core Web API
             |
             v
          Database
```

## **11. Important Backend Considerations**

Before running the application, explain three things to students.

**A. Correct API URL**

Our controller uses:

```csharp
[Route("api/[controller]")]
```

Therefore the actual endpoint is:

```plaintext
http://localhost:5124/api/products
```

Not `/products`.

**B. CORS configuration**

If React runs on port 5173 and ASP.NET Core runs on port 5124, configure CORS in the backend.

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("ReactApp");
```

**C. HTTP status codes**

| Operation       | Recommended response     |
| --------------- | ------------------------ |
| GET             | 200 OK                   |
| POST            | 201 Created              |
| PUT             | 200 OK or 204 No Content |
| DELETE          | 204 No Content           |
| Missing product | 404 Not Found            |
| Invalid input   | 400 Bad Request          |

For a real database-backed application, use Entity Framework Core or another persistence mechanism rather than a static in-memory list.

## **12. Transflower Practical Assignment**

TAP Hands-on Challenge

**Problem: Build a Product Management Portal**

Students must implement:

- Display all products.
- Add a new product.
- Edit existing product details.
- Delete a product.
- Display loading indicators.
- Handle API errors.
- Validate product name and price.
- Refresh the UI after successful operations.

**Expected folder structure**

```plaintext
src/
 |
 +-- components/
 |     +-- Header.tsx
 |     +-- ProductList.tsx
 |     +-- ProductForm.tsx
 |     +-- ProductCard.tsx
 |
 +-- services/
 |     +-- ProductService.ts
 |
 +-- models/
 |     +-- Product.ts
 |
 +-- App.tsx
 +-- main.tsx
```

## **13. Classroom Assessment**

**CRUD Knowledge Check**

0/5 answered

**1. Which HTTP method is used to insert a product?**

GET

POST

DELETE



**2. What does response.json() do?**

Converts response body into JavaScript data

Sends a request

Deletes JSON



**3. Which React hook is commonly used to fetch initial data?**

useState

useEffect

useParams



**4. What does filter() return?**

A modified original array

A new filtered array

A single object



**5. Why do we use a service layer?**

To separate API communication from UI components

To replace React

To store CSS



Submit assessment

## **14. Mentor's Closing Message**

# **From Frontend Developer to Full-Stack Engineer**

Today, you learned something important.

- React manages the user interface.
- Services manage communication.
- Fetch API sends HTTP requests.
- ASP.NET Core processes business requests.
- Database persists information.

**The real skill is understanding how data travels through the entire application.**

Remember:

> Don't just learn GET, POST, PUT and DELETE.
>
> Understand the journey of data from a user's click to database persistence and back to the screen.

— Ravi Tambade, Chief Mentor, Transflower Learning