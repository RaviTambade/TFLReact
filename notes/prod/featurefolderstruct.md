# **TAP Learning Session: React + TypeScript – Production Application Architecture**

## **1. The story: From a small application to a real product**

Imagine we start building a Student Management Portal.

Initially, it has only three components:

- `App.tsx`
- `StudentList.tsx`
- `StudentForm.tsx`

Everything looks simple.

But the application grows. We add authentication, courses, attendance, assessments, mentor dashboards, reports and administration.

Suddenly, developers struggle to find files. Changes in one module break another. Components become tightly coupled.

**The problem is no longer writing components. The problem is organizing the software.**

A production application needs architecture that helps multiple developers work independently without losing control of the system.

## **2. Two ways to organize React projects**

### **A. Type-based folder structure**

```plaintext
src/
  components/
  services/
  hooks/
  models/
  pages/
```

This is easy to understand in a small application. But as the application grows, related files become scattered across folders.

### **B. Feature-based folder structure**

```plaintext
src/
  features/
    students/
    courses/
    attendance/
    assessments/
    authentication/
  shared/
  app/
```

Here, files are grouped according to business capabilities.

For example, everything related to students lives inside `features/students`.

**Mentor's observation:** Organize code around business features, not merely around file extensions.

## **3. Recommended production folder structure**

Let's design the structure for our Transflower Student Management Portal.

```plaintext
src/
│
├── app/
│   ├── App.tsx
│   ├── router.tsx
│   ├── providers/
│   │   └── AppProviders.tsx
│   └── layouts/
│       ├── PublicLayout.tsx
│       └── DashboardLayout.tsx
│
├── features/
│   ├── auth/
│   │   ├── api/
│   │   │   └── authApi.ts
│   │   ├── components/
│   │   │   └── LoginForm.tsx
│   │   ├── hooks/
│   │   ├── pages/
│   │   │   └── LoginPage.tsx
│   │   └── types.ts
│   │
│   ├── students/
│   │   ├── api/
│   │   │   └── studentApi.ts
│   │   ├── components/
│   │   │   ├── StudentList.tsx
│   │   │   └── StudentForm.tsx
│   │   ├── hooks/
│   │   ├── pages/
│   │   │   └── StudentsPage.tsx
│   │   └── types.ts
│   │
│   ├── courses/
│   ├── attendance/
│   └── assessments/
│
├── shared/
│   ├── components/
│   ├── hooks/
│   ├── services/
│   │   └── apiClient.ts
│   ├── types/
│   └── utils/
│
└── main.tsx
```

## **4. Understand the dependency direction**

Think of each feature as a department in an organization.

The Student department owns student-related operations. The Attendance department owns attendance-related operations. Common facilities are provided by the shared layer.

```plaintext
                 React Application
                        |
              +---------+---------+
              |         app       |
              | Router, Providers|
              | Layouts           |
              +---------+---------+
                        |
          +-------------+-------------+
          |             |             |
       Students       Courses      Attendance
          |             |             |
          +-------------+-------------+
                        |
                     shared
             API Client, UI, Utilities
                        |
                 ASP.NET Core API
```

Architecture guidelines:

1. A feature can use shared components and services.
2. A feature should own its business-specific components and API functions.
3. Avoid importing another feature's private implementation details.
4. Keep API communication separate from UI rendering.
5. Avoid creating abstractions before they solve a real problem.

## **5. Reusable layouts with React Router**

Suppose students, mentors and administrators all use the same dashboard shell.

We don't want to repeat the header and sidebar on every page.

**DashboardLayout.tsx**

```typescript
import { Outlet } from "react-router-dom";

export default function DashboardLayout() {
    return (
        <div className="dashboard">

            <header>
                <h2>Transflower Portal</h2>
            </header>

            <div className="dashboard-body">

                <aside>
                    <nav>
                        <p>Dashboard</p>
                        <p>Students</p>
                        <p>Courses</p>
                        <p>Attendance</p>
                    </nav>
                </aside>

                <main>
                    <Outlet />
                </main>

            </div>

        </div>
    );
}
```

`Outlet` is the placeholder where React Router renders the matching child route.

**router.tsx**

```typescript
import {
    createBrowserRouter,
    Navigate
} from "react-router-dom";

import DashboardLayout from "./layouts/DashboardLayout";
import LoginPage from "../features/auth/pages/LoginPage";
import StudentsPage from "../features/students/pages/StudentsPage";
import CoursesPage from "../features/courses/pages/CoursesPage";

export const router = createBrowserRouter([
    {
        path: "/login",
        element: <LoginPage />
    },
    {
        path: "/dashboard",
        element: <DashboardLayout />,
        children: [
            {
                index: true,
                element: <Navigate to="students" replace />
            },
            {
                path: "students",
                element: <StudentsPage />
            },
            {
                path: "courses",
                element: <CoursesPage />
            }
        ]
    }
]);
```

The hierarchy looks like this:

```plaintext
/dashboard
    |
    +-- DashboardLayout
            |
            +-- Header
            +-- Sidebar
            |
            +-- Outlet
                  |
                  +-- StudentsPage
                  +-- CoursesPage
```

The layout stays mounted while the child page changes.

In a production application, protect the dashboard routes using the authentication and authorization mechanism we studied earlier. The backend must still enforce permissions.

## **6. Route-based code splitting**

Imagine our application has 20 pages.

Should the browser download all 20 pages when the user first opens the application?

Not necessarily.

We can load a page when the user navigates to it. This is called **lazy loading** or route-based code splitting.

```typescript
import { lazy, Suspense } from "react";
import { createBrowserRouter } from "react-router-dom";

import DashboardLayout from "./layouts/DashboardLayout";

const StudentsPage = lazy(
    () => import("../features/students/pages/StudentsPage")
);

const CoursesPage = lazy(
    () => import("../features/courses/pages/CoursesPage")
);

export const router = createBrowserRouter([
    {
        path: "/dashboard",
        element: <DashboardLayout />,
        children: [
            {
                path: "students",
                element: (
                    <Suspense fallback={<p>Loading students...</p>}>
                        <StudentsPage />
                    </Suspense>
                )
            },
            {
                path: "courses",
                element: (
                    <Suspense fallback={<p>Loading courses...</p>}>
                        <CoursesPage />
                    </Suspense>
                )
            }
        ]
    }
]);
```

**What happens?**

1. React loads the application shell.
2. The user navigates to Students.
3. The browser downloads the Students page's JavaScript chunk.
4. Suspense displays the fallback while it loads.
5. React renders the page.



Performance concept

&#x20;Code splitting reduces the initial JavaScript that needs to be downloaded. It does not automatically make every page faster; measure the application and split meaningful route-level features.



## **7. Error Boundaries: Handle rendering failures**

Imagine a Student Dashboard has five widgets.

One widget crashes because it receives unexpected data. Should the entire application disappear?

An Error Boundary provides a fallback UI when a descendant component throws during rendering.

```typescript
import React from "react";

type Props = {
    children: React.ReactNode;
};

type State = {
    hasError: boolean;
};

export class ErrorBoundary extends React.Component<Props, State> {

    state: State = {
        hasError: false
    };

    static getDerivedStateFromError(): State {
        return {
            hasError: true
        };
    }

    componentDidCatch(
        error: Error,
        info: React.ErrorInfo
    ) {
        console.error("Application error:", error, info);
    }

    render() {
        if (this.state.hasError) {
            return <h2>Something went wrong. Please try again.</h2>;
        }

        return this.props.children;
    }
}
```

Usage:

```typescript
<ErrorBoundary>
    <StudentsPage />
</ErrorBoundary>
```

Important distinction:

| Error type                       | Error Boundary catches it?           |
| -------------------------------- | ------------------------------------ |
| Error during rendering           | Yes                                  |
| Error in a lifecycle method      | Yes                                  |
| Error in an event handler        | No                                   |
| Rejected API request             | No, handle with async error handling |
| Error inside the boundary itself | No                                   |

For API errors, continue using `try/catch`, TanStack Query's error states, and appropriate error handling. Error Boundaries are not a replacement for them.

## **8. Application Providers**

Our application uses several infrastructure services:

- Authentication Context
- TanStack Query
- Router
- Theme provider, if required

Instead of configuring providers repeatedly, compose them in one place.

**AppProviders.tsx**

```typescript
import { QueryClientProvider } from "@tanstack/react-query";
import { AuthProvider } from "../../features/auth/AuthContext";
import { queryClient } from "../queryClient";

export function AppProviders({
    children
}: {
    children: React.ReactNode;
}) {
    return (
        <QueryClientProvider client={queryClient}>
            <AuthProvider>
                {children}
            </AuthProvider>
        </QueryClientProvider>
    );
}
```

**main.tsx**

```typescript
import React from "react";
import ReactDOM from "react-dom/client";
import { RouterProvider } from "react-router-dom";

import { router } from "./app/router";
import { AppProviders } from "./app/providers/AppProviders";

ReactDOM.createRoot(
    document.getElementById("root")!
).render(
    <React.StrictMode>
        <AppProviders>
            <RouterProvider router={router} />
        </AppProviders>
    </React.StrictMode>
);
```

Notice the separation:

- `main.tsx` bootstraps the application.
- `AppProviders` configures shared infrastructure.
- `router.tsx` defines navigation.
- Feature folders contain business functionality.

## **9. Environment configuration**

Suppose the backend runs at:

```plaintext
https://localhost:7001
```

We should avoid hardcoding this URL in every service.

For a Vite application, create `.env.development`:

```env
VITE_API_URL=https://localhost:7001
```

Then access it through:

```typescript
const API_BASE_URL = import.meta.env.VITE_API_URL;

if (!API_BASE_URL) {
    throw new Error("VITE_API_URL is not configured");
}

export default API_BASE_URL;
```

Use it in the API client:

```typescript
import API_BASE_URL from "../config";

export async function apiGet<T>(path: string): Promise<T> {

    const response = await fetch(
        `${API_BASE_URL}${path}`
    );

    if (!response.ok) {
        throw new Error(`HTTP Error: ${response.status}`);
    }

    return response.json() as Promise<T>;
}
```

Example:

```typescript
const students = await apiGet<Student[]>("/api/students");
```

**Security reminder:** Vite environment variables prefixed with `VITE_` are exposed to client-side code. Never put passwords, database connection strings, private API keys or JWT signing keys there.

## **10. Testing the production application**

A production application must be tested at multiple levels.

| Tool                  | Responsibility                         |
| --------------------- | -------------------------------------- |
| Vitest                | Unit testing                           |
| React Testing Library | Component and user interaction testing |
| MSW                   | Mocking API responses                  |
| Playwright            | End-to-end browser testing             |

For example, a Student List should be tested for:

- Successful student data loading.
- Loading indicator.
- Empty student collection.
- API failure.
- Student removal.
- Unauthorized access.

A simple React Testing Library example:

```typescript
import { render, screen } from "@testing-library/react";
import { describe, it, expect } from "vitest";

import StudentCard from "./StudentCard";

describe("StudentCard", () => {

    it("displays student information", () => {

        render(
            <StudentCard
                student={{
                    id: 1,
                    name: "Amit",
                    email: "amit@example.com"
                }}
            />
        );

        expect(
            screen.getByText("Amit")
        ).toBeInTheDocument();

    });

});
```

The test verifies what the user sees rather than the internal implementation details.

## **11. Build and deployment**

Our development environment is not the production environment.

The application must be compiled, tested and deployed.

```plaintext
Developer writes React + TypeScript code
                  |
                  v
             npm run build
                  |
                  v
          TypeScript / Vite build
                  |
                  v
             dist folder
                  |
                  v
          Static Web Server / CDN
                  |
                  v
              Browser
                  |
                  v
          ASP.NET Core Web API
                  |
                  v
               Database
```

Useful commands:

```bash
# Install dependencies
npm install

# Start development server
npm run dev

# Generate production build
npm run build

# Preview production build locally
npm run preview
```

Production checklist:

- Configure production API URL.
- Enable HTTPS.
- Configure CORS on ASP.NET Core.
- Configure SPA fallback so direct navigation to routes works.
- Check browser console and network failures.
- Verify authentication and backend authorization.
- Run automated tests before deployment.
- Configure environment-specific settings.

## **12. Hands-on TAP Lab: Refactor Student Management Portal**

Practical assignment

**Problem statement**

Your team has developed a React Student Management Portal. All components, API calls and pages are currently inside a few folders.

Refactor the application into a feature-based architecture.

**Required modules:**

1. Authentication
2. Student Management
3. Course Management
4. Attendance Management
5. Assessment Management
6. Administration

**Expected implementation:**

| Task                | Expected evidence              |
| ------------------- | ------------------------------ |
| Folder architecture | Feature-based structure        |
| Reusable layouts    | Public and Dashboard layouts   |
| Routing             | Nested routes                  |
| Lazy loading        | Students and Courses pages     |
| Error handling      | Error Boundary                 |
| API integration     | Central API client             |
| Environment         | Vite environment configuration |
| Testing             | Component and API tests        |
| Deployment          | Successful production build    |

### **Team exercise**

Divide the students into squads:

- Squad 1: Authentication and application providers.
- Squad 2: Student and course modules.
- Squad 3: Attendance and assessment modules.
- Squad 4: Routing, testing and deployment.

Each squad should integrate its work through Git branches and pull requests.

## **13. Mentor assessment rubric**

| Assessment area                   | Marks   |
| --------------------------------- | ------- |
| Feature-based architecture        | 20      |
| Reusable components and layouts   | 15      |
| Routing and lazy loading          | 15      |
| API integration and configuration | 15      |
| Error handling                    | 10      |
| Testing                           | 15      |
| Build and deployment              | 10      |
| **Total**                         | **100** |

## **14. Check your understanding**

1. Why is feature-based architecture useful for large applications?
2. What is the responsibility of `Outlet`?
3. What is the difference between `lazy()` and ordinary component imports?
4. Can an Error Boundary catch an error thrown inside an event handler?
5. Why should API URLs be configured through environment variables?
6. Why must backend authorization be implemented even when React has protected routes?
7. What is the purpose of the production `dist` folder?

## **15. Mentor's message**

A beginner asks:

*"Where should I write this component?"*

An experienced developer asks:

*"Which feature owns this responsibility?"*

An architect asks:

*"How will this design support the next ten features and ten developers?"*

That is the transition from component development to application engineering.

Remember:

**Good code solves today's problem. Good architecture makes tomorrow's changes manageable.**

## **Next learning milestone**

**Testing React Applications – Vitest, React Testing Library, Mock Service Worker (MSW) and Playwright.**

We will learn how to verify components, mock REST APIs, test user journeys and build confidence before deploying a React application.