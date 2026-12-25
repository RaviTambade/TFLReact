# **TAP React Learning – Handling Keyboard and Mouse Events**

## **Making React Components Interactive**

**By Ravi Tambade – Chief Mentor, Transflower Learning**

### **1. The Story: Events Are How Users Communicate with Applications**

Imagine a student using the Transflower Student Management Portal.

The student performs different actions:

- Clicks the Login button.
- Moves the mouse over a menu.
- Types a username.
- Presses Enter to submit a form.
- Presses Escape to close a dialog.
- Double-clicks a student record.

How does the application understand these actions?

Through **events**.

An event is an occurrence or action that the application can respond to.

In React, we attach event handlers to JSX elements to respond to user interactions.

Think about it this way:

| Real-world interaction   | React event    |
| ------------------------ | -------------- |
| Press a button           | `onClick`      |
| Move mouse over a button | `onMouseEnter` |
| Move mouse away          | `onMouseLeave` |
| Type something           | `onChange`     |
| Press a keyboard key     | `onKeyDown`    |
| Release a key            | `onKeyUp`      |
| Submit a form            | `onSubmit`     |

## **2. Understanding React Event Handling**

Consider a simple button.

```typescript
function App() {

    function handleClick() {
        alert("Welcome to Transflower!");
    }

    return (
        <button onClick={handleClick}>
            Click Me
        </button>
    );
}

export default App;
```

Understand these three things:

1. `handleClick` is a JavaScript function.
2. `onClick` is a React event handler prop.
3. React invokes the function when the user clicks the button.

**Important distinction:**

```typescript
onClick={handleClick}    // Correct
```

```typescript
onClick={handleClick()}  // Usually incorrect for event handling
```

The first passes a function reference. The second calls the function immediately during rendering.

## **3. Handling Mouse Events**

Mouse events allow us to respond to mouse interactions.

Common React mouse event handlers:

| Event           | Meaning                    |
| --------------- | -------------------------- |
| `onClick`       | Mouse click                |
| `onDoubleClick` | Double click               |
| `onMouseEnter`  | Pointer enters element     |
| `onMouseLeave`  | Pointer leaves element     |
| `onMouseDown`   | Mouse button pressed       |
| `onMouseUp`     | Mouse button released      |
| `onMouseMove`   | Pointer moves over element |

### **Example: Mouse interaction**

```typescript
function MouseEventsExample() {

    function handleClick() {
        alert("Button clicked!");
    }

    function handleMouseEnter() {
        console.log("Mouse entered the button");
    }

    function handleMouseLeave() {
        console.log("Mouse left the button");
    }

    return (
        <div>
            <button
                onClick={handleClick}
                onMouseEnter={handleMouseEnter}
                onMouseLeave={handleMouseLeave}
            >
                Hover and Click Me
            </button>
        </div>
    );
}
```

### **Classroom discussion**

**Student:** Sir, can one button have multiple event handlers?

**Mentor:** Yes. A button can respond to clicks, pointer entry, mouse movement and many other events.

### **Practical example: Product Card**

Imagine a retail application.

When the user moves the mouse over a product, we want to highlight it.

```typescript
import { useState } from "react";

function ProductCard() {

    const [isHovered, setIsHovered] = useState(false);

    return (
        <div
            onMouseEnter={() => setIsHovered(true)}
            onMouseLeave={() => setIsHovered(false)}
            style={{
                padding: "20px",
                border: "1px solid gray",
                backgroundColor: isHovered ? "lightyellow" : "white"
            }}
        >
            <h3>Laptop</h3>
            <p>Price: ₹55000</p>

            <button>Add to Cart</button>
        </div>
    );
}
```

Here we combine:

- Mouse events
- React state
- Conditional styling

This is how interactive UI behavior is created.

## **4. Handling Keyboard Events**

Keyboard events allow applications to respond to key presses.

Common events:

- `onKeyDown`
- `onKeyUp`

`onKeyPress` is deprecated in modern browser event handling. Prefer `onKeyDown` for detecting key presses.

### **Example: Detect keyboard input**

```typescript
import { useState } from "react";

function KeyboardEventsExample() {

    const [key, setKey] = useState("");

    function handleKeyDown(
        event: React.KeyboardEvent<HTMLInputElement>
    ) {
        setKey(event.key);

        console.log("Pressed key:", event.key);
    }

    return (
        <div>
            <h2>Keyboard Events</h2>

            <input
                type="text"
                placeholder="Press any key"
                onKeyDown={handleKeyDown}
            />

            <p>Last pressed key: {key}</p>
        </div>
    );
}

export default KeyboardEventsExample;
```

### **Understanding event.key**

The `event.key` property tells us which key was pressed.

| Key pressed | `event.key`    |
| ----------- | -------------- |
| A           | `"a"` or `"A"` |
| Enter       | `"Enter"`      |
| Escape      | `"Escape"`     |
| Space       | `" "`          |
| Arrow Up    | `"ArrowUp"`    |
| Backspace   | `"Backspace"`  |

### **Example: Submit using Enter**

```typescript
import { useState } from "react";

function LoginExample() {

    const [username, setUsername] = useState("");

    function handleKeyDown(
        event: React.KeyboardEvent<HTMLInputElement>
    ) {

        if (event.key === "Enter") {
            alert(`Welcome ${username}`);
        }
    }

    return (
        <div>
            <input
                value={username}
                onChange={e => setUsername(e.target.value)}
                onKeyDown={handleKeyDown}
                placeholder="Enter username"
            />
        </div>
    );
}
```

**Mentor's observation:** Keyboard events are especially useful in search boxes, login forms, menus, dialogs and accessibility features.

## **5. Combining Mouse and Keyboard Events**

Real applications need to respond to multiple forms of interaction.

Let's create a small interactive component.

```typescript
import { useState } from "react";

function CombinedEventsExample() {

    const [text, setText] = useState("");
    const [message, setMessage] = useState("");

    function handleClick() {
        setMessage("Button clicked!");
    }

    function handleKeyDown(
        event: React.KeyboardEvent<HTMLInputElement>
    ) {

        if (event.key === "Enter") {
            setMessage("Enter key pressed!");
        }
    }

    return (
        <div>

            <button onClick={handleClick}>
                Click Me
            </button>

            <input
                value={text}
                onChange={e => setText(e.target.value)}
                onKeyDown={handleKeyDown}
                placeholder="Type something"
            />

            <p>{message}</p>

            <p>You typed: {text}</p>

        </div>
    );
}

export default CombinedEventsExample;
```

Here we use three event handlers:

- `onClick`
- `onChange`
- `onKeyDown`

Notice that `onChange` handles changes in the input value. `onKeyDown` handles keyboard actions.

## **6. Understanding the React Event Object**

Whenever an event occurs, React provides an event object to the handler.

React uses `SyntheticEvent` to provide a consistent event interface.

Example:

```typescript
function EventObjectExample() {

    function handleClick(
        event: React.MouseEvent<HTMLButtonElement>
    ) {

        console.log("Event type:", event.type);

        console.log("Target:", event.target);

        console.log("Current target:", event.currentTarget);
    }

    return (
        <button onClick={handleClick}>
            Click Me
        </button>
    );
}
```

Important properties:

| Property                  | Meaning                               |
| ------------------------- | ------------------------------------- |
| `event.type`              | Event type                            |
| `event.target`            | Actual element where event originated |
| `event.currentTarget`     | Element whose handler is executing    |
| `event.key`               | Keyboard key                          |
| `event.preventDefault()`  | Prevent default browser action        |
| `event.stopPropagation()` | Stop event bubbling                   |

### **target versus currentTarget**

This is an important concept.

Consider:

```typescript
function ParentExample() {

    function handleClick(
        event: React.MouseEvent<HTMLDivElement>
    ) {
        console.log("Target:", event.target);
        console.log("Current:", event.currentTarget);
    }

    return (
        <div onClick={handleClick}>
            <button>Click Child</button>
        </div>
    );
}
```

When the button is clicked:

- `event.target` refers to the button.
- `event.currentTarget` refers to the parent `div`.

Why?

Because the click originates on the button and bubbles up to the parent.

## **7. Event Bubbling and Event Delegation**

Imagine a family.

A child performs an action. The information reaches the parent, and the parent can respond.

DOM events often behave similarly.

This process is called **event bubbling**.

```plaintext
       Parent DIV
           |
           |
       Child BUTTON
           |
       User clicks
           |
           v
      Event originates
           |
           v
       Child handler
           |
           v
       Parent handler
```

Example:

```typescript
function EventBubblingExample() {

    function handleParentClick() {
        console.log("Parent clicked");
    }

    function handleChildClick() {
        console.log("Child clicked");
    }

    return (
        <div onClick={handleParentClick}>

            <button onClick={handleChildClick}>
                Click Me
            </button>

        </div>
    );
}
```

Clicking the button invokes the child handler and then the parent handler through bubbling.

### **Stop event propagation**

Sometimes we don't want the event to reach the parent.

```typescript
function ChildExample() {

    function handleChildClick(
        event: React.MouseEvent<HTMLButtonElement>
    ) {

        event.stopPropagation();

        console.log("Child clicked");
    }

    return (
        <div onClick={() => console.log("Parent clicked")}>

            <button onClick={handleChildClick}>
                Click Me
            </button>

        </div>
    );
}
```

Now the button click does not bubble to the parent `div`.

React implements event delegation internally for many events, so developers usually attach handlers to JSX elements rather than manually registering a separate browser event listener on every element.

## **8. Preventing Default Browser Behavior**

Some browser events have default behavior.

Examples:

- Submitting a form reloads or navigates the page.
- Clicking a link navigates to another location.
- Pressing certain keys can trigger browser behavior.

We can prevent the default behavior using:

```typescript
event.preventDefault();
```

### **Example: Form submission**

```typescript
function FormExample() {

    function handleSubmit(
        event: React.FormEvent<HTMLFormElement>
    ) {

        event.preventDefault();

        alert("Form submitted using React!");
    }

    return (
        <form onSubmit={handleSubmit}>

            <input
                type="text"
                placeholder="Enter name"
            />

            <button type="submit">
                Submit
            </button>

        </form>
    );
}
```

Why do we use `preventDefault()`?

Because we want React to handle the submission instead of allowing the browser's normal form navigation behavior.

## **9. A Practical TAP Lab – Interactive Student Portal**

Let's combine our learning.

**Business requirement:** Create an interactive student search panel.

Features:

1. Enter a student's name.
2. Press Enter to search.
3. Click Search to search.
4. Display the search message.
5. Clear the search using a button.

```typescript
import { useState } from "react";

function StudentSearch() {

    const [name, setName] = useState("");
    const [message, setMessage] = useState("");

    function searchStudent() {

        if (name.trim() === "") {
            setMessage("Please enter a student name");
            return;
        }

        setMessage(`Searching for ${name}...`);
    }

    function handleKeyDown(
        event: React.KeyboardEvent<HTMLInputElement>
    ) {

        if (event.key === "Enter") {
            searchStudent();
        }
    }

    function clearSearch() {
        setName("");
        setMessage("");
    }

    return (
        <div>

            <h2>Student Search</h2>

            <input
                value={name}
                onChange={e => setName(e.target.value)}
                onKeyDown={handleKeyDown}
                placeholder="Enter student name"
            />

            <button onClick={searchStudent}>
                Search
            </button>

            <button onClick={clearSearch}>
                Clear
            </button>

            <p>{message}</p>

        </div>
    );
}

export default StudentSearch;
```

This component combines keyboard events, mouse events and React state.

## **10. Interactive Classroom Demonstration**

Try this small example to understand how React responds to keyboard and mouse interactions.

**React Event Playground**

Type something and press Enter

Click MeClear

Mouse interaction areaMove your pointer over this area and click it.Pointer is outside the area

Event result:

Waiting for an interaction...

Experiment: type text, press Enter, click buttons and observe the result.

## **11. Common Mistakes to Avoid**

| Mistake                                             | Correct approach                                |
| --------------------------------------------------- | ----------------------------------------------- |
| `onClick={handleClick()}`                           | `onClick={handleClick}`                         |
| Using `onKeyPress`                                  | Prefer `onKeyDown`                              |
| Forgetting `preventDefault()` in form submission    | Prevent unwanted browser navigation             |
| Modifying state directly in event handlers          | Use state setters                               |
| Ignoring TypeScript event types                     | Use `React.MouseEvent` or `React.KeyboardEvent` |
| Attaching keyboard handlers to unfocusable elements | Use inputs, buttons or appropriate `tabIndex`   |

**Accessibility reminder:** Don't make an application dependent only on mouse events. Native buttons, links and form controls already support keyboard interaction. Use semantic HTML and ensure custom interactive elements can be reached and operated by keyboard.

## **12. Knowledge Check**

1. What is the difference between `onClick` and `onDoubleClick`?
2. What is the purpose of `onMouseEnter`?
3. What does `event.key` return?
4. What is the difference between `event.target` and `event.currentTarget`?
5. What does `event.preventDefault()` do?
6. What is event bubbling?
7. Why is `onKeyPress` not recommended for modern React applications?

## **13. Mentor's Closing Message**

Students,

A software application is not just a collection of screens.

It is an interactive system.

Users communicate with applications through mouse clicks, keyboard input, touch interactions and form submissions.

React gives us a consistent way to respond to those interactions.

Remember:

- Events capture user actions.
- Event handlers execute application logic.
- State remembers application changes.
- React updates the UI.

**Think beyond the button. Understand the complete interaction.**

The next time you build a React component, ask yourself:

"What can the user do here, and how should my application respond?"

That is the beginning of interactive application engineering.

 