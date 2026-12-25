# **TAP React Session: Component Communication in React**

**Topic:** How React Components Share Data, Events and Responsibilities\
**By Ravi Tambade – Chief Mentor, Transflower Learning**

## **1. Introduction: Why do components communicate?**

Imagine we are developing a **Student Management Portal**.

The application has several components:

- `StudentDashboard`
- `StudentList`
- `StudentCard`
- `StudentSearch`
- `StudentSummary`
- `StudentRegistration`

Each component has a different responsibility. However, they need to work together.

For example:

1. The Dashboard needs to send student information to StudentList.
2. StudentCard needs to inform Dashboard when a student is removed.
3. StudentSearch needs to communicate the selected search criteria.
4. StudentSummary needs to display the latest student count.
5. StudentRegistration needs to notify Dashboard when a new student is registered.

This introduces an important React concept: **Component Communication**.

> Components are independent building blocks, but they collaborate to create an application.

## **2. Different communication patterns**

**React Component Communication**

**Parent Component**

Owns shared state and coordinates communication

**Child A**

Receives props

**Child B**

Receives props

Child A can send events through a callback. The parent updates state and Child B receives the updated data.

| Communication pattern                    | Common React solution         |
| ---------------------------------------- | ----------------------------- |
| Parent → Child                           | Props                         |
| Child → Parent                           | Callback functions            |
| Sibling → Sibling                        | Common parent                 |
| Flexible layout                          | Component composition         |
| Deep component tree                      | Context API                   |
| Complex shared state                     | Redux, Zustand, etc.          |
| Independent event publishers/subscribers | Event emitter (special cases) |

Let's understand each pattern with practical examples.

## **3. Parent-to-Child communication – Props**

**Scenario:** The Dashboard wants to display a welcome message inside a child component.

Think of a manager giving instructions to an employee.

The manager owns the information and passes it to the employee.

```typescript
function Parent() {
    const message = "Welcome to Transflower";

    return <Child message={message} />;
}

function Child({ message }: { message: string }) {
    return <h2>{message}</h2>;
}

export default Parent;
```

**Execution flow:**

```plaintext
Parent Component
       |
       | message="Welcome to Transflower"
       |
       v
Child Component
       |
       v
Display Message
```

Important points:

- Props are inputs to a component.
- Props are read-only.
- The parent decides what data to pass.
- The child should not directly modify its props.

**Mentor's question:** Can a child component change the parent's variable directly?

No. React follows one-way data flow. The child can request a change through a callback.

## **4. Child-to-Parent communication – Callback functions**

**Scenario:** A student clicks the Remove button on a StudentCard. The Dashboard must remove that student.

The child does not directly modify the parent's state. Instead, it calls a function received through props.

```typescript
import { useState } from "react";

function Parent() {

    const [message, setMessage] = useState("");

    const handleChildClick = (data: string) => {
        setMessage(data);
    };

    return (
        <div>
            <h2>Parent Component</h2>

            <Child onSend={handleChildClick} />

            <p>Message from Child: {message}</p>
        </div>
    );
}

function Child({ onSend }: {
    onSend: (data: string) => void
}) {

    return (
        <button onClick={() => onSend("Hello Parent!")}>
            Send Message
        </button>
    );
}

export default Parent;
```

**Execution flow:**

```plaintext
Parent
  |
  | passes callback
  v
Child
  |
  | user clicks button
  v
onSend("Hello Parent!")
  |
  v
Parent callback executes
  |
  v
Parent state updates
  |
  v
React re-renders UI
```

Notice the important design principle:

**Data flows down. Events flow up.**

## **5. Sibling-to-Sibling communication – Parent as mediator**

**Scenario:** StudentSearch and StudentList are siblings.

StudentSearch selects a student name. StudentList must display matching records.

Should StudentSearch directly access StudentList?

No. Their common parent should coordinate the communication.

```typescript
import { useState } from "react";

function Parent() {

    const [data, setData] = useState("");

    return (
        <div>
            <h2>Student Dashboard</h2>

            <ChildA onDataChange={setData} />

            <ChildB data={data} />
        </div>
    );
}

function ChildA({
    onDataChange
}: {
    onDataChange: (value: string) => void
}) {

    return (
        <button onClick={() => onDataChange("React Student")}>
            Select Student
        </button>
    );
}

function ChildB({ data }: { data: string }) {

    return <p>Selected Student: {data}</p>;
}

export default Parent;
```

**Architecture:**

```plaintext
              Parent
           (Shared State)
             /       \
            /         \
           v           v
       Child A       Child B
       (Sender)      (Receiver)
           |
           |
       Callback
           |
           v
      Parent updates state
           |
           v
       Child B receives
       updated props
```

This pattern is called **Lifting State Up**.

Whenever multiple components need the same data, move that shared state to their nearest common ancestor.

## **6. Component Composition – Using children**

Sometimes a component does not need to know exactly what content it will display.

It simply provides a reusable layout.

Think of a picture frame. The frame does not decide which photograph you put inside it.

```typescript
import type { ReactNode } from "react";

function Wrapper({ children }: {
    children: ReactNode
}) {

    return (
        <div className="wrapper">
            {children}
        </div>
    );
}

function App() {

    return (
        <Wrapper>
            <h2>Transflower Learning</h2>
            <p>Learn. Apply. Build. Deploy.</p>
        </Wrapper>
    );
}

export default App;
```

Here, `children` represents the JSX content placed between the opening and closing `Wrapper` tags.

**Where is composition useful?**

- Layout components
- Cards
- Modals
- Dialog boxes
- Reusable panels
- Dashboard sections

Composition helps us build reusable UI without creating unnecessary inheritance relationships.

## **7. Context API – Sharing data across components**

Consider this component hierarchy:

```plaintext
App
 |
 +-- Header
 |     |
 |     +-- UserProfile
 |
 +-- Dashboard
       |
       +-- StudentList
              |
              +-- StudentCard
```

Suppose `App` owns the logged-in user's information, and `StudentCard` needs the user's role.

Passing props through every intermediate component can become cumbersome.

This problem is called **Prop Drilling**.

### **Solution: Context API**

Context allows a component to provide information to descendants without manually passing props through every intermediate level.

```typescript
import {
    createContext,
    useContext,
    useState,
    type ReactNode
} from "react";

const UserContext = createContext<string>("Guest");

function App() {

    const [user, setUser] = useState("Ravi");

    return (
        <UserContext.Provider value={user}>
            <Dashboard />
        </UserContext.Provider>
    );
}

function Dashboard() {
    return <StudentList />;
}

function StudentList() {
    return <StudentCard />;
}

function StudentCard() {

    const user = useContext(UserContext);

    return <h3>Welcome, {user}</h3>;
}

export default App;
```

**Execution flow:**

```plaintext
App
 |
 | UserContext.Provider
 | value = "Ravi"
 |
 v
Dashboard
 |
 v
StudentList
 |
 v
StudentCard
 |
 | useContext(UserContext)
 |
 v
Displays "Welcome, Ravi"
```

The `StudentCard` can access the provided value without receiving it as a prop from `Dashboard` or `StudentList`.

**When should we use Context?**

- Logged-in user information
- Theme settings
- Language preferences
- Shared application configuration
- Data used by many components

Remember: Context is not automatically a replacement for every state management solution. Keep local state local when possible.

## **8. State Management Libraries**

As an application grows, managing shared state through many parent-child relationships can become difficult.

Consider an e-commerce application:

- Product Catalog
- Shopping Cart
- Checkout
- Customer Profile
- Order History
- Wishlist

Several components may need access to the same application state.

State management libraries provide structured ways to manage that shared state.

**Popular React state management solutions**

[GitHub - reduxjs/redux: A JS library for predictable global state management · GitHub](https://images.openai.com/static-rsc-4/d2E-1xTqupUqGPf3SiGvJi73KAFEBi_8wismqqKa4fNXP4Izx39-lUEOrHyMjVpnJdOg6gs_eFmxjV0XGiFun8qGrLhNu6APptpiJ7oALPlUqNkr3CfwB6nDszDdddjO6dlsuX7nr3zrZl0syFcP7wL64Cd9iMOS6WaHl2j7ZsQ?purpose=inline)

**Redux Toolkit**

Centralized state, reducers, actions and predictable updates.

[Top Five Lightweight State Management Libraries for React](https://images.openai.com/static-rsc-4/0AFtWNJeioqbQjjAzG7LvX1_sPwIaUEG7oMZULI-ruYRc8bfxyoSO8K1XG1jrHtlfvRfwhDuc2pxeKsFVXvKPCaObcT6dRkQM1lxnr6qmGEzrSIG_kK0171CUVMnqO0TPkeFwdjoWJMXi4QRNhlRklI7zv9GtHctvj-lFJl_jG8?purpose=inline)

**Zustand**

Lightweight shared state using stores and Hooks.

[Библиотека MobX | Технологии](https://images.openai.com/static-rsc-4/nM8jaEp4a6DDi2bwsOJpNmSpbWQ-59suvltBmGu8xpPtX4F_TYOBtavypJ1kddZcRESCdx9Yla4Hy1_fHqsG-2bB75083F10qqgOlRvbk4FdxSWdyLqiaHnW-zhKHZVpdEWsG7KoNVcE6e7EP18OkBOe36mPxGTrQRD8Gg9lxTg?purpose=inline)

**MobX**

Observable state and reactive updates.

### **Simple Redux-style flow**

```plaintext
React Component
      |
      | dispatch(action)
      v
Redux Store
      |
      v
Reducer
      |
      v
New State
      |
      v
React Components
      |
      v
Updated UI
```

For modern Redux applications, Redux Toolkit is the recommended approach rather than writing the older manual Redux boilerplate shown in many tutorials.

## **9. Event Emitter – Publish and Subscribe**

There is another communication pattern called **Publish–Subscribe**.

Imagine a college announcement system.

- The college office publishes an announcement.
- Students who subscribed to announcements receive it.
- The office does not need to know every individual student.

In React, event emitter libraries can implement a similar pattern.

Example using `eventemitter3`:

```bash
npm install eventemitter3
```

Create `eventBus.ts`:

```typescript
import EventEmitter from "eventemitter3";

const eventBus = new EventEmitter();

export default eventBus;
```

Publisher component:

```typescript
import eventBus from "./eventBus";

function Publisher() {

    const publishMessage = () => {
        eventBus.emit("student-update", "New Student Added");
    };

    return (
        <button onClick={publishMessage}>
            Publish
        </button>
    );
}

export default Publisher;
```

Subscriber component:

```typescript
import { useEffect, useState } from "react";
import eventBus from "./eventBus";

function Subscriber() {

    const [message, setMessage] = useState("");

    useEffect(() => {

        const handleUpdate = (data: string) => {
            setMessage(data);
        };

        eventBus.on("student-update", handleUpdate);

        return () => {
            eventBus.off("student-update", handleUpdate);
        };

    }, []);

    return <p>{message}</p>;
}

export default Subscriber;
```

Important points:

- `emit()` publishes an event.
- `on()` subscribes to an event.
- `off()` removes the subscription.
- Cleanup is essential to avoid stale subscriptions and memory leaks.

Use event emitters selectively. For ordinary React UI communication, props, callbacks, state and Context are usually simpler and easier to maintain.

## **10. Comparison: Which approach should we choose?**

| Requirement                    | Recommended approach        |
| ------------------------------ | --------------------------- |
| Parent sends data to child     | Props                       |
| Child sends data to parent     | Callback props              |
| Siblings share data            | Lift state to common parent |
| Reusable layout                | Composition                 |
| Deeply nested shared data      | Context API                 |
| Complex application-wide state | Redux Toolkit / Zustand     |
| Decoupled event notifications  | Event emitter               |

## **11. Practical TAP Lab – Student Management Portal**

Hands-on assignment

**Problem statement:** Build a Student Management Portal using React and TypeScript.

The portal should contain:

- `StudentDashboard`
- `StudentSearch`
- `StudentList`
- `StudentCard`
- `StudentSummary`
- `StudentRegistration`

### **Expected architecture**

```plaintext
                 App
                  |
                  v
          StudentDashboard
                  |
        +---------+---------+
        |         |         |
        v         v         v
     Search     Summary   Registration
        |                   |
        |                   | onStudentAdded()
        |                   |
        v                   v
          StudentDashboard
                  |
                  v
             StudentList
                  |
             StudentCard
                  |
             onRemove(id)
                  |
                  v
          StudentDashboard
```

### **Student model**

```typescript
export interface Student {
    id: number;
    name: string;
    course: string;
    email: string;
}
```

### **Tasks**

1. Dashboard maintains the student collection using `useState`.
2. StudentSearch sends the search text to Dashboard using a callback.
3. Dashboard passes filtered students to StudentList.
4. StudentList passes individual student objects to StudentCard.
5. StudentCard sends the selected student ID to Dashboard through `onRemove`.
6. StudentRegistration sends new student details to Dashboard.
7. StudentSummary displays the total student count.

**Expected learning:** Students should demonstrate all three fundamental patterns: props, callbacks and lifting state up.

## **12. Knowledge Check**

**React Communication Quiz**

0/5 answered

**1. How does a parent send data to a child?**

Callback

Props

Event emitter



**2. How does a child request a parent state update?**

Modify parent variable

Use a callback passed through props

Change the parent's DOM



**3. How should two sibling components share state?**

Directly access each other

Use a common parent

Use document.getElementById



**4. What problem does Context help reduce?**

Prop drilling

API latency

CSS duplication



**5. What should a subscriber do when it unmounts?**

Publish another event

Remove its event listener

Clear all application state



Submit answers

## **13. Mentor's closing message**

Students, remember one important thing.

A React application is not just a collection of independent components. It is a collection of collaborating components.

A good software engineer understands:

- Who owns the data?
- Who can modify the data?
- Who needs to receive the data?
- How should an event travel?
- Where should shared state live?

When you understand these questions, you can design scalable component architectures instead of simply writing JSX.

> **Props carry information. Callbacks communicate intentions. State maintains truth. Context shares information. Architecture brings everything together.**

The objective is not to learn every library. The objective is to understand the communication problem and choose the simplest appropriate solution.

**Next TAP learning milestone:** React Performance Optimization – `React.memo`, `useMemo`, `useCallback`, component re-rendering and avoiding unnecessary renders in large React applications.