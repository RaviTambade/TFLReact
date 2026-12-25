# **TAP React Session: Component Lifecycle and Rendering**

## **1. The story: A component has a life of its own**

Imagine a student joining Transflower's Student Management Portal.

The student goes through different stages:

1. Registration – Student enters the system.
2. Profile updates – Student information changes.
3. Logout or account removal – Student leaves the system.

A React component also goes through similar stages.

In React, we commonly describe these stages using three lifecycle concepts:

- **Mounting** – Component is created and added to the UI.
- **Updating** – Component re-renders because its state or props changed.
- **Unmounting** – Component is removed from the UI.

## **React Component Lifecycle**

1. **Mounting**

   Component enters the UI for the first time.

   Created
2. **Updating**

   Component renders again when relevant state or props change.

   Re-rendered
3. **Unmounting**

   Component is removed from the UI.

   Removed

## **2. What is rendering?**

Rendering means React calculates what the UI should look like based on the component's current props and state.

Consider this component:

```typescript
function Welcome() {
    return <h1>Welcome to Transflower</h1>;
}
```

React renders this component and displays the heading.

Now consider a stateful component:

```typescript
import { useState } from "react";

function Counter() {

    const [count, setCount] = useState(0);

    return (
        <div>
            <h2>Count: {count}</h2>

            <button onClick={() => setCount(count + 1)}>
                Increment
            </button>
        </div>
    );
}
```

When the user clicks the button:

1. `setCount()` requests a state update.
2. React schedules a re-render.
3. React executes the component function again.
4. React calculates the updated UI.
5. React commits the necessary DOM changes.

**Important:** A re-render does not mean React destroys the entire DOM and creates it again. React reconciles the new result with the previous one and applies the necessary updates.

## **3. The React rendering process**

Think of React as an architect.

The architect first prepares a new design, compares it with the existing building plan, and then coordinates the required changes.

React follows a similar process.

**State or Props Change**

**Trigger Render**

**Render Phase**

React calculates the next UI.

**Commit Phase**

React applies necessary DOM changes.

**Browser Displays Updated UI**

There is one more important stage: effects such as `useEffect` run after the relevant commit.

## **4. Understanding lifecycle in class components**

Before React Hooks were introduced, developers commonly used class component lifecycle methods.

You will still encounter these methods in legacy applications.

| Lifecycle stage | Class lifecycle method   |
| --------------- | ------------------------ |
| Mounting        | `constructor()`          |
| Mounting        | `render()`               |
| Mounting        | `componentDidMount()`    |
| Updating        | `render()`               |
| Updating        | `componentDidUpdate()`   |
| Unmounting      | `componentWillUnmount()` |

### **Example: Class component**

```typescript
import React from "react";

interface Props {
    name: string;
}

class Student extends React.Component<Props> {

    componentDidMount() {
        console.log("Student component mounted");
    }

    componentDidUpdate() {
        console.log("Student component updated");
    }

    componentWillUnmount() {
        console.log("Student component removed");
    }

    render() {
        return <h2>Student: {this.props.name}</h2>;
    }
}
```

This example is useful for understanding older React applications.

Modern React development generally uses functional components and Hooks.

## **5. Lifecycle using useEffect**

The `useEffect` Hook allows functional components to synchronize with external systems.

Examples include:

- Fetching data from an API.
- Setting up a timer.
- Subscribing to events.
- Connecting to an external service.
- Cleaning up resources.

### **Basic syntax**

```typescript
useEffect(() => {

    // Effect setup

    return () => {
        // Cleanup
    };

}, [dependencies]);
```

Let's understand the dependency array.

### **Case 1: No dependency array**

```typescript
useEffect(() => {
    console.log("Effect after every commit");
});
```

The effect runs after every committed render.

### **Case 2: Empty dependency array**

```typescript
useEffect(() => {
    console.log("Effect after initial mount");

    return () => {
        console.log("Cleanup on unmount");
    };

}, []);
```

The effect runs after the initial mount.

Its cleanup runs when the component unmounts. In development Strict Mode, React may also perform an extra setup-cleanup cycle to help detect unsafe effects.

### **Case 3: Dependency array with a value**

```typescript
useEffect(() => {
    console.log("Count changed:", count);

}, [count]);
```

The effect runs after the initial mount and again whenever `count` changes.

**Remember the dependency rules**

| Dependency array | Effect behavior                    |
| ---------------- | ---------------------------------- |
| Not provided     | After every commit                 |
| `[]`             | After mount                        |
| `[count]`        | After mount and when count changes |

## **6. Practical example: Student Dashboard lifecycle**

Let's build a component that displays a student's information.

```typescript
import { useEffect, useState } from "react";

function StudentDashboard() {

    const [count, setCount] = useState(0);

    useEffect(() => {

        console.log("Dashboard mounted");

        return () => {
            console.log("Dashboard unmounted");
        };

    }, []);

    useEffect(() => {

        console.log("Count updated:", count);

    }, [count]);

    return (
        <div>
            <h2>Student Dashboard</h2>

            <p>Activity Count: {count}</p>

            <button onClick={() => setCount(prev => prev + 1)}>
                Update Activity
            </button>
        </div>
    );
}

export default StudentDashboard;
```

What happens?

1. Component mounts.
2. React renders the dashboard.
3. React commits the DOM changes.
4. The first effect runs.
5. User clicks Update Activity.
6. State changes.
7. React renders and commits the updated UI.
8. The count effect runs.

## **7. Understanding cleanup – Why is it important?**

Imagine a dashboard displaying a clock.

We create a timer using `setInterval()`.

If we do not stop that timer when the component is removed, it may continue running unnecessarily.

### **Example: Timer component**

```typescript
import { useEffect, useState } from "react";

function Timer() {

    const [seconds, setSeconds] = useState(0);

    useEffect(() => {

        const timerId = setInterval(() => {
            setSeconds(prev => prev + 1);
        }, 1000);

        return () => {
            clearInterval(timerId);
            console.log("Timer stopped");
        };

    }, []);

    return (
        <h2>Elapsed: {seconds} seconds</h2>
    );
}

export default Timer;
```

The cleanup function stops the timer.

Other examples of cleanup:

| Setup                | Cleanup                        |
| -------------------- | ------------------------------ |
| `setInterval()`      | `clearInterval()`              |
| `addEventListener()` | `removeEventListener()`        |
| WebSocket connection | Close connection               |
| Subscription         | Unsubscribe                    |
| Fetch request        | Abort request when appropriate |

**Mentor's point:** Every resource you start should have a clear lifecycle and cleanup strategy.

## **8. Mounting and unmounting through conditional rendering**

Let's understand this with a practical React application.

```typescript
import { useState } from "react";
import StudentDashboard from "./StudentDashboard";

function App() {

    const [visible, setVisible] = useState(true);

    return (
        <div>

            <button onClick={() => setVisible(prev => !prev)}>
                Show / Hide Dashboard
            </button>

            {visible && <StudentDashboard />}

        </div>
    );
}

export default App;
```

When `visible` is true, the dashboard is mounted.

When `visible` becomes false, React unmounts the dashboard and runs its effect cleanup.

When `visible` becomes true again, React mounts a new instance of the component.

## **9. React rendering vs browser DOM manipulation**

Connect today's lesson with our previous DOM session.

| Vanilla JavaScript          | React                          |
| --------------------------- | ------------------------------ |
| `document.getElementById()` | Usually state-driven rendering |
| `element.textContent`       | JSX expressions                |
| `addEventListener()`        | `onClick`, `onChange`          |
| Manual DOM updates          | React reconciliation           |
| Manual cleanup              | Effect cleanup                 |

React uses the browser DOM, but normally you describe the desired UI rather than manually changing DOM elements.

One more concept: React uses component identity, type and position (and keys in lists) to determine whether component state should be preserved or reset. Changing a component's `key` can intentionally reset its state.

## **10. Interactive classroom experiment**

Let's simulate a dashboard that can be mounted, updated and unmounted.

**Student Dashboard Lifecycle Simulator**

Dashboard status

Mounted

**Welcome, TAP Student!**

# **0**

Activity count

Update dashboard

Unmount dashboardReset count

Observe how hiding and showing a component changes its mounted state. This is a conceptual simulation of React lifecycle behavior.

Notice that mounting a new component instance initializes its local state again. In our simulator, the counter is held by the parent, so its value survives hiding and showing the dashboard.

## **11. TAP practical assignment**

Hands-on lab

**Problem statement: Build a Student Activity Dashboard.**

Requirements:

1. Display student name and course.
2. Show activity counter.
3. Increment activity on button click.
4. Fetch student information from ASP.NET Core API when the dashboard mounts.
5. Show loading and error messages.
6. Stop any running timer when the dashboard unmounts.
7. Display a message when the student changes course.

Suggested component structure:

```plaintext
src/
 |
 +-- components/
 |     |
 |     +-- StudentDashboard.tsx
 |     +-- ActivityCounter.tsx
 |     +-- Timer.tsx
 |
 +-- services/
 |     |
 |     +-- StudentService.ts
 |
 +-- App.tsx
```

### **Assessment questions**

1. What is the difference between rendering and mounting?
2. When does React execute an effect?
3. Why is cleanup necessary?
4. What happens when a component is conditionally removed?
5. What is the difference between `componentDidMount()` and `useEffect(() => {}, [])`?
6. Why should API calls not be placed directly inside the component body?

## **12. Common mistakes to avoid**

| Mistake                                  | Correct approach                                        |
| ---------------------------------------- | ------------------------------------------------------- |
| Calling API directly during every render | Use an effect or an appropriate data-fetching mechanism |
| Forgetting timer cleanup                 | Return cleanup from the effect                          |
| Making the effect callback `async`       | Define and invoke an async function inside it           |
| Missing dependencies                     | Include reactive values used by the effect              |
| Updating state during render             | Update state in event handlers or appropriate effects   |
| Assuming every render changes the DOM    | React commits only necessary changes                    |

A note about the final point: effects are not a replacement for event handlers. If an action is caused by a button click, perform that action in the event handler rather than trying to infer it through an effect.

## **13. Knowledge check**

**React Lifecycle – Quick Quiz**

**1. What does mounting mean?**

Component is removed

Component enters the UI

Component is hidden



**2. Which method is used for cleanup in useEffect?**

return cleanup function

componentDidMount

render



**3. What triggers a re-render?**

Only DOM changes

State or relevant props/context updates

Only CSS changes



**4. What happens when a component is conditionally removed?**

It is unmounted

It is permanently deleted from source code

It becomes a class component



**5. Why do we use clearInterval()?**

To render JSX

To stop a running timer

To update props



Submit answers

## **14. Ravi Sir's Mentor Message**

A React component is not just a function returning HTML.

It is a unit of UI that participates in a rendering system.

Understand its life:

- It is created.
- It renders.
- It responds to changes.
- It synchronizes with external systems.
- It cleans up resources.
- It is eventually removed.

When you understand the component lifecycle, you start understanding how a real React application behaves.

**Don't just write components. Understand their behavior.**

 