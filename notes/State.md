# **Transflower Learning – TAP Session Notes**

## **React State – The Component's Personal Memory**

**By Ravi Tambade – Chief Mentor, Transflower Learning**

### **Learning objectives**

By the end of this session, students should understand:

- What state is and why React needs it.
- How `useState()` works.
- How state changes trigger re-rendering.
- Why we should never modify state directly.
- How React schedules state updates.
- The difference between Props and State.
- How to identify the right data for state management.

## **1. State is the component's personal memory**

Imagine a React component as a human being.

A human receives instructions from others but also maintains personal memories.

| Human analogy             | React concept   |
| ------------------------- | --------------- |
| Instructions from manager | Props           |
| Personal memory           | State           |
| Changing your mood        | Updating state  |
| Reacting to a change      | Re-rendering UI |

For example:

- Hunger level
- Step count
- Current mood
- Number of tasks completed

These values can change over time.

Similarly, a React component maintains information that can change during application execution.

**Mentor definition:**

> State is the private, changeable data maintained by a component that influences what the user sees.

## **2. Why does React need state?**

Consider a simple counter application.

A user clicks a button. The displayed number should increase.

Without state, React has no managed way to remember that changing value and trigger the corresponding UI update.

```plaintext
        User
         |
         | Click button
         v
    React Component
         |
         | Update State
         v
    React Re-render
         |
         v
    Updated UI
```

State makes React applications interactive.

## **3. useState – Component's personal notebook**

React provides a hook called `useState()`.

```typescript
import { useState } from "react";

function Counter() {

  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={() => setCount(count + 1)}> Increment</button>
    </div>
  );
}

export default Counter;
```

Let's understand the statement:

```typescript
const [count, setCount] = useState(0);
```

| Part          | Meaning                            |
| ------------- | ---------------------------------- |
| `useState(0)` | Initializes state with zero        |
| `count`       | Current state value                |
| `setCount`    | Function to request a state update |

Think of `count` as the notebook and `setCount` as the pen used to update it.

### **Try the counter**

Interactive counter

# **0**

− Decrease+ IncreaseReset

Each click changes state and updates the displayed value.

## **4. State controls rendering – The mirror effect**

React follows an important principle:

\\[ UI = f(State, Props) \\]

The user interface is calculated from the current state and props.

For example:

```typescript
<p>Count: {count}</p>
```

When the state changes, React renders the component again and updates the necessary parts of the UI.

**Mentor insight:**

> Don't manually manipulate the UI. Change the state, and let React manage the rendering.

## **5. Updating state – Never modify it directly**

Consider this incorrect approach:

```typescript
count = count + 1;
```

Why is this wrong?

Because React does not receive a state update request through this assignment.

Correct approach:

```typescript
setCount(count + 1);
```

When the next value depends on the previous value, prefer the functional updater:

```typescript
setCount(prev => prev + 1);
```

### **Why does this matter?**

1. React manages state updates.
2. React schedules rendering.
3. React can batch multiple updates.
4. React keeps the UI consistent with the state.

Think of the state setter as the official API for changing the component's memory.

## **6. Asynchronous state updates – React is a smart scheduler**

Consider:

```typescript
function handleClick() {

  setCount(count + 1);
  console.log(count);
}
```

Students may expect the console to display the new count immediately.

But the current event handler still sees the state snapshot from the render in which it was created.

React schedules the update and renders with the new value.

### **Example: Updating multiple times**

Suppose the current count is zero.

```typescript
setCount(count + 1);
setCount(count + 1);
setCount(count + 1);
```

All three calls use the same `count` value from the current render. The final count will be one, not three.

Use functional updates instead:

```typescript
setCount(prev => prev + 1);
setCount(prev => prev + 1);
setCount(prev => prev + 1);
```

Now React processes the updates in sequence.

**State update comparison**

**Direct value updates**

# **1**

Three calls using the same old snapshot.

**Functional updates**

# **3**

Each update receives the previous result.

## **7. State in class components**

Earlier React applications commonly used class components.

```javascript
class Counter extends React.Component {

  constructor(props) {
    super(props);

    this.state = {
      count: 0
    };
  }

  increment = () => {
    this.setState({
      count: this.state.count + 1
    });
  };

  render() {
    return (
      <div>
        <h2>{this.state.count}</h2>

        <button onClick={this.increment}>
          Increment
        </button>
      </div>
    );
  }
}
```

In class components:

- State is initialized using `this.state`.
- State updates use `this.setState()`.
- UI is returned from `render()`.

Functional components with hooks are the modern approach, but understanding class components helps students maintain legacy React applications.

## **8. When should you use state?**

Ask three questions before introducing state:

1. Does the value change over time?
2. Does the value affect the UI?
3. Does this component own or manage the value?

If the answers support it, state may be appropriate.

Examples:

| Application requirement | State example                      |
| ----------------------- | ---------------------------------- |
| Counter                 | Current count                      |
| Login form              | Username and password input values |
| Shopping cart           | Cart items                         |
| Product catalog         | Loaded products                    |
| Search                  | Search text                        |
| Dashboard               | Selected date range                |
| Registration            | Form validation errors             |

Not every variable belongs in state. Constants and values that can be calculated from existing props or state usually do not need separate state.

## **9. Props vs State – The mentor's mental model**

| Concept      | Props              | State                     |
| ------------ | ------------------ | ------------------------- |
| Ownership    | Parent provides    | Component manages         |
| Purpose      | Configuration      | Changing application data |
| Modification | Read-only to child | Updated using setter      |
| Analogy      | Instructions       | Personal memory           |
| Example      | Product name       | Cart quantity             |

One important distinction: logged-in user information may be managed by an application-level authentication provider or context, rather than belonging to one individual component.

**Mentor rule:**

> Props configure a component. State powers its interaction.

## **10. Practical TAP lab – Shopping Cart Counter**

Build a small shopping cart component.

Requirements:

- Display product name.
- Display unit price.
- Maintain quantity using state.
- Increment quantity.
- Decrement quantity.
- Prevent quantity from becoming negative.
- Calculate total price dynamically.

Starter code:

```typescript
import { useState } from "react";

function ShoppingCart() {

  const [quantity, setQuantity] = useState(1);

  const price = 500;
  const total = price * quantity;

  return (
    <div>
      <h2>Keyboard</h2>
      <p>Price: ₹{price}</p>
      <button onClick={() => setQuantity(q => Math.max(0, q - 1))}> -</button>
      <span> Quantity: {quantity} </span>
      <button onClick={() => setQuantity(q => q + 1)} > + </button>

      <h3>Total: ₹{total}</h3>
    </div>
  );
}

export default ShoppingCart;
```

### **Architecture flow**

```plaintext
             ShoppingCart
                   |
                   v
             useState(1)
                   |
                   v
             quantity = 1
                   |
          +--------+--------+
          |                 |
          v                 v
       Decrease           Increase
          |                 |
          +--------+--------+
                   |
                   v
             setQuantity()
                   |
                   v
              Re-render
                   |
                   v
          Calculate Total Price
                   |
                   v
             Updated UI
```

## **11. Knowledge check**

**TAP State Quiz**

0/5 answered

**1. What does useState() return?**

A component and props

A state value and setter function

An HTML element



**2. How should React state be updated?**

Direct assignment

Using the state setter

Using document.getElementById



**3. What happens when state is updated?**

React schedules a render

The browser always reloads

The component is deleted



**4. Why use a functional state update?**

To access the previous state reliably

To avoid JSX

To create a new component



**5. Should every variable be stored in state?**

Yes

No



Evaluate my answers

## **Final mentor message**

> A component without state is often just a static presentation. State gives it the ability to remember, react and evolve.

Remember these three principles:

1. State is the component's private, changeable memory.
2. State updates trigger React rendering.
3. Minimal state creates predictable applications.
