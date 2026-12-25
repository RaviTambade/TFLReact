# **TAP React Session: DOM Manipulation – From JavaScript to React**

**By Ravi Tambade – Chief Mentor, Transflower Learning**



JavaScript Fundamentals

React Architecture



## **1. Understanding the DOM**

Before learning React, every student should understand the DOM.

Imagine a web browser as a theatre.

- HTML defines the stage structure.
- CSS defines the appearance of the stage.
- JavaScript controls what happens on the stage.
- DOM represents the actual structure that JavaScript can interact with.

**DOM stands for Document Object Model.**

It is a programming interface that represents an HTML document as a tree of objects called nodes.

Consider this HTML:

```html
<html>
  <body>
    <h1 id="title">Welcome to Transflower</h1>

    <div id="container">
      <p>Learning JavaScript</p>
      <button>Click Me</button>
    </div>
  </body>
</html>
```

The browser represents it approximately as follows:

## **DOM Tree**

**document**

**html**

**body**

**h1**

id="title"

"Welcome to Transflower"

**div**

id="container"

**p + button**

Conceptual DOM tree – elements contain other elements and text nodes.

The browser builds this tree after parsing HTML.

JavaScript can access and manipulate these objects.

## **2. Selecting HTML elements**

Before modifying an element, we must locate it.

Think of this as finding a particular student in a classroom.

JavaScript provides several selection methods.

| Method                     | Purpose                            |
| -------------------------- | ---------------------------------- |
| `getElementById()`         | Finds an element by ID             |
| `getElementsByClassName()` | Finds elements by class            |
| `getElementsByTagName()`   | Finds elements by tag              |
| `querySelector()`          | Finds the first CSS selector match |
| `querySelectorAll()`       | Finds all CSS selector matches     |

### **Example**

```html
<h1 id="title">Welcome</h1>

<p class="message">Hello Student</p>
<p class="message">Welcome to TAP</p>
```

```javascript
const title = document.getElementById("title");

const message = document.querySelector(".message");

const messages = document.querySelectorAll(".message");

console.log(title);
console.log(message);
console.log(messages);
```

**Important distinction:**

- `getElementsByClassName()` returns a live `HTMLCollection`.
- `getElementsByTagName()` returns a live `HTMLCollection`.
- `querySelectorAll()` returns a static `NodeList`.

A live collection reflects relevant DOM changes automatically. A static NodeList does not update its membership after the query.

## **3. Manipulating element content**

Suppose we want to change a heading dynamically.

HTML:

```html
<h1 id="title">Welcome</h1>
```

JavaScript:

```javascript
const title = document.getElementById("title");

title.textContent = "Welcome to Transflower";
```

Two important properties are:

| Property      | Purpose                      |
| ------------- | ---------------------------- |
| `textContent` | Reads or changes text        |
| `innerHTML`   | Reads or changes HTML markup |

Example:

```javascript
title.textContent = "Hello Students";

title.innerHTML = "<span>Welcome Students</span>";
```

Security reminder

Avoid inserting untrusted user input using `innerHTML`. It can create cross-site scripting (XSS) vulnerabilities. Prefer `textContent` for plain text.

## **4. Manipulating attributes**

HTML elements have attributes such as:

- id
- class
- href
- src
- disabled
- type

JavaScript can modify these attributes.

```html
<input id="username" type="text">
```

```javascript
const input = document.getElementById("username");

input.setAttribute("placeholder", "Enter username");

const type = input.getAttribute("type");

console.log(type);

input.removeAttribute("placeholder");
```

Example: disable a button.

```javascript
const button = document.getElementById("submit");

button.setAttribute("disabled", "true");
```

For boolean DOM properties, direct property assignment is often clearer:

```javascript
button.disabled = true;
```

## **5. Manipulating CSS styles**

JavaScript can dynamically change the appearance of HTML elements.

```javascript
const title = document.getElementById("title");

title.style.color = "red";

title.style.backgroundColor = "yellow";

title.style.fontSize = "30px";
```

A better approach for reusable styling is CSS class manipulation.

```css
.highlight {
    color: white;
    background-color: blue;
    padding: 10px;
}
```

```javascript
title.classList.add("highlight");

title.classList.remove("highlight");

title.classList.toggle("highlight");
```

This separates styling from JavaScript logic.

## **6. Creating and inserting elements**

Suppose we want to add a new student to a student list.

HTML:

```html
<ul id="students">
    <li>Rahul</li>
    <li>Priya</li>
</ul>
```

JavaScript:

```javascript
const list = document.getElementById("students");

const newStudent = document.createElement("li");

newStudent.textContent = "Amit";

list.appendChild(newStudent);
```

Result:

```plaintext
Students
   |
   +-- Rahul
   |
   +-- Priya
   |
   +-- Amit
```

Other useful methods:

```javascript
parent.appendChild(element);

parent.insertBefore(newElement, referenceElement);

element.remove();
```

Modern JavaScript also supports `append()`, `prepend()`, `before()` and `after()`.

## **7. Removing elements**

Suppose a student withdraws from a course.

We want to remove that student from the displayed list.

```javascript
const student = document.getElementById("student1");

student.remove();
```

The older approach:

```javascript
student.parentNode.removeChild(student);
```

Both can remove the element, but `remove()` is simpler.

## **8. Event handling**

An event represents an action or occurrence.

Examples:

- Button click
- Mouse movement
- Keyboard input
- Form submission
- Page loading

JavaScript uses `addEventListener()` to respond to events.

```html
<button id="myButton">Click Me</button>
```

```javascript
const button = document.getElementById("myButton");

button.addEventListener("click", function () {
    alert("Button clicked!");
});
```

We can also remove an event listener.

```javascript
function handleClick() {
    alert("Button clicked!");
}

button.addEventListener("click", handleClick);

button.removeEventListener("click", handleClick);
```

Notice that we pass the function reference, not a new function call.

## **9. Traversing the DOM**

DOM traversal means navigating through the document tree.

Imagine a family tree:

- Parent
- Children
- Siblings

The DOM has similar relationships.

```html
<div id="parent">
    <p id="child1">Student One</p>
    <p id="child2">Student Two</p>
</div>
```

```javascript
const child = document.getElementById("child1");

console.log(child.parentElement);

console.log(child.nextElementSibling);

console.log(child.previousElementSibling);
```

Important properties:

| Property                 | Meaning                               |
| ------------------------ | ------------------------------------- |
| `parentNode`             | Parent node                           |
| `parentElement`          | Parent element                        |
| `childNodes`             | All child nodes, including text nodes |
| `children`               | Child elements only                   |
| `nextElementSibling`     | Next sibling element                  |
| `previousElementSibling` | Previous sibling element              |
| `firstElementChild`      | First child element                   |
| `lastElementChild`       | Last child element                    |

# **10. The important question: What happens when we start using React?**

This is where the lesson becomes interesting.

In traditional JavaScript, we directly manipulate the DOM.

For example:

```javascript
document.getElementById("title").textContent =
    "Welcome to React";
```

But in React, we generally do not manipulate the DOM directly to update application UI.

**React manages the UI based on component state and props.**

Consider the difference.

**Traditional JavaScript**

User clicks button

`addEventListener()`

`document.getElementById()`

`element.textContent = "..."`

Direct DOM manipulation

**React**

User clicks button

`onClick`

`setState()`

React renders the updated UI

Declarative UI

### **Example: JavaScript DOM manipulation**

```html
<h1 id="title">Welcome</h1>

<button id="button">Change Title</button>

<script>
    const button = document.getElementById("button");

    button.addEventListener("click", function () {
        document.getElementById("title").textContent =
            "Hello React";
    });
</script>
```

### **The same functionality using React**

```typescript
import { useState } from "react";

function App() {

    const [title, setTitle] = useState("Welcome");

    return (
        <div>
            <h1>{title}</h1>

            <button onClick={() => setTitle("Hello React")}>
                Change Title
            </button>
        </div>
    );
}

export default App;
```

The output is the same, but the programming model is different.

In traditional JavaScript, we tell the browser exactly which DOM element to change.

In React, we tell React what the UI should look like for the current state. React handles the necessary DOM updates.

## **11. Does React completely eliminate DOM manipulation?**

No.

React still uses the browser DOM to display the application.

However, React recommends that we let React manage the DOM for normal UI updates.

There are legitimate situations where direct DOM access is useful:

- Focusing an input field.
- Scrolling an element into view.
- Measuring element dimensions.
- Integrating third-party JavaScript libraries.
- Accessing browser APIs.

For such situations, React provides `useRef`.

### **Example: Focus an input field**

```typescript
import { useRef } from "react";

function SearchBox() {

    const inputRef = useRef<HTMLInputElement>(null);

    const handleFocus = () => {
        inputRef.current?.focus();
    };

    return (
        <div>
            <input
                ref={inputRef}
                placeholder="Search student"
            />

            <button onClick={handleFocus}>
                Focus Search Box
            </button>
        </div>
    );
}

export default SearchBox;
```

Here React is not using state to change the input value. We are accessing a real DOM element for a specific purpose.

**Mentor's distinction:**

- `useState` – Manage application data and UI state.
- `useRef` – Keep a reference to a DOM element or mutable value without triggering a re-render.

# **12. Practical TAP Lab: Student Management DOM vs React**

Hands-on assignment

**Problem statement:** Build a student list using two different approaches.

### **Part A – Vanilla JavaScript**

Implement:

1. Select an HTML element using `getElementById()`.
2. Add a new student using `createElement()`.
3. Remove a student using `remove()`.
4. Change a heading using `textContent`.
5. Handle a button click using `addEventListener()`.

### **Part B – React**

Implement the same functionality using:

1. `useState()` to store student names.
2. `map()` to display students.
3. `onClick` to add a student.
4. `filter()` to remove a student.
5. React state updates to refresh the UI.

### **Expected React component**

```typescript
import { useState } from "react";

function StudentList() {

    const [students, setStudents] = useState([
        "Rahul",
        "Priya",
        "Amit"
    ]);

    const addStudent = () => {
        setStudents(prev => [...prev, "Sneha"]);
    };

    const removeStudent = (name: string) => {
        setStudents(prev =>
            prev.filter(student => student !== name)
        );
    };

    return (
        <div>
            <h2>Student Management</h2>

            <button onClick={addStudent}>
                Add Student
            </button>

            {students.map((student, index) => (
                <p key={`${student}-${index}`}>
                    {student}
                    <button onClick={() => removeStudent(student)}>
                        Remove
                    </button>
                </p>
            ))}
        </div>
    );
}

export default StudentList;
```

For a production list, use unique student IDs rather than array indexes or names as identity.

## **13. Knowledge check**

**DOM and React – Quick Quiz**

**1. What does DOM stand for?**

Data Object Management

Document Object Model

Dynamic Object Module



**2. Which method selects the first matching CSS selector?**

querySelector()

querySelectorAll()

getElementsByClassName()



**3. Which property changes plain text content?**

innerHTML

textContent

classList



**4. Which React Hook is useful for focusing an input?**

useEffect only

useState

useRef



**5. What is React's preferred approach for normal UI updates?**

Direct DOM manipulation

Update state and render UI

Use document.getElementById()



Submit answers

## **14. Ravi Sir's Mentor Message**

Students, understanding DOM manipulation is important even when you are working with React.

Why?

Because React does not replace the browser. React works with the browser's DOM.

When you understand JavaScript, HTML, CSS, events and the DOM, you understand what React is trying to simplify.

Think about this progression:

```plaintext
HTML
 |
 v
DOM
 |
 v
JavaScript
 |
 v
DOM Manipulation
 |
 v
React Components
 |
 v
State Management
 |
 v
Modern Web Application
```

**Do not become a framework-dependent developer. Become a software engineer who understands what happens underneath the framework.**
 