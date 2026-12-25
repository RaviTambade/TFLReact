# **Transflower Learning – TAP Session Notes**

## **React Props – Communication Between Parent and Child Components**

**By Ravi Tambade – Chief Mentor, Transflower Learning**

### **Learning objective**

Understand how React components communicate, share data, receive instructions, handle events and become reusable through Props.

## **1. Props are like instructions given to a worker**

Imagine that you are managing a software factory.

- Parent Component = Manager
- Child Component = Worker
- Props = Instructions given to the worker

The manager assigns work. The worker performs that work based on the instructions.

For example:

```plaintext
                 Manager
            (Parent Component)
                    |
              Instructions
                 (Props)
                    |
          +---------+---------+
          |         |         |
          v         v         v
        Worker 1  Worker 2  Worker 3
        (Child)   (Child)   (Child)
```

In React, the parent component passes data to its child components through props.

## **2. Golden rule – Unidirectional data flow**

Parent → Child

React follows one-way data flow.

```plaintext
       Parent Component
              |
              | Props
              v
       Child Component
```

- Parent owns the data.
- Child receives the data.
- Props are read-only.
- Child should not directly modify the parent's props.

**Mentor insight:** Data flows downward. Events can communicate upward through callback functions.

## **3. Passing data – Manager gives information**

The manager wants the worker to display a message.

```typescript
function ParentComponent() {

  const message = "Hello from Parent!";

  return (<ChildComponent text={message} />);
}

function ChildComponent({ text }) {

  return ( <p>{text}</p> );
}
```

What happens?

1. Parent creates a variable called `message`.
2. Parent passes it using the `text` prop.
3. Child receives the value.
4. Child displays it.

The child does not need to know where the message originated.

## **4. Configuring components – One worker, different instructions**

Consider a reusable Button component.

Instead of creating separate components for Login, Save and Delete, create one generic component.

```typescript
type ButtonProps = { label: string; onClick: () => void;};

function Button({ label, onClick }: ButtonProps) {

  return (
    <button onClick={onClick}>
      {label}
    </button>
  );
}
```

Usage:

```typescript
function App() {

  const saveData = () => { alert("Data saved");  };

  const deleteData = () => {alert("Data deleted");};

  return (
    <>
      <Button label="Save" onClick={saveData} />

      <Button label="Delete" onClick={deleteData} />
    </>
  );
}
```

**One component, multiple configurations**

**Button component**

Reusable

**Save**

label + saveData

**Delete**

label + deleteData

**Mentor insight:** Components should be generic. Props make them specific.

## **5. Callback props – Child reports back to manager**

A common student question:

"If data flows from parent to child, how can a child communicate with its parent?"

The answer is callback functions.

The parent passes a function to the child. The child invokes that function when an event occurs.

```typescript
function ParentComponent() {

  const handleClick = () => { alert("Button clicked!"); };

  return ( <Button onClick={handleClick} /> );
}
```

Child component:

```typescript
type ButtonProps = { onClick: () => void; };

function Button({ onClick }: ButtonProps) {

  return (
    <button onClick={onClick}>
      Click Me
    </button>
  );
}
```

### **How does the communication happen?**

```plaintext
       Parent Component
              |
              | Passes callback function
              v
       Child Component
              |
              | User clicks button
              v
       Calls onClick()
              |
              v
       Parent function executes
```

The child does not directly modify parent state. It requests an action by invoking the callback supplied by the parent.

## **6. Real-world example – Child updates parent state**

This is an important practical exercise.

```typescript
import { useState } from "react";

function ParentComponent() {

  const [count, setCount] = useState(0);

  const increment = () => { setCount(count + 1); };

  return (
    <>
      <h2>Parent Count: {count}</h2>

      <ChildComponent onIncrement={increment} />
    </>
  );
}

type ChildProps = { onIncrement: () => void; };

function ChildComponent({ onIncrement }: ChildProps) {

  return (
    <button onClick={onIncrement}>
      Increment Parent Count
    </button>
  );
}
```

**Observe:** State belongs to the parent. The child receives a function and invokes it. The parent updates its own state, causing React to render the updated UI.

## **7. Reusability – One blueprint, many buildings**

A Greeting component can display different names.

```typescript
type GreetingProps = { name: string; };

function Greeting({ name }: GreetingProps) {
  return <h2>Hello, {name}!</h2>;
}
```

Usage:

```typescript
<Greeting name="Alice" />
<Greeting name="Bob" />
<Greeting name="Ravi" />
```

The component remains the same. Only its input changes.

## **8. Default props – Fallback instructions**

What happens when a parent does not pass a value?

Use a default value through JavaScript destructuring.

```typescript
type GreetingProps = { name?: string; };

function Greeting({name = "Guest" }: GreetingProps) {

  return <h2>Hello, {name}!</h2>;
}
```

Usage:

```typescript
<Greeting name="Ravi" />
<Greeting />
```

Output:

```plaintext
Hello, Ravi!
Hello, Guest!
```

## **9. PropTypes and TypeScript – Quality check**

Props must follow an expected structure.

Your source material demonstrates runtime validation using PropTypes:

```javascript
import PropTypes from "prop-types";

Greeting.propTypes = { name: PropTypes.string };
```

In a TypeScript React application, interfaces and types provide compile-time checking:

```typescript

type ProductProps = {
  id: number;
  name: string;
  price: number;
};

function ProductCard({ id,name,price}: ProductProps) {

  return (
    <div>
      <h3>{name}</h3>
      <p>Product ID: {id}</p>
      <p>Price: ₹{price}</p>
    </div>
  );
}
```

**Mentor insight:** PropTypes validate values at runtime. TypeScript checks types during development. They solve related but different problems.

## **10. Children props – Component as a container**

Sometimes a component does not care what content is placed inside it.

```typescript
import type { ReactNode } from "react";

type WrapperProps = { children: ReactNode;};

function Wrapper({ children }: WrapperProps) {

  return (
    <div className="wrapper">
      {children}
    </div>
  );
}
```

Usage:

```typescript
<Wrapper>
  <h1>Welcome to Transflower</h1>
  <p>Learn, Apply and Deploy.</p>
</Wrapper>
```

The Wrapper component provides the container. The parent decides what content goes inside.

## **11. Props vs State**

| Concept      | Props                  | State                       |
| ------------ | ---------------------- | --------------------------- |
| Owned by     | Parent                 | Component managing it       |
| Purpose      | Pass information       | Manage changing data        |
| Modification | Read-only for receiver | Updated using state setters |
| Direction    | Parent to child        | Local to its owner          |
| Example      | Product name           | Cart quantity               |

## **12. TAP practical lab – Product Catalog**

Build a reusable Product Catalog using React and TypeScript.

**Product interface**

```typescript

type Product = {
  id: number;
  name: string;
  price: number;
};
```

**ProductCard component**

```typescript
type ProductCardProps = {product: Product; onAddToCart: (id: number) => void;};

function ProductCard({product,onAddToCart }: ProductCardProps) {

  return (
    <div>
      <h3>{product.name}</h3>

      <p>Price: ₹{product.price}</p>

      <button onClick={() => onAddToCart(product.id)}> Add to Cart </button>
    </div>
  );
}
```

**Parent component**

```typescript
function ProductList() {

  const products: Product[] = [
    { id: 1, name: "Laptop", price: 55000 },
    { id: 2, name: "Mobile", price: 25000 },
    { id: 3, name: "Keyboard", price: 1500 }
  ];

  const handleAddToCart = (id: number) => {
    alert(`Product ${id} added to cart`);
  };

  return (
    <>
      <h2>Product Catalog</h2>

      {products.map(product => (
        <ProductCard key={product.id} product={product} onAddToCart={handleAddToCart} />
      ))}
    </>
  );
}
```

### **Architecture flow**

```plaintext
          ProductList
          (Parent)
              |
              | product
              | onAddToCart
              |
       +------+------+
       |      |      |
       v      v      v
     Card 1  Card 2  Card 3
       |      |      |
       +------+------+
              |
         Add to Cart
              |
              v
       Parent Callback
              |
              v
        Update Cart
```

## **13. Student assessment**

Ask students to explain these concepts without looking at the code:

1. Why are props read-only?
2. How does a child communicate with a parent?
3. What is the difference between a prop and state?
4. Why should we create reusable components?
5. What is the purpose of `children`?
6. Why do we need the `key` prop when rendering lists?
7. How does TypeScript help validate component inputs?

## **Final mentor message**

> Props are not just a mechanism for passing values. They are a component communication contract.
>
> A well-designed component should clearly define what information it needs, what actions it can report, and what responsibilities it owns.

Before creating any React component, ask:

- What data should this component receive?
- What actions should it communicate?
- Can I reuse this component elsewhere?
- Does it own state, or should the parent own it?

**Remember:** Good React architecture begins with good component boundaries.