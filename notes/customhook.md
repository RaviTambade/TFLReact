# **TAP Learning Session: React + TypeScript**

## **Building a Reusable API Service Layer and Custom Hooks**

### **1. The problem: Why do we need reusable API logic?**

Imagine a Student Management Portal.

We have different components:

- `StudentList` – displays students.
- `StudentDetails` – displays one student.
- `CourseList` – displays courses.
- `AttendanceList` – displays attendance.

Each component needs to communicate with a REST API. A beginner might write `fetch()`, loading state, error handling and response processing separately in every component. That creates duplication.

**Mentor:** If five components need to fetch data, should we write the same communication logic five times?

**Student:** No, Sir. We should put common API logic in a reusable place.

Exactly! This is where the **Service Layer** and **Custom Hooks** help.

### **2. Understand the architecture**

**React Component**

StudentList.tsx

Responsible for displaying UI

**Custom Hook**

useStudents.ts

Manages loading, data, errors and lifecycle

**Service Layer**

StudentService.ts

Contains reusable API operations

**HTTP Communication**

fetch() / Axios

**ASP.NET Core Web API**

Controller → Business Logic → Database

Think of it this way:

- Component = Reception desk.
- Custom Hook = Coordinator.
- Service = Communication department.
- REST API = Backend department.

Each layer has a responsibility.

### **3. Define the data contract**

First, create a TypeScript interface representing a Student.

`src/types/Student.ts`

```typescript
export interface Student {
    id: number;
    name: string;
    email: string;
    course: string;
}

export interface CreateStudent {
    name: string;
    email: string;
    course: string;
}
```

Why do we define an interface?

Because the frontend and backend must agree on the shape of the data.

For example, our ASP.NET Core API may return:

```json
{
  "id": 101,
  "name": "Amit",
  "email": "amit@example.com",
  "course": "Full Stack Development"
}
```

The TypeScript interface describes that expected structure.

### **4. Create a reusable HTTP client**

Instead of writing `fetch()` repeatedly, create one common function.

`src/services/apiClient.ts`

```typescript
const API_BASE_URL =
    import.meta.env.VITE_API_URL ??
    "https://localhost:7001/api";

export async function getRequest<T>(endpoint: string, options: RequestInit = {}): Promise<T> {

    const headers = new Headers(options.headers);
    if (options.body && !headers.has("Content-Type")) {headers.set("Content-Type", "application/json");}

    const response = await fetch(`${API_BASE_URL}${endpoint}`, { ...options,  headers });

    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `HTTP Error: ${response.status}`);
    }

    if (response.status === 204) {return undefined as T;}
    return response.json() as Promise<T>;
}
```

**Understand the important concepts:**

| Concept           | Meaning                                     |
| ----------------- | ------------------------------------------- |
| `T`               | Generic type parameter                      |
| `Promise<T>`      | Asynchronous result of type T               |
| `RequestInit`     | Fetch request configuration                 |
| `AbortSignal`     | Allows cancellation                         |
| `response.ok`     | Checks HTTP success status                  |
| `response.json()` | Converts JSON response into JavaScript data |

The generic function can return different data types depending on the API operation.

### **5. Create the Student Service**

The service layer contains API-related operations.

`src/services/StudentService.ts`

```typescript
import { getRequest } from "./apiClient";
import type { Student, CreateStudent } from "../types/Student";

const endpoint = "/students";

export const StudentService = {

    getAll: (signal?: AbortSignal) => getRequest<Student[]>(endpoint, { signal }),

    getById: (id: number) =>getRequest<Student>(`${endpoint}/${id}`),

    create: (student: CreateStudent) =>
        getRequest<Student>(endpoint, {method: "POST", body: JSON.stringify(student)}),

    update: (id: number, student: Student) =>
        getRequest<Student>(`${endpoint}/${id}`, {method: "PUT",body: JSON.stringify(student)}),

    remove: (id: number) =>
        getRequest<void>(`${endpoint}/${id}`, {method: "DELETE"})
};
```

Notice something important:

The component does not know the API URL, HTTP method or JSON serialization details. It simply calls a service method.

For example:

```typescript
const students = await StudentService.getAll();
```

That is separation of concerns in action.

### **6. What is a Custom Hook?**

React provides built-in Hooks such as:

- `useState()`
- `useEffect()`
- `useRef()`
- `useContext()`

But developers can also create their own Hooks.

A **Custom Hook** is a JavaScript or TypeScript function whose name starts with `use` and which can use React Hooks.

For example:

```typescript
function useStudents() {
    // Reusable student-related React logic
}
```

Think of a Custom Hook as a reusable package of component behaviour.

It can manage:

- Data
- Loading status
- Error status
- API synchronization
- Refresh operations

### **7. Build the&#x20;**`useStudents()`**&#x20;Custom Hook**

`src/hooks/useStudents.ts`

```typescript
import { useEffect, useState } from "react";
import type { Student } from "../types/Student";
import { StudentService } from "../services/StudentService";

export function useStudents() {

    const [students, setStudents] = useState<Student[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [refreshKey, setRefreshKey] = useState(0);

    useEffect(() => {

        const controller = new AbortController();

        async function loadStudents() {

            try {
                setLoading(true);
                setError(null);
                const data = await StudentService.getAll(controller.signal);
                setStudents(data);
            }
            catch (err) {
                if (!controller.signal.aborted) {
                    setError(err instanceof Error ? err.message : "Unable to load students");
                }
            }
            finally {
                if (!controller.signal.aborted) {setLoading(false); }
            }
        }

        loadStudents();

        return () => { controller.abort(); };
    }, [refreshKey]);

    function refresh() {setRefreshKey(previous => previous + 1);}

    return {students, loading, error, refresh};
}
```

**Let's understand the flow:**

1. Component calls `useStudents()`.
2. Hook initializes its state.
3. `useEffect()` starts the API request.
4. StudentService communicates with the backend.
5. Response updates the state.
6. React re-renders the component.
7. If the component unmounts, the cleanup cancels the pending request.

**Why use&#x20;**`AbortController`**?**

Suppose a student opens the Student List page and immediately navigates away. The request might still be running. We cancel it during cleanup so that an obsolete request does not continue unnecessarily.

### **8. Consume the Custom Hook in a Component**

Now look at how simple the component becomes.

`src/components/StudentList.tsx`

```typescript
import { useStudents } from "../hooks/useStudents";

function StudentList() {

    const {students,loading, error, refresh } = useStudents();

    if (loading) { return <h3>Loading students...</h3>;}

    if (error) {
        return (
            <div>
                <p>Error: {error}</p>
                <button onClick={refresh}> Try Again</button>
            </div>
        );
    }

    return (
        <div>
            <h2>Student List</h2>

            <button onClick={refresh}>Refresh</button>

            <ul>
                {students.map(student => (
                    <li key={student.id}>
                        {student.name} - {student.course}
                    </li>
                ))}
            </ul>
        </div>
    );
}

export default StudentList;
```

Look at the difference! The component does not directly call `fetch()`. It does not manage `AbortController`. It does not know the backend URL. It focuses on displaying students.

### **9. Recommended project structure**

```plaintext
src/
│
├── components/
│   └── StudentList.tsx
│
├── hooks/
│   └── useStudents.ts
│
├── services/
│   ├── apiClient.ts
│   └── StudentService.ts
│
├── types/
│   └── Student.ts
│
├── App.tsx
└── main.tsx
```

Configure the API URL in your Vite environment file.

`.env`

```env
VITE_API_URL=https://localhost:7001/api
```

Remember: Vite environment variables prefixed with `VITE_` are exposed to browser code. Never put passwords, private API keys or secrets in them.

### **10. Important engineering concepts**

| Concept              | Responsibility            |
| -------------------- | ------------------------- |
| Component            | Presentation              |
| Custom Hook          | Reusable React behaviour  |
| Service Layer        | API operations            |
| HTTP Client          | Common HTTP communication |
| TypeScript Interface | Data contract             |

Three important lessons:

**1. Custom Hooks do not automatically share state.**

If two components independently call `useStudents()`, each gets its own Hook state and its own data-fetching lifecycle.

**2. Do not use&#x20;**`useEffect()`**&#x20;for every API operation.**

Use effects for synchronization such as loading data when a component appears. Use event handlers for user-triggered operations such as creating or deleting a student.

**3. Cancellation is not the same as error handling.**

An aborted request is an intentional cancellation, not necessarily an application failure. That is why we check `controller.signal.aborted`.

### **11. Hands-on TAP laboratory**



Practical assignment

**Build a reusable Student Management frontend**

Connect your React application to an ASP.NET Core Web API.

| Task                        | Expected result         |
| --------------------------- | ----------------------- |
| GET `/api/students`         | Display student list    |
| GET `/api/students/{id}`    | Display student details |
| POST `/api/students`        | Register student        |
| PUT `/api/students/{id}`    | Update student          |
| DELETE `/api/students/{id}` | Delete student          |
| Refresh                     | Reload student data     |

**Challenge for students**

Create two additional Custom Hooks:

```typescript
useCourses()
useAttendance()
```

Use the same architectural pattern.

Then build a dashboard:

```plaintext
          Student Dashboard
                 |
       ---------------------
       |         |         |
   useStudents useCourses useAttendance
       |         |         |
   Student    Course    Attendance
   Service    Service    Service
       |         |         |
       -------- API --------
                 |
          ASP.NET Core
```

### **12. Mentor's knowledge check**

Try answering these questions:

1. Why should API communication be separated from React components?
2. What is the difference between a Service Layer and a Custom Hook?
3. Does every invocation of a Custom Hook share the same state?
4. Why do we use `AbortController`?
5. Should a POST request triggered by a button click be placed inside `useEffect()`?

**Mentor's message**

> A beginner writes API calls inside components.\
> An experienced developer creates reusable services.\
> An engineer designs layers with clear responsibilities.
>
> Remember: Good architecture is not about writing more files. It is about making change easier.

