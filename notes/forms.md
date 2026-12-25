# **TAP React Session: Forms in React – Controlled, Uncontrolled and React Hook Form**


## **1. Understanding the problem: Why do we need forms?**

Imagine we are developing a **Student Registration Portal** for Transflower.

A student visits the portal and enters:

- Student name
- Email address
- Mobile number
- Course selection
- Password

Where should React store this information?

Who is responsible for managing the entered values?

There are three popular approaches:

1. Controlled Components – React manages the form data.
2. Uncontrolled Components – The browser DOM manages the form data.
3. React Hook Form – A library that simplifies form management.

Let's understand each approach.

## **2. Controlled Components – React is in control**

Think of a classroom attendance register.

Whenever a student changes their information, the teacher updates the register. The register always contains the latest information.

In a controlled React component, **React state acts as the register**.

**How controlled forms work**

**User types into input**

**onChange event**

**setState() updates React state**

**React re-renders with the updated value**

### **Example: Student Registration Form**

```typescript
import { useState } from "react";

interface Student {
    name: string;
    email: string;
}

function StudentRegistration() {

    const [student, setStudent] = useState<Student>({
        name: "",
        email: ""
    });

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;

        setStudent(prev => ({...prev,[name]: value}));
    };

    const handleSubmit = (e: React.FormEvent<HTMLFormElement>) => {
        e.preventDefault();
        console.log("Student Details:", student);
    };

    return (
        <form onSubmit={handleSubmit}>

            <h2>Student Registration</h2>

            <label htmlFor="name">Name</label>
            <input id="name"  name="name"  value={student.name}  onChange={handleChange} />

            <br />

            <label htmlFor="email">Email</label>
            <input   id="email" name="email" type="email"  value={student.email} onChange={handleChange} />

            <br />

            <button type="submit"> Register </button>

            <p>Student: {student.name}</p>
            <p>Email: {student.email}</p>

        </form>
    );
}

export default StudentRegistration;
```

### **Important concepts**

| Concept            | Responsibility                |
| ------------------ | ----------------------------- |
| `useState()`       | Stores form data              |
| `value`            | Connects input to React state |
| `onChange`         | Captures user input           |
| `setStudent()`     | Updates state                 |
| `onSubmit`         | Handles submission            |
| `preventDefault()` | Prevents browser page reload  |

**Remember:** A controlled input needs both `value` and `onChange` to keep the input synchronized with React state.

### **Advantages**

- Single source of truth.
- Easy validation.
- Conditional form fields.
- Live preview of entered information.
- Easy integration with API calls.

### **Disadvantages**

- More event-handling code.
- Frequent state updates.
- Large forms may require thoughtful performance optimization.

## **3. Uncontrolled Components – DOM is in control**

Now imagine a student filling out a traditional paper registration form. The student writes information directly on the paper. The teacher reads the form only when the student submits it. This is similar to an uncontrolled component. The browser DOM maintains the input values. React reads them when required using a **ref**.

### **Example: Uncontrolled Student Form**

```typescript
import { useRef } from "react";

function StudentForm() {

    const nameRef = useRef<HTMLInputElement>(null);
    const emailRef = useRef<HTMLInputElement>(null);

    const handleSubmit = ( e: React.FormEvent<HTMLFormElement> ) => {
        e.preventDefault();

        const name = nameRef.current?.value;
        const email = emailRef.current?.value;
        console.log("Name:", name);
        console.log("Email:", email);
    };

    return (
        <form onSubmit={handleSubmit}>

            <h2>Student Registration</h2>
            <label htmlFor="name">Name</label>
            <input id="name" type="text" ref={nameRef} defaultValue="" />
            <br />
            <label htmlFor="email">Email</label>
            <input id="email" type="email" ref={emailRef} defaultValue="" />
            <br />
            <button type="submit"> Register </button>
        </form>
    );
}

export default StudentForm;
```

### **Understanding useRef()**

```typescript
const nameRef = useRef<HTMLInputElement>(null);
```

This creates a reference to an input element.

```typescript
ref={nameRef}
```

React connects the reference to the DOM element.

```typescript
nameRef.current?.value
```

We access the actual value entered by the user.

**Important:** `defaultValue` sets the initial value. Unlike `value`, it does not continuously synchronize the input with React state.

### **Advantages**

- Less state-management code.
- Useful for simple forms.
- Convenient when integrating with libraries that directly manipulate DOM elements.
- Useful for file inputs.

### **Disadvantages**

- Form values are not automatically available in React state.
- Live validation and conditional UI require additional logic.
- Synchronization with other components requires extra work.

## **4. Controlled vs Uncontrolled – Compare the approaches**

| Feature         | Controlled        | Uncontrolled                 |
| --------------- | ----------------- | ---------------------------- |
| Data owner      | React state       | Browser DOM                  |
| Main mechanism  | `useState`        | `useRef`                     |
| Input property  | `value`           | `defaultValue`               |
| Change handling | `onChange`        | Usually not required         |
| Live validation | Straightforward   | Requires additional handling |
| Live preview    | Easy              | Requires reading DOM         |
| Code complexity | More              | Less                         |
| Best suited for | Interactive forms | Simple forms                 |

One important clarification: uncontrolled components are not automatically faster in every application. Performance depends on the form size, rendering strategy and validation requirements.

## **5. React Hook Form – A practical form management library**

As applications grow, managing every input with separate state variables can become repetitive.

Consider a registration form containing 20 fields:

- Personal details
- Education details
- Address
- Skills
- Course selection
- Password

Managing all the fields manually can create considerable boilerplate. This is where **React Hook Form** becomes useful.


### **Install the library**

```bash
npm install react-hook-form
```

### **Example: Registration Form**

```typescript
import { useForm } from "react-hook-form";

interface Student {
    name: string;
    email: string;
}

function StudentRegistration() {

    const {
        register,
        handleSubmit,
        formState: { errors }
    } = useForm<Student>();

    const onSubmit = (data: Student) => {
        console.log("Student Details:", data);
    };

    return (
        <form onSubmit={handleSubmit(onSubmit)}>
            <h2>Student Registration</h2>

            <label>Name</label>
            <input {...register("name", {required: "Name is required"})} />

            {errors.name && (<p>{errors.name.message}</p>)}

            <label>Email</label>
            <input type="email" {...register("email", {required: "Email is required"})} />

            {errors.email && (<p>{errors.email.message}</p>)}
            <button type="submit"> Register</button>
        </form>
    );
}

export default StudentRegistration;
```

### **Understand the important functions**

| Function           | Purpose                          |
| ------------------ | -------------------------------- |
| `useForm()`        | Initializes form management      |
| `register()`       | Registers an input field         |
| `handleSubmit()`   | Validates and handles submission |
| `formState.errors` | Provides validation errors       |
| `watch()`          | Observes field values            |
| `reset()`          | Resets form values               |
| `setValue()`       | Programmatically updates a field |

### **What happens internally?**

```plaintext
User enters information
          |
          v
    Input Fields
          |
          v
   register("name")
          |
          v
    React Hook Form
          |
          v
    Validation
          |
          v
    handleSubmit()
          |
          v
     onSubmit(data)
          |
          v
      REST API
```

React Hook Form commonly uses uncontrolled inputs internally and subscribes to relevant form state changes to reduce unnecessary re-renders. It can also work with controlled third-party components through its `Controller` API.

## **6. Connecting React Forms with ASP.NET Core Web API**

Let's connect our registration form to the backend.

The architecture:

```plaintext
StudentRegistration.tsx
          |
          | Form submission
          v
     React Service
          |
          | HTTP POST + JSON
          v
  ASP.NET Core Web API
          |
          v
  Student Controller
          |
          v
  Student Service
          |
          v
      Database
```

### **React service**

```typescript
interface Student {
    name: string;
    email: string;
}

export async function registerStudent(
    student: Student
) {
    const response = await fetch("http://localhost:5124/api/students",
        {
            method: "POST",
            headers: {"Content-Type": "application/json" },
            body: JSON.stringify(student)
        }
    );

    if (!response.ok) {
        throw new Error("Student registration failed");
    }

    return response.json();
}
```

### **Invoke the service from a form**

```typescript
const handleSubmit = async ( e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();

    try {
        const result = await registerStudent(student);
        console.log("Registration successful", result);
    }
    catch (error) {
        console.error(error);
    }
};
```

In a production application, also maintain loading, success and error states, validate data on the server, and configure CORS appropriately.

## **7. When should we use each approach?**

| Scenario                     | Recommended approach          |
| ---------------------------- | ----------------------------- |
| Simple login form            | Controlled or React Hook Form |
| Student registration         | Controlled or React Hook Form |
| Large multi-section form     | React Hook Form               |
| Live search box              | Controlled                    |
| File upload                  | Uncontrolled with `useRef`    |
| Third-party DOM-based widget | Often uncontrolled            |
| Complex validation           | React Hook Form               |

There is no rule that every React form must use the same approach.

Choose based on the form's behavior, complexity and integration requirements.

## **8. TAP Hands-on Lab: Build Student Registration**

Practical assignment

**Problem statement:** Build a Student Registration module for the Transflower Student Management Portal.

### **Requirements**

1. Capture student name.
2. Capture email address.
3. Capture mobile number.
4. Select a programming course: .NET, Java or Python.
5. Select gender.
6. Accept terms and conditions.
7. Validate mandatory fields.
8. Submit student details to ASP.NET Core Web API.
9. Display registration success or failure.
10. Reset the form after successful registration.

### **Suggested component structure**

```plaintext
src/
 |
 +-- components/
 |     |
 |     +-- StudentRegistration.tsx
 |     +-- FormInput.tsx
 |     +-- FormSelect.tsx
 |
 +-- models/
 |     |
 |     +-- Student.ts
 |
 +-- services/
       |
       +-- StudentService.ts
```

### **Suggested development sprints**

| Sprint   | Task                        |
| -------- | --------------------------- |
| Sprint 1 | Build form UI               |
| Sprint 2 | Implement controlled inputs |
| Sprint 3 | Implement validation        |
| Sprint 4 | Integrate REST API          |
| Sprint 5 | Test and demonstrate        |

### **Assessment rubric**

| Assessment area                  | Marks   |
| -------------------------------- | ------- |
| Form UI and structure            | 10      |
| State management                 | 20      |
| Input validation                 | 20      |
| Event handling                   | 15      |
| API integration                  | 25      |
| Error handling and demonstration | 10      |
| **Total**                        | **100** |

## **9. Knowledge check**

**React Forms – Quick Quiz**

0/4 answered

**1. Who manages the form value in a controlled component?**

Browser DOM

React state

Database



**2. Which Hook is commonly used to access an uncontrolled input?**

useEffect

useMemo

useRef



**3. Which property initializes an uncontrolled input?**

defaultValue

value

setValue



**4. What does register() do in React Hook Form?**

Creates a database table

Registers an input field

Navigates to a route



Check answers

## **10. Ravi Sir's Mentor Message**

A form is not just a collection of text boxes.

It is a communication bridge between a user and an application.

When a student enters information, React must capture it, validate it, manage it and eventually send it to the backend.

Understand the responsibility of each layer:

- **HTML** provides the form structure.
- **DOM** maintains browser input elements.
- **React state** manages application data.
- **Hooks** help manage component behavior.
- **React Hook Form** simplifies complex form management.
- **ASP.NET Core Web API** processes submitted information.
- **Database** persists business records.

Don't just learn how to create input fields. Learn how information travels through the application.

**Fundamentals before frameworks. Architecture before implementation.**

