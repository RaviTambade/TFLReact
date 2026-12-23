# React REST API Invocation Notes

## 1. Project Overview

This React application is built with:

- React 19
- TypeScript
- Vite
- React Router DOM
- The browser `fetch()` API

The REST API example is implemented in a three-part flow:

1. `Product` defines the shared data shape.
2. `ProductsServiceAPI` sends HTTP requests to the REST server.
3. `ProductsAPI` calls the service and renders the returned data.

The API route is available in the application as `/products` through `src/AppRoutes.tsx`.

## 2. Important Files

| File | Responsibility |
| --- | --- |
| `src/Entities/Product.tsx` | Defines the product fields shared by forms and API calls |
| `src/Services/ProductsServiceAPI.tsx` | Contains REST API CRUD operations |
| `src/Components/ProductsAPI.tsx` | Loads products and displays them in a React component |
| `src/AppRoutes.tsx` | Maps `/products` to `ProductsAPI` |
| `src/App.tsx` | Provides navigation to `/products` |
| `src/Services/ProductServiceLST.tsx` | Demonstrates local-storage CRUD instead of REST |

## 3. Product Data Model

The API accepts and returns products with the following TypeScript shape:

```tsx
export interface Product {
  name: string;
  quantity: number;
  price: number;
}
```

Server records also contain an `id`, represented in the application as:

```tsx
type ApiProduct = Product & { id: number };
```

Example JSON response:

```json
{
  "id": 1,
  "name": "Jasmine",
  "quantity": 10,
  "price": 2.5
}
```

## 4. API Base URL

`src/Services/ProductsServiceAPI.tsx` defines:

```tsx
const API_BASE_URL = "http://localhost:5124/products";
```

This is the URL expected for the REST server running on port `5124`.

For a Vite environment variable, a better production-friendly pattern is:

```env
VITE_API_BASE_URL=http://localhost:5124
```

```tsx
const API_BASE_URL = `${import.meta.env.VITE_API_BASE_URL}/products`;
```

Environment variables are read through `import.meta.env` in Vite.

## 5. REST Service Pattern

The application uses a singleton service object:

```tsx
class ProductsServiceAPI {
  // API methods
}

export default new ProductsServiceAPI();
```

This creates one reusable object, so components import and call methods directly:

```tsx
ProductsServiceAPI.getAllProducts();
ProductsServiceAPI.createProduct(product);
ProductsServiceAPI.deleteProduct(id);
```

## 6. HTTP Method Mapping

| Operation | HTTP method | URL | Service method |
| --- | --- | --- | --- |
| Read all | `GET` | `/products` | `getAllProducts()` |
| Read one | `GET` | `/products/{id}` | `getProductById(id)` |
| Create | `POST` | `/products` | `createProduct(product)` |
| Update | `PUT` | `/products/{id}` | `updateProduct(id, product)` |
| Delete | `DELETE` | `/products/{id}` | `deleteProduct(id)` |

## 7. Fetch Examples

### 7.1 GET All Products

```tsx
async getAllProducts(): Promise<ApiProduct[]> {
  const response = await fetch(API_BASE_URL);

  if (!response.ok) {
    throw new Error(`Failed to fetch products: ${response.status}`);
  }

  return response.json() as Promise<ApiProduct[]>;
}
```

A basic `fetch()` performs a GET request by default.

### 7.2 GET One Product

```tsx
fetch(`${API_BASE_URL}/${id}`)
```

The record `id` is added to the collection URL as a path parameter.

### 7.3 POST Create Product

```tsx
fetch(API_BASE_URL, {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(product),
})
```

The JSON request body contains only the `Product` fields:

```json
{
  "name": "Rose",
  "quantity": 12,
  "price": 2
}
```

### 7.4 PUT Update Product

```tsx
fetch(`${API_BASE_URL}/${id}`, {
  method: "PUT",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify(product),
})
```

The existing record ID is in the URL; the updated fields are in the JSON body.

### 7.5 DELETE Product

```tsx
fetch(`${API_BASE_URL}/${id}`, {
  method: "DELETE",
})
```

This operation checks `response.ok`, but the project does not parse a JSON response body.

## 8. Parsing and HTTP Error Handling

`fetch()` does not reject for HTTP status codes such as `404` or `500`. It only rejects for network failures or when the request cannot be completed.

Therefore, the service explicitly checks:

```tsx
if (!response.ok) {
  throw new Error(`Failed to fetch products: ${response.status}`);
}
```

For JSON responses:

```tsx
return response.json() as Promise<ApiProduct[]>;
```

For a JSON object:

```tsx
return response.json() as Promise<ApiProduct>;
```

For a status with no response body, do not call `response.json()`.

## 9. Invoking the API from a React Component

The `ProductsAPI` component uses these React patterns:

```tsx
const [products, setProducts] = useState<ApiProduct[]>([]);
const [error, setError] = useState<string | null>(null);
```

An effect starts the HTTP request after the component mounts:

```tsx
useEffect(() => {
  const fetchProducts = async () => {
    try {
      setProducts(await ProductsServiceAPI.getAllProducts());
    } catch {
      setError("Failed to fetch products");
    }
  };

  void fetchProducts();
}, []);
```

The request flow is:

```text
Component renders
  -> useEffect runs
  -> service calls fetch()
  -> fetch awaits server response
  -> response JSON is converted to TypeScript data
  -> setProducts() updates React state
  -> component re-renders with the products
```

In React 19 development mode, `StrictMode` can run effects twice. This means a mount-based request may execute more than once in development. An effect cleanup and `AbortController` can prevent old requests from updating the component after it is unmounted.

## 10. Rendering API Results

The component renders a loading-independent, successful response as:

```tsx
<ul>
  {products.map((product) => (
    <li key={product.id}>
      {product.name} {product.price} {product.quantity}
    </li>
  ))}
</ul>
```

The server-provided `id` is used as the React list key.

If the service throws an error:

```tsx
if (error) return <p>{error}</p>;
```

The current component has no separate loading state. A typical improved implementation is:

```tsx
const [loading, setLoading] = useState(true);
const [error, setError] = useState<string | null>(null);
```

Then set `loading` to `false` after the request, including on failure.

## 11. Routing

The API component is registered in `src/AppRoutes.tsx`:

```tsx
<Route path="/products" element={<ProductsAPI />} />
```

Navigation is exposed in `src/App.tsx`:

```tsx
<Link to="/products">ProductsAPI</Link>
```

Browser navigation opens `http://localhost:5173/products`, while API requests go to `http://localhost:5124/products`.

## 12. CORS Requirements

Because the Vite website and REST server use different origins or ports, the REST server must allow browser cross-origin requests.

The React request will generally require CORS configuration on the server for:

- Origin: the Vite dev URL, commonly `http://localhost:5173`
- Methods: `GET`, `POST`, `PUT`, `DELETE`
- Headers: `Content-Type`

An API request fails in the browser as a CORS/network issue if the server does not return the appropriate CORS headers.

## 13. Running the Application

Start the REST API on port `5124`, then start React:

```powershell
npm install
npm run dev
```

Open the Vite URL shown by the terminal and use `/products`.

Useful build and lint checks:

```powershell
npm run build
npm run lint
```

## 14. REST Invocation Checklist

1. Verify that the REST server is running.
2. Confirm the base URL and server port.
3. Choose the correct HTTP method.
4. Add the `id` path parameter for item operations.
5. Set `Content-Type: application/json` for POST and PUT bodies.
6. Serialize request objects with `JSON.stringify(...)`.
7. Check `response.ok` after `fetch()`.
8. Parse successful JSON with `response.json()`.
9. Catch network and service errors.
10. Store response data in React state.
11. Render data using a stable key such as `id`.
12. Configure CORS on the API server.

## 15. REST API Versus Local Storage

This project demonstrates both approaches:

- `src/Services/ProductsServiceAPI.tsx` stores data on a remote REST server.
- `src/Services/ProductServiceLST.tsx` stores data in browser `localStorage`.

Key differences:

| REST API | Local storage |
| --- | --- |
| Data is shared across clients | Data belongs to one browser |
| Requires network/server availability | Works locally in the browser |
| Uses HTTP methods | Uses synchronous storage APIs |
| Supports server validation and authorization | No server-side security or validation |
| API data may change outside the UI | Data remains until browser storage is cleared |

## 16. Common Improvements

- Replace the hard-coded URL with `VITE_API_BASE_URL`.
- Add loading, empty, and error states.
- Add create, edit, and delete forms.
- Cancel stale requests with `AbortController`.
- Add request timeout and retry policies when appropriate.
- Use one consistent error format from the API.
- Avoid trusting API response shapes; validate or parse with a typed schema when possible.
- Add authentication headers only after the API requires authentication.
- Refresh the product list after create, update, or delete operations.