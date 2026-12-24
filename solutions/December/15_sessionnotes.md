# **TAP Session Notes – December 24, 2026**

## **Topic: Asynchronous Callbacks and Promise Concepts**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project Context:** React + TypeScript + ASP.NET Core Web API

### **1. Introduction: Why Do We Need Asynchronous Programming?**

Imagine a React application requesting product information from an ASP.NET Core Web API.

The browser sends a request, but the server needs time to process it and return the response.

During this waiting period, should the entire application stop working?

No.

JavaScript supports asynchronous programming so that an application can continue performing other operations while waiting for external tasks such as API calls.

**The central concept: Do not block the application while waiting for data.**

### **2. Understanding Lambda Functions**

A lambda function is an anonymous function that can be written without explicitly declaring a function name.

JavaScript uses arrow function syntax:

```javascript
const greet = () => {
    console.log("Welcome to Transflower");
};
```

A lambda function can also receive parameters:

```javascript
const add = (a, b) => {
    return a + b;
};

console.log(add(10, 20));
```

For a single expression, the syntax can be simplified:

```javascript
const add = (a, b) => a + b;
```

Lambda functions are commonly used when passing small pieces of executable logic to other functions.

### **3. Understanding Callback Functions**

A callback is a function passed as an argument to another function.

The receiving function invokes that callback when a particular operation or event occurs.

Example:

```javascript
function processUser(callback) {

    console.log("Processing user...");

    callback();
}

processUser(() => {
    console.log("User processing completed");
});
```

Output:

```plaintext
Processing user...
User processing completed
```

Here:

- `processUser()` accepts a function.
- The arrow function is passed as an argument.
- `callback()` executes the supplied function.

**A callback is a way of saying: Execute this function when the required point in the process is reached.**

### **4. Understanding Fetch and Callback Execution**

Consider this code:

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => {
        console.log(response);
    });
```

Let's examine the execution:

1. `fetch()` initiates an HTTP request.
2. It immediately returns a Promise.
3. `.then()` registers a callback function.
4. The server processes the request.
5. When the response arrives, the callback executes.

The arrow function inside `.then()` is a callback.

It is not executed immediately when JavaScript reads the code. It executes after the Promise is fulfilled.

### **5. Understanding response.json()**

In the session, Ravi Sir discussed parsing the response using `response.json()`.

The correct syntax is:

```javascript
response.json()
```

It is not `response.dot.JSON`.

Example:

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => {
        return response.json();
    })
    .then(data => {
        console.log(data);
    });
```

What does `response.json()` do?

- Reads the response body.
- Parses the JSON text.
- Converts it into a JavaScript value.
- Returns a Promise that resolves to that value.

If the API returns a JSON array, the resolved value will be a JavaScript array.

For example, API response:

```json
[
    {
        "id": 1,
        "name": "Laptop",
        "price": 55000
    },
    {
        "id": 2,
        "name": "Mobile",
        "price": 25000
    }
]
```

The second `.then()` receives the parsed array.

**Understanding the two Promises**

**First operation: fetch()**

Promise resolves to a Response object.

**Second operation: response.json()**

Promise resolves to parsed JSON data.

**Final result**

JavaScript object or array, ready for application logic.

### **6. Understanding Promises Through a Bank Loan Analogy**

Ravi Sir used banking examples to explain the concept of a Promise.

Imagine applying for a bank loan.

You submit your application to the bank. The bank evaluates:

- Your credit score.
- Your income.
- Your repayment capacity.
- Your financial documents.

Suppose your credit score is around 7.9 to 8.

The bank may evaluate your eligibility and eventually communicate its decision.

You cannot assume that the loan has been approved immediately after submitting the application.

You must wait for the decision.

Similarly, consider a large bank payment, such as ₹75 lakh.

A payment request is initiated, but the final result depends on processing and confirmation from the banking system.

The request is not the same as the completed transaction.

This analogy helps explain asynchronous programming.

| Banking example            | JavaScript Promise                                       |
| -------------------------- | -------------------------------------------------------- |
| Submit loan application    | Initiate asynchronous operation                          |
| Bank evaluates application | Server processes request                                 |
| Wait for bank decision     | Promise remains pending                                  |
| Loan approved              | Promise fulfilled                                        |
| Loan rejected              | Operation returns a rejection or business failure result |

**Important distinction:** A JavaScript Promise is not a guarantee that the operation will succeed. It represents an eventual result that may be successful or unsuccessful.

### **7. Understanding the Three States of a Promise**

A Promise has three possible states.

## **Promise Lifecycle**

**Pending**

Operation is still in progress.

Fulfilled

**Resolved successfully**

Rejected

**Operation failed**

| State     | Meaning                              |
| --------- | ------------------------------------ |
| Pending   | The operation has not completed      |
| Fulfilled | The operation completed successfully |
| Rejected  | The operation failed                 |

Once fulfilled or rejected, a Promise is settled and does not change state again.

### **8. Promise Chaining with then() and catch()**

Promises provide a structured way to manage asynchronous operations.

Example:

```javascript
fetch("http://localhost:5124/api/products")
    .then(response => {

        if (!response.ok) {
            throw new Error("API request failed");
        }

        return response.json();
    })
    .then(products => {

        console.log("Products received");

        console.log(products);
    })
    .catch(error => {

        console.error("Error:", error.message);
    });
```

Understand the sequence:

- First `.then()` receives the HTTP Response.
- `response.json()` returns another Promise.
- The next `.then()` receives parsed product data.
- `.catch()` handles errors in the preceding Promise chain.

This technique is called **Promise Chaining**.

### **9. Understanding the Observer Pattern**

Ravi Sir also discussed the Observer Pattern using the relationship between providers and consumers.

The basic idea is:

- A provider produces information or generates an event.
- Consumers subscribe to receive notifications.
- When an event occurs, the provider notifies its subscribers.
- Consumers react to the notification.

Example from an online shopping application:

- Product service provides product information.
- React component consumes the information.
- When the asynchronous operation completes, the component updates its state.

## **Provider and Consumer Relationship**

**Provider**

ASP.NET Core Web API

Produces product data

**Data / Notification**

**Consumer**

React Product Component

Receives data and updates UI

A useful distinction for students:

- **Promise:** Represents the eventual result of one asynchronous operation.
- **Observer Pattern:** Represents a subscription relationship where consumers can receive notifications about events, potentially many times.

A Promise can be used alongside observer-style event handling, but they are not the same pattern.

### **10. Understanding Trust Between Application Components**

Consider the communication chain:

```plaintext
React Frontend
      |
      | HTTP Request
      v
ASP.NET Core Web API
      |
      | Business Logic
      v
Database Server
      |
      | Data
      v
ASP.NET Core Web API
      |
      | JSON Response
      v
React Frontend
```

Each component depends on another component fulfilling its responsibility.

For this communication to work reliably:

- React must send the expected request.
- The API must validate and process the request.
- The database must perform the requested operation.
- The API must return an appropriate response.
- React must handle success and failure correctly.

This is the foundation of reliable distributed application development.

### **11. Practical Lab: Demonstrate Promise-Based API Communication**

**Problem statement:** Build a React component that fetches products asynchronously and handles successful and unsuccessful API responses.

```typescript
import { useEffect, useState } from "react";

function Products() {

    const [products, setProducts] = useState<any[]>([]);
    const [status, setStatus] = useState("Loading...");

    useEffect(() => {

        fetch("http://localhost:5124/api/products")
            .then(response => {

                if (!response.ok) {
                    throw new Error("Unable to fetch products");
                }

                return response.json();
            })
            .then(data => {

                setProducts(data);
                setStatus("Products loaded successfully");
            })
            .catch(error => {

                setStatus(error.message);
            });

    }, []);

    return (
        <div>
            <h2>Product Catalog</h2>

            <p>{status}</p>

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

**Student exercises:**

1. Write a lambda function to calculate a product discount.
2. Create a callback function that executes after product processing.
3. Fetch products using `fetch()`.
4. Parse the response using `response.json()`.
5. Display the result using `.then()`.
6. Handle errors using `.catch()`.
7. Disconnect the backend and observe the rejected Promise.
8. Restore the backend and observe successful execution.

### **12. Learning Outcomes**

After this session, students should be able to:

- Understand lambda and arrow functions.
- Explain callback functions.
- Understand asynchronous execution.
- Explain why `fetch()` returns a Promise.
- Use `response.json()` to parse JSON responses.
- Understand Promise states: Pending, Fulfilled, and Rejected.
- Implement Promise chaining with `.then()` and `.catch()`.
- Explain asynchronous operations using practical banking analogies.
- Understand the Observer Pattern and provider-consumer relationships.
- Recognize the importance of reliable communication between frontend, backend, and database components.

### **Mentor's Takeaway**

Think about a bank transaction.

Submitting a request does not mean the transaction is completed. You wait for confirmation.

Similarly, invoking an API does not mean the response is immediately available. JavaScript gives you a Promise representing the eventual outcome.

A good developer understands when to execute code, when to wait for a result, and how to handle success or failure.

**Remember these three concepts:**

1. **Callback:** What should execute later?
2. **Promise:** What is the eventual result of the asynchronous operation?
3. **Observer:** Who should be notified when something happens?

> Software engineering is about managing dependencies and coordinating independent operations. Asynchronous programming teaches us how to coordinate work without blocking the application.