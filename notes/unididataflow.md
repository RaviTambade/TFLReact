# **TAP React Session: Unidirectional Data Flow – Parent to Child, Child to Parent**


## **1. The story: How does information travel in an organization?**

Imagine Transflower Learning managing a group of students.

The Chief Mentor assigns responsibilities to team leaders. Team leaders distribute work to students. Students complete their tasks and report their progress to their team leaders.

Information travels through a structured communication channel.

React follows a similar approach.

- Parent components own data.
- Child components receive data through props.
- Child components communicate events through callback functions.
- Parent components update state.
- React renders the updated UI.

This architectural principle is called **Unidirectional Data Flow**.

## **2. What is unidirectional data flow?**

Unidirectional means one direction.

In React, data flows from parent components to child components through props.

## **React Data Flow**

**Parent Component**

Owns state and business logic

Props – Data flows down

**Child Component**

Displays data and handles user interaction

Callback – Event notification flows up

**Parent updates state**

Notice something important:

**Data flows downward. Events flow upward.**

The child does not directly modify the parent's state.

## **3. Understanding Props – Parent to Child**

Props are the communication mechanism through which a parent provides information to its child.

Consider this example.

### **Parent component**

```typescript
function Parent() {

    const message = "Welcome to Transflower";

    return (
        <div>
            <Child data={message} />
        </div>
    );
}
```

### **Child component**

```typescript
interface ChildProps {
    data: string;
}

function Child({ data }: ChildProps) {

    return (
        <div>
            <h2>{data}</h2>
        </div>
    );
}
```

What happened?

1. Parent created a message.
2. Parent passed the message through props.
3. Child received the message.
4. Child displayed the message.

The child does not need to know where the message originated.

This is component encapsulation.

## **4. Child to Parent – Callback functions**

Now consider a different situation.

A child component displays a button.

When the student clicks that button, the parent should update its data.

How can the child communicate with the parent?

Through a callback function.

### **Parent component**

```typescript
import { useState } from "react";

function Parent() {

    const [message, setMessage] = useState("Hello Student");

    const updateMessage = () => {
        setMessage("Welcome to React");
    };

    return (
        <div>
            <h2>{message}</h2>

            <Child onUpdate={updateMessage} />
        </div>
    );
}
```

### **Child component**

```typescript
interface ChildProps {
    onUpdate: () => void;
}

function Child({ onUpdate }: ChildProps) {

    return (
        <button onClick={onUpdate}>
            Update Parent Message
        </button>
    );
}
```

### **What happens internally?**

```plaintext
Parent
  |
  | Creates state
  | Creates updateMessage()
  |
  v
Child
  |
  | Receives onUpdate through props
  |
  | User clicks button
  |
  v
Callback invoked
  |
  v
Parent updates state
  |
  v
React re-renders affected UI
```

**Important:** The child invokes a function supplied by the parent. The parent remains responsible for updating its own state.

## **5. Practical example: Student Management Portal**

Let's apply this concept to a real application.

Suppose we have three components:

- `StudentDashboard`
- `StudentList`
- `StudentCard`

The dashboard owns the student collection.

The list displays students.

Each card displays one student's details.

**Component hierarchy**

**StudentDashboard**

Owns students state

**StudentList**

Receives students as props

**StudentCard**

Receives an individual student and callback

### **Step 1: Define the Student model**

```typescript
export interface Student {
    id: number;
    name: string;
    course: string;
}
```

### **Step 2: Create StudentCard**

```typescript
import type { Student } from "./Student";

interface Props {
    student: Student;
    onRemove: (id: number) => void;
}

function StudentCard({ student, onRemove }: Props) {

    return (
        <div>
            <h3>{student.name}</h3>

            <p>Course: {student.course}</p>

            <button onClick={() => onRemove(student.id)}>
                Remove Student
            </button>
        </div>
    );
}

export default StudentCard;
```

### **Step 3: Create StudentList**

```typescript
import type { Student } from "./Student";
import StudentCard from "./StudentCard";

interface Props {
    students: Student[];
    onRemove: (id: number) => void;
}

function StudentList({ students, onRemove }: Props) {

    return (
        <div>
            <h2>Student List</h2>

            {students.map(student => (
                <StudentCard
                    key={student.id}
                    student={student}
                    onRemove={onRemove}
                />
            ))}
        </div>
    );
}

export default StudentList;
```

### **Step 4: Create StudentDashboard**

```typescript
import { useState } from "react";
import type { Student } from "./Student";
import StudentList from "./StudentList";

function StudentDashboard() {

    const [students, setStudents] = useState<Student[]>([
        { id: 1, name: "Rahul", course: ".NET" },
        { id: 2, name: "Priya", course: "Java" },
        { id: 3, name: "Amit", course: "Python" }
    ]);

    const removeStudent = (id: number) => {

        setStudents(prev =>
            prev.filter(student => student.id !== id)
        );
    };

    return (
        <div>
            <h1>Transflower Student Dashboard</h1>

            <p>Total Students: {students.length}</p>

            <StudentList
                students={students}
                onRemove={removeStudent}
            />
        </div>
    );
}

export default StudentDashboard;
```

### **Observe the responsibility of each component**

| Component        | Responsibility               |
| ---------------- | ---------------------------- |
| StudentDashboard | Owns state                   |
| StudentList      | Displays collection          |
| StudentCard      | Displays individual student  |
| onRemove         | Communicates removal request |

Notice that `StudentCard` does not remove a student from the array.

It simply requests the parent to remove that student.

This is predictable data management.

## **6. Lifting State Up**

Now imagine that two components need the same student information.

For example:

- StudentList displays student details.
- StudentSummary displays the total number of students.

Where should the student data live?

If both components maintain separate copies, synchronization becomes difficult.

The solution is called **Lifting State Up**.

Move the shared state into their nearest common parent.

**Before lifting state**

**StudentList**

Own state

**StudentSummary**

Own state

Problem: duplicated and potentially inconsistent data.

**After lifting state**

**StudentDashboard**

Single source of truth

**StudentList**

Receives students

**StudentSummary**

Receives count

Example:

```typescript
function StudentDashboard() {

    const [students, setStudents] = useState<Student[]>([]);

    return (
        <>
            <StudentSummary count={students.length} />

            <StudentList students={students} />
        </>
    );
}
```

Now both components receive information from one common source.

## **7. Components as black boxes**

A good React component should have a clearly defined responsibility.

Think about a television.

You provide input through a remote control. You receive output on the screen. You do not need to understand the internal electronics to use it.

Similarly, a reusable React component should expose a clear interface through props.

Example:

```typescript
interface ButtonProps {
    label: string;
    onClick: () => void;
}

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
<Button
    label="Save Student"
    onClick={handleSave}
/>

<Button
    label="Delete Student"
    onClick={handleDelete}
/>
```

The component does not need to know whether it is being used in a student portal, product catalog or attendance application.

This is the foundation of reusable component design.

## **8. What happens when components become deeply nested?**

Consider this structure:

```plaintext
App
 |
 +-- Dashboard
      |
      +-- StudentSection
            |
            +-- StudentList
                  |
                  +-- StudentCard
```

Suppose `App` owns the current user's information, but `StudentCard` needs it.

We may need to pass props through several intermediate components.

This is called **Prop Drilling**.

For a small application, this is acceptable.

For larger applications, we can use:

- Context API
- `useReducer`
- Redux Toolkit
- Other state management solutions

These tools can help manage shared state while preserving predictable data updates.

However, Context does not mean that data suddenly flows in both directions. Consumers still receive context values and invoke provided update functions.

## **9. Interactive experiment: Parent and Child communication**

Let's observe unidirectional data flow.

**Parent Component**

PARENT STATE

## **Welcome to Transflower**

Student: Rahul

Props passed to child

**Child Component**

CHILD RECEIVES PROPS

**Welcome to Transflower**

Hello, Rahul!

Send update to parentChange student through callback

Callback invoked by child

The buttons simulate child callback requests. The parent owns and updates the state.

## **10. Best practices for unidirectional data flow**

1. Keep state in the component that owns the data.
2. Pass data down through props.
3. Pass callbacks down when children need to request changes.
4. Never directly mutate props.
5. Never directly mutate state.
6. Lift shared state to the nearest common ancestor.
7. Avoid unnecessary prop drilling when Context or another state-management approach is more appropriate.
8. Keep components focused on their responsibilities.

One important distinction: not all state needs to live in a parent. Local UI state, such as whether a dropdown is open, can remain inside the child component.

## **11. TAP Hands-on Lab**

Practical assignment

**Problem statement: Build a Transflower Product Catalog using unidirectional data flow.**

### **Requirements**

Build these components:

```plaintext
App
 |
 +-- ProductDashboard
       |
       +-- ProductSummary
       |
       +-- ProductList
             |
             +-- ProductCard
```

Each product should contain:

```typescript
interface Product {
    id: number;
    name: string;
    price: number;
    category: string;
}
```

### **Functional requirements**

- Parent maintains the product collection.
- ProductList receives products through props.
- ProductCard displays individual products.
- ProductCard contains an Add to Cart button.
- Child invokes a callback when the button is clicked.
- Parent updates cart state.
- ProductSummary displays the cart count.
- Parent can remove products from the catalog.

### **Suggested evaluation**

| Skill                   | Marks   |
| ----------------------- | ------- |
| Component design        | 20      |
| Props communication     | 20      |
| Callback functions      | 20      |
| State management        | 20      |
| Data flow and debugging | 20      |
| **Total**               | **100** |

## **12. Knowledge check**

**Unidirectional Data Flow – Quiz**

**1. In React, which direction do props flow?**

Child to parent

Parent to child

Both directions automatically



**2. How does a child request a parent state update?**

Directly modifies parent state

Uses a callback passed through props

Changes the parent's DOM



**3. What is lifting state up?**

Moving shared state to a common ancestor

Moving state into the database

Moving all state into a child



**4. What is prop drilling?**

Passing props through intermediate components

Updating state directly

Removing props



**5. Should a child directly mutate props?**

Yes

No



Submit answers

## **13. Ravi Sir's Mentor Message**

Students, imagine developing an application where every component independently changes everyone else's data.

What will happen?

- Data becomes unpredictable.
- Debugging becomes difficult.
- Components become tightly coupled.
- Reuse becomes difficult.

Unidirectional data flow solves this architectural problem.

Remember this simple principle:

**Parent owns the data. Child receives the data. Child communicates events. Parent updates the data. React updates the UI.**

This is not just a React programming technique. It is a way of designing predictable software systems.

**Understand the direction of data before writing the components.**

