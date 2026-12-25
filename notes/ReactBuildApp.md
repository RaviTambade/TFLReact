# **Transflower Learning Session**

## **Building a React Application – From Environment Setup to Deployment**

TAP | HANDS-ON SOFTWARE ENGINEERING WORKSHOP

**By Ravi Tambade – Chief Mentor, Transflower Learning**


## **1. Mentor's Opening: Today We Build, Not Just Learn**

I look at my students and say:

> "Today, we are not learning React commands. Today, we are building an application like engineers."

Learning a programming framework is not about memorizing syntax. It is about understanding how different pieces of technology work together to deliver a working product.

Our journey:

```plaintext
Developer Workstation
       |
       v
Environment Setup
       |
       v
Create React Project
       |
       v
Understand Project Structure
       |
       v
Build Components
       |
       v
Apply CSS
       |
       v
Test Application
       |
       v
Production Build
       |
       v
Deploy Application
       |
       v
Maintain & Improve
```

## **2. Phase 1 – Preparing the Development Environment**


Before building a house, we prepare the workbench.

| Tool    | Responsibility                             |
| ------- | ------------------------------------------ |
| Node.js | JavaScript runtime and development tooling |
| npm     | Package manager                            |
| VS Code | Source-code editor                         |
| Browser | Application execution and debugging        |

I explain:

> Node.js is not React. Node.js provides the runtime environment for JavaScript development tools, package management workflows and build processes.

Verify the installation:

```bash
node --version
npm --version
```

## **3. Phase 2 – Creating the React Application**

An important classroom discussion: Create React App is a historical way to bootstrap React projects. For a new React learning project, I recommend introducing Vite.

Create the application:

```bash
npm create vite@latest my-app -- --template react-ts

cd my-app

npm install

npm run dev
```

For students learning JavaScript first, use:

```bash
npm create vite@latest my-app -- --template react
```

Explain each command:

- `npm create vite` – Creates the project.
- `cd my-app` – Enters the project directory.
- `npm install` – Installs dependencies.
- `npm run dev` – Starts the development server.

## **4. Phase 3 – Understanding the Project Structure**

Now I open VS Code and ask:

"Before writing code, do you know where you are standing?"

A typical React TypeScript project:

```plaintext
my-app/
 |
 +-- public/
 |     |
 |     +-- vite.svg
 |
 +-- src/
 |     |
 |     +-- assets/
 |     |
 |     +-- components/
 |     |
 |     +-- App.tsx
 |     |
 |     +-- main.tsx
 |     |
 |     +-- index.css
 |
 +-- index.html
 +-- package.json
 +-- tsconfig.json
 +-- vite.config.ts
```

### **Understand the entry point**

The execution flow is:

```plaintext
index.html
    |
    v
<div id="root"></div>
    |
    v
src/main.tsx
    |
    v
ReactDOM.createRoot()
    |
    v
App.tsx
    |
    v
Child Components
    |
    v
Browser UI
```

Example `main.tsx`:

```typescript
import React from 'react';
import ReactDOM from 'react-dom/client';
import App from './App';
import './index.css';

ReactDOM.createRoot(
  document.getElementById('root')!
).render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
```

**Mentor's observation:**

React does not automatically start executing from App.tsx. The browser loads `index.html`, which loads the JavaScript entry point `main.tsx`, which renders the App component.

## **5. Phase 4 – Building Components**


I tell students:

> "In React, never think only in pages. Think in reusable pieces."

Create `MyComponent.tsx`:

```typescript
function MyComponent() {
    return (
        <div>
            <h1>Hello, Transflower!</h1>
            <p>Welcome to React Learning.</p>
        </div>
    );
}

export default MyComponent;
```

Use it inside `App.tsx`:

```typescript
import MyComponent from './MyComponent';

function App() {
    return (
        <div>
            <h1>My First React Application</h1>
            <MyComponent />
        </div>
    );
}

export default App;
```

Students should understand three things:

1. A component is a JavaScript function.
2. It returns JSX describing the UI.
3. It can be reused in other components.

## **6. Phase 5 – Styling Components**

I ask:

"Sir, where is CSS?"

I explain that React supports different styling approaches.

| Approach        | Purpose                    |
| --------------- | -------------------------- |
| Global CSS      | Application-wide styles    |
| CSS Modules     | Locally scoped class names |
| Inline styles   | Dynamic styling            |
| Bootstrap / MUI | Reusable UI components     |

Example `MyComponent.module.css`:

```css
.container {
    background-color: lightblue;
    padding: 20px;
    border-radius: 10px;
}

.heading {
    color: darkblue;
}
```

Use it:

```typescript
import styles from './MyComponent.module.css';

function MyComponent() {
    return (
        <div className={styles.container}>
            <h2 className={styles.heading}>
                Transflower Learning
            </h2>
        </div>
    );
}

export default MyComponent;
```

## **7. Phase 6 – Testing the Application**


My classroom statement:

> "If you don't test, you don't trust your code."

Introduce:

- Jest or Vitest for test execution.
- React Testing Library for component testing.

Example using Vitest and React Testing Library:

```typescript
import { render, screen } from '@testing-library/react';
import { describe, it, expect } from 'vitest';
import MyComponent from './MyComponent';

describe('MyComponent', () => {

    it('should display welcome message', () => {

        render(<MyComponent />);

        expect(
            screen.getByText('Hello, Transflower!')
        ).toBeInTheDocument();

    });

});
```

Students learn that testing verifies expected application behaviour.

## **8. Phase 7 – Production Build**

Now I explain the difference between development and production.

```bash
npm run dev
```

Development environment.

```bash
npm run build
```

Production build.

```bash
npm run preview
```

Locally preview the production build using Vite.

| Development          | Production               |
| -------------------- | ------------------------ |
| Developer experience | User experience          |
| Debugging support    | Optimized output         |
| Development server   | Deployable static assets |
| Frequent changes     | Release version          |

The production output is typically generated inside the `dist/` directory.

## **9. Phase 8 – Deployment**


I tell students:

> "A project on your laptop is homework. A deployed project is proof."

Possible hosting platforms:

- Vercel
- Netlify
- GitHub Pages

Typical deployment workflow:

```plaintext
Developer
    |
    v
React Source Code
    |
    v
Git Repository
    |
    v
Build Pipeline
    |
    v
Production Assets
    |
    v
Hosting Platform
    |
    v
Live Application
```

## **10. Phase 9 – Maintenance and Continuous Improvement**

A professional developer does not stop after deployment.

Important responsibilities:

- Performance optimization.
- Lighthouse audits.
- Dependency updates.
- Bug fixing.
- Refactoring.
- Accessibility.
- Continuous integration and delivery.

> "Your first version works. Your second version improves. Your third version becomes professional."

## **11. Transflower Practical Assignment**



Hands-on Lab

**Build a Student Management Application**



**Problem statement**

Develop a simple React application that displays and manages student information.

| Feature            | Expected learning    |
| ------------------ | -------------------- |
| Student List       | Components and JSX   |
| Student Details    | Props                |
| Add Student        | State and events     |
| Edit Student       | State updates        |
| Delete Student     | Array filter         |
| Student Navigation | React Router         |
| Student API        | Fetch API            |
| CSS Styling        | Component styling    |
| Testing            | Component behaviour  |
| Deployment         | Production readiness |

### **Student deliverables**

- GitHub repository.
- Working React application.
- Component-based source code.
- Screenshots of application.
- Test evidence.
- Live deployment URL.
- Short technical explanation.

## **12. Mentor's Final Blackboard Message**

# **Building Applications Is an Engineering Journey**

**Environment → Project → Components → Styling → Testing → Build → Deployment → Maintenance**

Remember:

- Tools help you develop.
- Components help you organize.
- State helps you manage change.
- APIs help you integrate.
- Testing helps you build confidence.
- Deployment helps you deliver value.

**Building a React application is not about commands. It is about thinking in components, state, data and flow.**

— Ravi Tambade, Chief Mentor, Transflower Learning

## **Suggested next classroom session**

**Session: React Application Architecture – Understanding Components, Services, Routing and State Management.**

This will connect the individual React concepts to the architecture of a real-world full-stack application.