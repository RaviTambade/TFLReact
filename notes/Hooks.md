# **Transflower Learning – TAP Session**

## **React Hooks – Understanding useState, useEffect and Component Lifecycle**

Next learning milestone

**From React Components to React Hooks**

### **Learning objectives**

By the end of this session, students should understand:

1. Why React introduced Hooks.
2. What Hooks are and how they work.
3. How `useState()` manages component memory.
4. How `useEffect()` handles side effects.
5. How functional components behave during their lifecycle.
6. How to fetch REST API data using `useEffect()`.
7. How cleanup functions work.

## **1. Why do we need React Hooks?**

Imagine a software company.

Initially, developers build applications using class-based components.

These components have:

- State management through `this.state`.
- Lifecycle methods such as `componentDidMount()`.
- Event handling through class methods.

As applications become complex, managing related logic across multiple lifecycle methods becomes difficult.

React introduced Hooks in version 16.8 to allow functional components to use state and other React capabilities.

**Mentor analogy:**

Think of Hooks as special tools provided to a worker.

A worker (functional component) can use different tools:

| Hook           | Responsibility                   |
| -------------- | -------------------------------- |
| `useState()`   | Maintain memory                  |
| `useEffect()`  | Handle side effects              |
| `useContext()` | Access shared information        |
| `useReducer()` | Manage complex state transitions |
| `useRef()`     | Keep a reference between renders |

Today, we will focus on `useState()` and `useEffect()`.

## **2. What is a React Hook?**

A Hook is a special React function that lets functional components use React features.

Example:

```typescript
import { useState } from "react";

function Counter() {

  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>{count}</h2>

      <button onClick={() => setCount(c => c + 1)}>
        Increment
      </button>
    </div>
  );
}
```

Here, `useState()` is a Hook.

### **Golden rules of Hooks**

1. Call Hooks at the top level of a React component or custom Hook.
2. Do not call Hooks inside loops, conditions or nested functions.
3. Call Hooks only from React function components or custom Hooks.

Why?

React relies on the consistent order of Hook calls to associate state and effects with the correct component.

## **3. useState() – Component's personal memory**

Let's revisit our previous lesson.

Imagine a person maintaining a personal notebook.

- `count` represents the current value.
- `setCount` updates that value.
- `0` represents the initial value.

```typescript
const [count, setCount] = useState(0);
```

### **Practical example: Student attendance counter**

```typescript
import { useState } from "react";

function Attendance() {

  const [present, setPresent] = useState(0);

  return (
    <div>
      <h2>Students Present: {present}</h2>

      <button
        onClick={() => setPresent(p => p + 1)}
      >
        Mark Present
      </button>

      <button
        onClick={() => setPresent(p => Math.max(0, p - 1))}
      >
        Undo
      </button>
    </div>
  );
}

export default Attendance;
```

**Attendance simulator**

# **0**

Students marked present

Mark PresentUndo

**Classroom question:** What happens when `setPresent()` executes?

Expected answer: React schedules a state update, renders the component again and displays the updated attendance count.

## **4. Understanding the React component lifecycle**

Imagine a student joining a college.

There are three important stages:

1. Admission – student enters the college.
2. Academic journey – student participates in activities.
3. Graduation – student leaves the college.

A React component also has a lifecycle.

**React component lifecycle**

1. **Mounting**

   Component is created and inserted into the UI.

   Birth
2. **Updating**

   Component renders again because props or state have changed.

   Growth
3. **Unmounting**

   Component is removed from the UI.

   Departure

In class components, React provides lifecycle methods:

| Lifecycle method         | Purpose                |
| ------------------------ | ---------------------- |
| `componentDidMount()`    | Runs after mounting    |
| `componentDidUpdate()`   | Runs after an update   |
| `componentWillUnmount()` | Cleanup before removal |

In functional components, `useEffect()` handles many of these side-effect scenarios.

## **5. useEffect() – Managing activities outside rendering**

Imagine that a component is a manager.

The manager displays a dashboard but also needs to perform activities:

- Fetch product data from a server.
- Start a timer.
- Subscribe to notifications.
- Update the browser document title.
- Listen for window events.

These are examples of side effects.

React provides `useEffect()` to synchronize a component with external systems.

Basic syntax:

```typescript
useEffect(() => {

  // Side-effect logic

  return () => {
    // Optional cleanup
  };

}, [dependencies]);
```

Let's understand the three important parts:

| Part             | Responsibility                                 |
| ---------------- | ---------------------------------------------- |
| Effect function  | Runs side-effect logic                         |
| Cleanup function | Releases resources or stops synchronization    |
| Dependency array | Determines when the effect must re-synchronize |

## **6. Understanding the dependency array**

This is one of the most important concepts in React.

### **Case 1: No dependency array**

```typescript
useEffect(() => {
  console.log("Effect executed");
});
```

The effect runs after every committed render.

### **Case 2: Empty dependency array**

```typescript
useEffect(() => {
  console.log("Component mounted");
}, []);
```

The effect runs after the initial mount in ordinary production execution.

In development, React Strict Mode may perform an additional setup and cleanup cycle to help detect unsafe effects.

### **Case 3: Dependency array with a value**

```typescript
useEffect(() => {
  console.log("Count changed:", count);
}, [count]);
```

The effect runs after the initial mount and whenever `count` changes.

**Dependency array simulator**

**Choose an effect configuration**

No dependency array

Empty dependency array `[]`

Dependency `[count]`

**Counter value**

# **0**

Change count

**When will the effect run?**\
After the initial mount. Changing count alone does not re-run this effect.

Reset counter

## **7. Practical example – Fetching products from REST API**

Now let's connect React with ASP.NET Core Web API.

Imagine we have a Product Catalog API:

```plaintext
GET http://localhost:5124/api/products
```

Our React component should:

1. Mount.
2. Call the REST API.
3. Receive product data.
4. Store products in state.
5. Re-render the UI.

### **Product interface**

```typescript
type Product = {
  id: number;
  name: string;
  price: number;
};
```

### **ProductList component**

```typescript
import { useEffect, useState } from "react";

type Product = {
  id: number;
  name: string;
  price: number;
};

function ProductList() {

  const [products, setProducts] =
    useState<Product[]>([]);

  const [loading, setLoading] = useState(true);

  const [error, setError] = useState("");

  useEffect(() => {

    async function fetchProducts() {

      try {

        const response = await fetch(
          "http://localhost:5124/api/products"
        );

        if (!response.ok) {
          throw new Error("Unable to fetch products");
        }

        const data: Product[] = await response.json();

        setProducts(data);

      } catch (err) {

        setError(
          err instanceof Error
            ? err.message
            : "Something went wrong"
        );

      } finally {

        setLoading(false);
      }
    }

    fetchProducts();

  }, []);

  if (loading) {
    return <p>Loading products...</p>;
  }

  if (error) {
    return <p>{error}</p>;
  }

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

export default ProductList;
```

### **Understand the execution flow**

```plaintext
        ProductList Component
                 |
                 v
             Mounting
                 |
                 v
           useEffect()
                 |
                 v
          fetchProducts()
                 |
                 v
        ASP.NET Core Web API
                 |
                 v
           JSON Response
                 |
                 v
          setProducts(data)
                 |
                 v
           State Updated
                 |
                 v
            Re-render
                 |
                 v
          Display Products
```

**Mentor insight:** `useEffect()` is not the API itself. It is the mechanism that lets the component synchronize with the external API.

## **8. Cleanup function – Component departure**

Imagine a student attending an online class.

When the student joins, the system starts tracking attendance. When the student leaves, tracking should stop.

Similarly, a React component may create resources that must be cleaned up.

Examples:

- Timers
- Event listeners
- WebSocket subscriptions
- Active network requests

### **Example: Timer**

```typescript
import { useEffect, useState } from "react";

function Timer() {

  const [seconds, setSeconds] = useState(0);

  useEffect(() => {

    const timerId = setInterval(() => {
      setSeconds(s => s + 1);
    }, 1000);

    return () => {
      clearInterval(timerId);
    };

  }, []);

  return <h2>Elapsed: {seconds} seconds</h2>;
}

export default Timer;
```

What happens?

1. Component mounts.
2. Timer starts.
3. Every second, state updates.
4. React renders the updated time.
5. When the component unmounts, cleanup clears the timer.

## **9. Lifecycle mapping – Class components vs Hooks**

| Class lifecycle        | Functional component approach     |
| ---------------------- | --------------------------------- |
| `componentDidMount`    | Effect with `[]`                  |
| `componentDidUpdate`   | Effect with relevant dependencies |
| `componentWillUnmount` | Cleanup returned by effect        |

This is a useful teaching comparison, but it is not a perfect one-to-one mapping. Effects are designed around synchronization with external systems, and their cleanup also runs before an effect re-synchronizes when dependencies change.

## **10. Practical TAP lab – Student Dashboard**

Build a Student Dashboard with the following requirements:

| Feature                   | React concept         |
| ------------------------- | --------------------- |
| Display student name      | Props                 |
| Display attendance count  | `useState`            |
| Fetch student information | `useEffect`           |
| Show loading message      | `useState`            |
| Display API error         | `useState`            |
| Update page title         | `useEffect`           |
| Start session timer       | `useEffect` + cleanup |

Suggested component structure:

```plaintext
src/
 |
 +-- components/
 |    |
 |    +-- StudentProfile.tsx
 |    +-- Attendance.tsx
 |    +-- SessionTimer.tsx
 |
 +-- services/
 |    |
 |    +-- StudentService.ts
 |
 +-- App.tsx
```

### **Student assignment**

Create a dashboard that fetches student records from an ASP.NET Core Web API.

Students must demonstrate:

- Component mounting.
- API invocation.
- State update.
- Re-rendering.
- Dependency management.
- Cleanup when the component unmounts.

## **11. Common mistakes to avoid**

| Mistake                                    | Correct approach                                     |
| ------------------------------------------ | ---------------------------------------------------- |
| Calling Hooks inside `if`                  | Call at component top level                          |
| Updating state directly                    | Use state setter                                     |
| Omitting necessary dependencies            | Include reactive dependencies                        |
| Starting timers without cleanup            | Clear timers                                         |
| Making an infinite effect loop             | Avoid updating dependencies unconditionally          |
| Assuming `useEffect` runs before rendering | Effects run after a commit                           |
| Fetching data directly in render           | Use an appropriate effect or data-fetching mechanism |

## **12. Knowledge check**

**TAP Hooks Quiz**

0/5 answered

**1. What is the primary purpose of useState?**

Manage component state

Navigate between routes

Call REST APIs



**2. When does useEffect with [] normally run?**

After every render

After initial mount

Before component renders



**3. What is the purpose of a cleanup function?**

Create JSX

Release resources and stop synchronization

Update props



**4. Which dependency causes an effect to re-run when count changes?**

[]

[count]

No dependency array



**5. Which React feature lets functional components use state?**

Hooks

HTML attributes

CSS modules



Evaluate answers

## **Final mentor message**

> A React component is not just a function that returns HTML.
>
> It is a living unit of an application. It remembers information, responds to user interactions, synchronizes with external systems and manages its resources.

Remember the three pillars:

- `useState()` – Remember.
- `useEffect()` – Synchronize.
- Cleanup – Release resources.

**The engineering mindset:** Understand when a component is created, how it changes and when it disappears. Once you understand this lifecycle, building real-world React applications becomes much easier.

 

# **Advanced State Management in React**

## **useReducer, Context API and Custom Hooks**


### **1. The Story: From a Personal Notebook to a Centralized Office**

Imagine a college managing 100 students.

Initially, one teacher maintains a notebook containing student information. This works when there are only a few students.

But as the college grows, multiple departments need the same information:

- Attendance department
- Examination department
- Placement department
- Student administration

If every department maintains its own notebook, data becomes inconsistent.

We need a centralized student management system.

React applications face a similar challenge.

- `useState` manages local component state.
- `useReducer` manages complex state transitions.
- Context API shares state across components.
- Custom Hooks encapsulate reusable stateful logic.

Let's understand each concept by building a Student Management Dashboard.

## **2. Understanding useReducer**

`useState` is useful for simple state management.

For example:

```typescript
const [count, setCount] = useState(0);

const increment = () => {
    setCount(count + 1);
};
```

But imagine managing students, attendance, status, and student removal.

There may be several operations affecting the same state.

Instead of writing multiple state setters, we can use `useReducer`.

### **What is a reducer?**

A reducer is a function that accepts:

1. Current state
2. An action

It returns the new state.

```typescript
function reducer(state, action) {
    // Decide how state should change
    return newState;
}
```

**Reducer architecture**

**Component**

User clicks Add Student

**dispatch(action)**

ADD_STUDENT

**Reducer Function**

Old state + Action → New state

**Updated React State**

React re-renders affected UI

### **3. Build a Student Reducer**

First, define our data structure.

```typescript
export interface Student {
    id: number;
    name: string;
    attendance: number;
    status: "Active" | "Inactive";
}
```

Next, define possible actions.

TypeScript supports discriminated unions, which help us describe different action types safely.

```typescript
type StudentAction =
    | {
        type: "ADD_STUDENT";
        payload: Student;
      }
    | {
        type: "REMOVE_STUDENT";
        payload: number;
      }
    | {
        type: "MARK_ATTENDANCE";
        payload: number;
      }
    | {
        type: "UPDATE_STATUS";
        payload: {
            id: number;
            status: "Active" | "Inactive";
        };
      };
```

Now implement the reducer.

```typescript
function studentReducer(
    state: Student[],
    action: StudentAction
): Student[] {

    switch (action.type) {

        case "ADD_STUDENT":
            return [...state, action.payload];

        case "REMOVE_STUDENT":
            return state.filter(
                student => student.id !== action.payload
            );

        case "MARK_ATTENDANCE":
            return state.map(student =>
                student.id === action.payload
                    ? {
                        ...student,
                        attendance: student.attendance + 1
                    }
                    : student
            );

        case "UPDATE_STATUS":
            return state.map(student =>
                student.id === action.payload.id
                    ? {
                        ...student,
                        status: action.payload.status
                    }
                    : student
            );

        default:
            return state;
    }
}
```

**Important:** A reducer should be a pure function. Do not directly modify the existing state, make API calls, or perform other side effects inside it.

### **4. Connect the Reducer with useReducer**

```typescript
import { useReducer } from "react";

const initialStudents: Student[] = [
    {
        id: 1,
        name: "Amit",
        attendance: 80,
        status: "Active"
    },
    {
        id: 2,
        name: "Sneha",
        attendance: 90,
        status: "Active"
    }
];

function StudentDashboard() {

    const [students, dispatch] = useReducer(
        studentReducer,
        initialStudents
    );

    const addStudent = () => {

        const student: Student = {
            id: Date.now(),
            name: "Rahul",
            attendance: 0,
            status: "Active"
        };

        dispatch({
            type: "ADD_STUDENT",
            payload: student
        });
    };

    return (
        <div>
            <h2>Student Dashboard</h2>

            <button onClick={addStudent}>
                Add Student
            </button>

            {students.map(student => (
                <p key={student.id}>
                    {student.name} - {student.attendance}%
                </p>
            ))}
        </div>
    );
}

export default StudentDashboard;
```

Notice this statement:

```typescript
dispatch({
    type: "ADD_STUDENT",
    payload: student
});
```

We are not directly changing the state.

We are requesting the reducer to perform a state transition.

## **5. Understanding Context API**

Now imagine the application has this component hierarchy:

```plaintext
App
 |
 +-- StudentDashboard
      |
      +-- StudentList
      |    |
      |    +-- StudentCard
      |
      +-- AttendanceReport
      |
      +-- PlacementReport
```

Suppose `StudentDashboard` owns the student state.

But `StudentCard`, `AttendanceReport`, and `PlacementReport` all need access to it.

One approach is passing props through every intermediate component.

This is called **prop drilling**.

**Without Context API – Prop Drilling**

App

Pass students as props

StudentDashboard

Pass students again

StudentList

StudentCard

Context API provides a way to share data with components without manually passing props through every level.

**With Context API**

**StudentContext.Provider**

Shared state and dispatch

StudentList

Attendance

Placement

Consumers read the shared context directly.

### **6. Create StudentContext**

Create a file named `StudentContext.tsx`.

```typescript
import {
    createContext,
    useReducer,
    type ReactNode
} from "react";

interface StudentContextType {
    students: Student[];
    dispatch: React.Dispatch<StudentAction>;
}

export const StudentContext =
    createContext<StudentContextType | undefined>(undefined);

interface StudentProviderProps {
    children: ReactNode;
}

export function StudentProvider({
    children
}: StudentProviderProps) {

    const [students, dispatch] = useReducer(
        studentReducer,
        initialStudents
    );

    return (
        <StudentContext.Provider
            value={{ students, dispatch }}
        >
            {children}
        </StudentContext.Provider>
    );
}
```

For this example, keep `Student`, `StudentAction`, `studentReducer`, and `initialStudents` in an imported shared module, such as `studentReducer.ts`.

### **7. Wrap the Application with Provider**

In `App.tsx`:

```typescript
import { StudentProvider } from "./StudentContext";
import StudentList from "./StudentList";

function App() {

    return (
        <StudentProvider>
            <h1>Transflower Student Portal</h1>
            <StudentList />
        </StudentProvider>
    );
}

export default App;
```

Now every descendant of `StudentProvider` can access the student context.

### **8. Consume Context using useContext**

Create `StudentList.tsx`.

```typescript
import { useContext } from "react";
import { StudentContext } from "./StudentContext";

function StudentList() {

    const context = useContext(StudentContext);

    if (!context) {
        throw new Error(
            "StudentList must be inside StudentProvider"
        );
    }

    const { students, dispatch } = context;

    return (
        <div>
            <h2>Student List</h2>

            {students.map(student => (
                <div key={student.id}>
                    <p>
                        {student.name} - {student.attendance}%
                    </p>

                    <button
                        onClick={() =>
                            dispatch({
                                type: "MARK_ATTENDANCE",
                                payload: student.id
                            })
                        }
                    >
                        Mark Attendance
                    </button>
                </div>
            ))}
        </div>
    );
}

export default StudentList;
```

We have now connected:

- `useReducer` – manages state transitions.
- `Context API` – shares state.
- `useContext` – reads shared state.

## **9. Custom Hooks – Reusable React Logic**

Imagine multiple components need access to student information.

Each component repeats this code:

```typescript
const context = useContext(StudentContext);
```

We can encapsulate this logic inside a custom Hook.

A custom Hook is a JavaScript function whose name starts with `use` and which can call other Hooks.

Create `useStudents.ts`:

```typescript
import { useContext } from "react";
import { StudentContext } from "./StudentContext";

export function useStudents() {

    const context = useContext(StudentContext);

    if (!context) {
        throw new Error(
            "useStudents must be used inside StudentProvider"
        );
    }

    return context;
}
```

Now our component becomes simpler.

```typescript
import { useStudents } from "./useStudents";

function StudentList() {

    const { students, dispatch } = useStudents();

    return (
        <div>
            {students.map(student => (
                <p key={student.id}>
                    {student.name}
                </p>
            ))}
        </div>
    );
}
```

The custom Hook hides the context implementation details.

**Engineering principle:** Reuse behavior, not just code.

## **10. Understanding the Three Concepts Together**

| Concept      | Responsibility               | Example              |
| ------------ | ---------------------------- | -------------------- |
| `useState`   | Simple local state           | Search text          |
| `useReducer` | Complex state transitions    | Student records      |
| Context API  | Share data across components | Logged-in user       |
| `useContext` | Consume context              | Read student records |
| Custom Hook  | Encapsulate reusable logic   | `useStudents()`      |

Remember: Context is not automatically a replacement for every state management solution. Use it when multiple components need shared data. For large or highly dynamic applications, consider whether a dedicated state-management library is appropriate.

## **11. Suggested Project Folder Structure**

```plaintext
src/
 |
 +-- components/
 |    +-- StudentList.tsx
 |    +-- StudentCard.tsx
 |    +-- AttendanceReport.tsx
 |
 +-- context/
 |    +-- StudentContext.tsx
 |
 +-- hooks/
 |    +-- useStudents.ts
 |
 +-- reducers/
 |    +-- studentReducer.ts
 |
 +-- models/
 |    +-- Student.ts
 |
 +-- App.tsx
 +-- main.tsx
```

## **12. Practical TAP Lab – Student Management Dashboard**

Hands-on assignment

Build a dashboard using React + TypeScript.

**Business requirements:**

1. Add a new student.
2. Display all students.
3. Mark student attendance.
4. Change student status.
5. Remove a student.
6. Display total student count.
7. Display active and inactive student counts.

**Technical requirements:**

- Use `useReducer` for student state.
- Use Context API to share student data.
- Use a custom Hook named `useStudents()`.
- Use TypeScript interfaces and discriminated union actions.
- Keep reducer functions pure.
- Use immutable state updates.

**Challenge:** Add an ASP.NET Core Web API to persist student information. Use `useEffect` or a service layer for API communication; do not make API calls inside the reducer.

## **13. Knowledge Check**

**1. Which Hook is suitable for managing complex state transitions?**

useEffect

useReducer

useRef

**2. What does dispatch() do?**

Directly modifies state

Sends an action to the reducer

Reloads the application

**3. What problem does Context API help solve?**

Prop drilling

Database normalization

CSS styling

**4. Where should API calls generally happen?**

Inside reducer

Inside a service or effect

Inside a state interface

Check answers

## **14. Ravi Sir's Mentor Message**

Students,

When an application is small, managing state is simple.

But when an application grows, managing data flow becomes an architectural responsibility.

A good software engineer must understand:

- Who owns the data?
- Who can modify the data?
- Who needs to access the data?
- How does data move between components?
- Where should business logic reside?

Don't learn Hooks as isolated functions. Understand the problem each Hook solves.

**Remember this:**

- `useState` – Manage local memory.
- `useReducer` – Control state transitions.
- Context API – Share information.
- Custom Hooks – Reuse behavior.

The objective is not to write more React code. The objective is to build maintainable applications.

 