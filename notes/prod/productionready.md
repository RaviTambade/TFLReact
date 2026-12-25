# **TAP Learning Session: React + TypeScript**

## **React Query (TanStack Query) – Server State Management**

**By Ravi Tambade – Chief Mentor, Transflower Learning**

### **1. The story: Who manages the data in a React application?**

Imagine we are building a Student Management Portal.

The portal has multiple screens:

- Student Dashboard
- Student List
- Student Details
- Course List
- Attendance Report

All these screens communicate with the same backend APIs.

Now consider this situation:

A student updates their profile. The Student Dashboard displays the new information, but another screen still displays the old information.

Why?

Because each component may be managing its own copy of the API data.

**Mentor:** Should every React component independently manage API data, caching, refreshing and synchronization?

**Student:** That would become difficult to maintain.

Exactly! This is the problem that **TanStack Query**, formerly known as React Query, helps solve.

### **2. Understand two kinds of state**

Before learning React Query, understand this important distinction.

| Client state     | Server state       |
| ---------------- | ------------------ |
| Menu open/closed | Student records    |
| Selected tab     | Product catalog    |
| Modal visibility | Course details     |
| Theme preference | Attendance records |
| Form input       | Order information  |

**Client state** belongs to the frontend application.

**Server state** belongs to an external source, usually a backend API and database. The frontend receives a copy of that data and must manage its freshness, loading, caching and synchronization.

React's `useState()` is useful for client state. TanStack Query is designed to manage server state.

### **3. What is TanStack Query?**

TanStack Query is a library for managing asynchronous server state in applications.

It provides:

1. Query caching.
2. Automatic refetching.
3. Loading and error management.
4. Background data synchronization.
5. Mutations for creating, updating and deleting data.
6. Query invalidation.
7. Pagination and infinite queries.

**Traditional approach**

React Component

useState + useEffect + fetch

REST API

**With TanStack Query**

React Component

**TanStack Query**

Cache · Synchronization · Refetch · Mutations

REST API

The important point: TanStack Query does not replace your backend or service layer. It manages the lifecycle of server data on the frontend.

### **4. Install TanStack Query**

In your React + TypeScript project:

```bash
npm install @tanstack/react-query
```

For development, install the Query Devtools:

```bash
npm install @tanstack/react-query-devtools
```

Devtools help developers inspect queries, cache entries, query status and mutations.

### **5. Configure QueryClient**

TanStack Query needs a central client to manage the query cache.

`src/main.tsx`

```typescript
import React from "react";
import ReactDOM from "react-dom/client";

import App from "./App";

import {
    QueryClient,
    QueryClientProvider
} from "@tanstack/react-query";

import {
    ReactQueryDevtools
} from "@tanstack/react-query-devtools";

const queryClient = new QueryClient();

ReactDOM.createRoot(
    document.getElementById("root")!
).render(

    <React.StrictMode>

        <QueryClientProvider client={queryClient}>

            <App />

            <ReactQueryDevtools initialIsOpen={false} />

        </QueryClientProvider>

    </React.StrictMode>
);
```

**Understand the architecture:**

- `QueryClient` manages query caching and configuration.
- `QueryClientProvider` makes the client available to React components.
- `ReactQueryDevtools` helps us inspect what happens internally.

Create the client outside the component so it is not recreated on every render.

### **6. What is a Query?**

A query represents the process of retrieving data from a server.

For example:

```typescript
const { data, isPending, error } = useQuery({
    queryKey: ["students"],
    queryFn: StudentService.getAll
});
```

Let's understand the two important properties.

**A. queryKey**

```typescript
queryKey: ["students"]
```

This identifies the cached data.

Think of it as a database key or a label for a particular collection of server data.

Examples:

```typescript
["students"]
["student", 101]
["courses"]
["attendance", 101]
```

If we request student 101, the query key can be:

```typescript
["student", 101]
```

**B. queryFn**

```typescript
queryFn: StudentService.getAll
```

This is the function that actually retrieves the data.

It can use `fetch()`, Axios or an existing service layer.

### **7. Build StudentList using useQuery**

Previously, we created `StudentService.ts`.

Now reuse that service instead of writing another API call.

`src/components/StudentList.tsx`

```typescript
import { useQuery } from "@tanstack/react-query";

import { StudentService } from "../services/StudentService";

function StudentList() {

    const {
        data: students,
        isPending,
        isFetching,
        error
    } = useQuery({

        queryKey: ["students"],

        queryFn: () => StudentService.getAll()

    });

    if (isPending) {
        return <h3>Loading students...</h3>;
    }

    if (error) {
        return <h3>Error: {error.message}</h3>;
    }

    return (

        <div>

            <h2>Student List</h2>

            {isFetching && <p>Refreshing data...</p>}

            <ul>

                {students?.map(student => (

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

Notice how much code we have removed!

No manually created loading state, error state or `useEffect()`.

TanStack Query manages those states for us.

### **8. Understand the Query lifecycle**

## **Query lifecycle**

**Component calls useQuery()**

**Check query cache**

**Fresh cache**

Use cached data

**Missing / stale cache**

Fetch from API

**Update query cache**

**React displays the latest available data**

This is the fundamental idea behind server-state caching.

### **9. What is staleTime?**

Imagine a student list is fetched from the backend.

Should React request the same data from the server every time a component renders?

No.

We can tell TanStack Query how long the data should be considered fresh.

```typescript
const { data } = useQuery({

    queryKey: ["students"],

    queryFn: () => StudentService.getAll(),

    staleTime: 60 * 1000

});
```

Here, the data is considered fresh for 60 seconds.

| Term    | Meaning                             |
| ------- | ----------------------------------- |
| Fresh   | Data is within its freshness period |
| Stale   | Freshness period has expired        |
| Cached  | Data is retained in the query cache |
| Refetch | Request updated data from the API   |

**Important distinction:**

- `staleTime` controls how long data is considered fresh.
- `gcTime` controls how long inactive query data remains in the cache before garbage collection.

For example:

```typescript
const queryClient = new QueryClient({

    defaultOptions: {

        queries: {

            staleTime: 60 * 1000,

            gcTime: 5 * 60 * 1000,

            refetchOnWindowFocus: true,

            retry: 1

        }

    }

});
```

This configuration gives queries a freshness period of one minute and retains inactive cache entries for up to five minutes.

### **10. Automatic refetching**

TanStack Query can refetch stale queries in situations such as:

- A user returns to the browser window.
- A user reconnects to the network.
- A component mounts and requests stale data.
- An interval is configured.

Example:

```typescript
useQuery({

    queryKey: ["students"],

    queryFn: () => StudentService.getAll(),

    refetchInterval: 30000

});
```

This requests updated student data every 30 seconds while the query is active.

Use polling only when the application genuinely needs periodic updates. It creates additional API traffic.

### **11. What is a Mutation?**

A query retrieves data.

A mutation changes data on the server.

Consider our Student Management Portal:

| Operation                  | Query or Mutation? |
| -------------------------- | ------------------ |
| Display all students       | Query              |
| Display student details    | Query              |
| Register a student         | Mutation           |
| Update student information | Mutation           |
| Delete a student           | Mutation           |

TanStack Query provides the `useMutation()` Hook for these operations.

### **12. Register a student using useMutation**

Let's build a Student Registration component.

`src/components/AddStudent.tsx`

```typescript
import { useState } from "react";

import {
    useMutation,
    useQueryClient
} from "@tanstack/react-query";

import { StudentService } from "../services/StudentService";

import type { CreateStudent } from "../types/Student";

function AddStudent() {

    const queryClient = useQueryClient();

    const [name, setName] = useState("");
    const [email, setEmail] = useState("");
    const [course, setCourse] = useState("");

    const mutation = useMutation({

        mutationFn: (student: CreateStudent) =>
            StudentService.create(student),

        onSuccess: () => {

            // Refresh the cached student list
            queryClient.invalidateQueries({
                queryKey: ["students"]
            });

            alert("Student registered successfully!");

            setName("");
            setEmail("");
            setCourse("");
        }

    });

    function handleSubmit(
        event: React.FormEvent<HTMLFormElement>
    ) {

        event.preventDefault();

        mutation.mutate({
            name,
            email,
            course
        });
    }

    return (

        <div>

            <h2>Register Student</h2>

            <form onSubmit={handleSubmit}>

                <input
                    value={name}
                    placeholder="Student Name"
                    onChange={e => setName(e.target.value)}
                    required
                />

                <input
                    value={email}
                    placeholder="Email"
                    type="email"
                    onChange={e => setEmail(e.target.value)}
                    required
                />

                <input
                    value={course}
                    placeholder="Course"
                    onChange={e => setCourse(e.target.value)}
                    required
                />

                <button
                    type="submit"
                    disabled={mutation.isPending}
                >
                    {mutation.isPending
                        ? "Registering..."
                        : "Register"}
                </button>

            </form>

            {mutation.isError && (
                <p>Error: {mutation.error.message}</p>
            )}

        </div>
    );
}

export default AddStudent;
```

Understand the flow:

1. User fills in the registration form.
2. User clicks Register.
3. `mutation.mutate()` starts the mutation.
4. `StudentService.create()` invokes the POST API.
5. Backend saves the student.
6. `onSuccess()` executes.
7. We invalidate the student query.
8. The student list can fetch the updated records.

### **13. What is Query Invalidation?**

This is one of the most important concepts in TanStack Query.

Imagine:

- StudentList displays 20 students.
- AddStudent registers a new student.
- The backend now contains 21 students.
- The cached student list may still contain 20.

How do we tell TanStack Query that the cached data may no longer be correct?

We use:

```typescript
queryClient.invalidateQueries({
    queryKey: ["students"]
});
```

This marks matching queries as stale. Active matching queries are normally refetched.

Think of invalidation as telling the system:

> "The underlying data has changed. Please verify your cached information."

**Mutation and cache synchronization**

User registers a student

POST /api/students

**Backend saves student**

**Invalidate ["students"]**

Active StudentList refetches

### **14. Update and delete using mutations**

The same approach works for PUT and DELETE.

**Update student**

```typescript
const updateStudent = useMutation({

    mutationFn: (student: Student) =>
        StudentService.update(student.id, student),

    onSuccess: () => {

        queryClient.invalidateQueries({
            queryKey: ["students"]
        });

    }

});

// Call from an event handler:
updateStudent.mutate(updatedStudent);
```

**Delete student**

```typescript
const deleteStudent = useMutation({

    mutationFn: (id: number) =>
        StudentService.remove(id),

    onSuccess: () => {

        queryClient.invalidateQueries({
            queryKey: ["students"]
        });

    }

});

// Call from a button:
deleteStudent.mutate(101);
```

Remember to import the `Student` interface in the update example.

### **15. Fetch an individual student**

Query keys can contain parameters.

For example, retrieve student 101:

```typescript
import { useQuery } from "@tanstack/react-query";

import { StudentService } from "../services/StudentService";

function StudentDetails({ id }: { id: number }) {

    const { data, isPending, error } = useQuery({

        queryKey: ["student", id],

        queryFn: () => StudentService.getById(id),

        enabled: id > 0

    });

    if (isPending) {
        return <p>Loading student...</p>;
    }

    if (error) {
        return <p>{error.message}</p>;
    }

    return (

        <div>
            <h2>{data?.name}</h2>
            <p>{data?.email}</p>
            <p>{data?.course}</p>
        </div>

    );
}
```

Here, `enabled` controls whether the query should execute.

For example, if `id` is zero, the query does not execute.

### **16. Query keys are important**

A query key must identify the data being requested.

Consider these examples:

```typescript
["students"]

["student", 101]

["courses"]

["attendance", 101]

["students", { course: "DotNet" }]
```

When you invalidate a query, the key determines which cached queries are affected.

For example:

```typescript
queryClient.invalidateQueries({
    queryKey: ["student", 101]
});
```

This targets the individual student query.

Whereas:

```typescript
queryClient.invalidateQueries({
    queryKey: ["students"]
});
```

targets queries beginning with the `students` key, such as the student list and student filters.

A good query-key naming convention is an important part of application architecture.

### **17. Understanding important React Query states**

TanStack Query provides several useful status properties.

| Property       | Meaning                                  |
| -------------- | ---------------------------------------- |
| `isPending`    | Query has not successfully completed yet |
| `isFetching`   | Query function is currently executing    |
| `isError`      | Query failed                             |
| `isSuccess`    | Query completed successfully             |
| `isLoading`    | Initial pending fetch is running         |
| `isRefetching` | An existing query is fetching again      |

For mutations:

| Property        | Meaning                                         |
| --------------- | ----------------------------------------------- |
| `isPending`     | Mutation is executing                           |
| `isSuccess`     | Mutation succeeded                              |
| `isError`       | Mutation failed                                 |
| `mutate()`      | Starts a mutation without returning its promise |
| `mutateAsync()` | Starts a mutation and returns a Promise         |

**Important:** `isPending` and `isFetching` are not interchangeable. A query can have cached data and still be fetching an updated version in the background.

### **18. What is Optimistic Updating?**

Imagine a user clicks the Like button.

Should the application wait for the backend response before showing the updated Like count?

Sometimes, we want to update the UI immediately and then confirm the change with the server.

This is called **Optimistic Updating**.

The basic sequence:

```plaintext
User clicks Like
       |
       v
Update UI immediately
       |
       v
Send request to backend
       |
       +------ Success ------> Keep update
       |
       +------ Failure ------> Roll back update
```

TanStack Query supports optimistic updates using mutation lifecycle callbacks such as:

- `onMutate`
- `onError`
- `onSettled`

Example concept:

```typescript
useMutation({

    mutationFn: updateLike,

    onMutate: async () => {
        // Save previous cached data
        // Update the UI optimistically
    },

    onError: () => {
        // Restore previous cached data
    },

    onSettled: () => {
        // Synchronize with the server
    }

});
```

We will implement this properly in an advanced practical session.

### **19. Traditional React vs TanStack Query**

| Feature                    | useState + useEffect | TanStack Query  |
| -------------------------- | -------------------- | --------------- |
| API invocation             | Manual               | Query function  |
| Loading state              | Manual               | Built-in        |
| Error state                | Manual               | Built-in        |
| Caching                    | Manual               | Built-in        |
| Refetching                 | Manual               | Configurable    |
| Cache invalidation         | Manual               | Built-in        |
| Mutations                  | Manual               | `useMutation()` |
| Background synchronization | Manual               | Built-in        |

TanStack Query does not eliminate the need to understand `useState`, `useEffect`, Promises or Fetch API.

It builds on those fundamentals and provides a structured server-state management solution.

### **20. TAP Practical Laboratory**



Project assignment

**Build a TanStack Query-powered Student Management Portal**



Use the existing React + TypeScript frontend and ASP.NET Core Web API.

**Backend endpoints**

| Method | Endpoint            | Purpose             |
| ------ | ------------------- | ------------------- |
| GET    | `/api/students`     | Get all students    |
| GET    | `/api/students/101` | Get student details |
| POST   | `/api/students`     | Register student    |
| PUT    | `/api/students/101` | Update student      |
| DELETE | `/api/students/101` | Delete student      |

**Frontend requirements**

- Configure `QueryClientProvider`.
- Create a `useQuery()` for student records.
- Implement student registration using `useMutation()`.
- Implement update and delete operations.
- Invalidate the student list after successful mutations.
- Configure `staleTime` and `gcTime`.
- Display loading and error messages.
- Inspect query cache using React Query Devtools.

**Suggested project structure**

```plaintext
src/
│
├── components/
│   ├── StudentList.tsx
│   ├── StudentDetails.tsx
│   ├── AddStudent.tsx
│   └── EditStudent.tsx
│
├── services/
│   ├── apiClient.ts
│   └── StudentService.ts
│
├── hooks/
│   └── useStudents.ts
│
├── types/
│   └── Student.ts
│
├── App.tsx
└── main.tsx
```

### **21. Mentor's architecture challenge**

Consider a dashboard containing three widgets:

1. Student Profile
2. Course Information
3. Attendance Report

All three are independent API requests.

Ask your students:

- Can these queries execute independently?
- Can they have separate query keys?
- What happens when the user revisits the dashboard?
- How can we refresh only attendance data?
- What happens if the attendance update succeeds but the profile query remains unchanged?

These questions move students from writing React components towards thinking about application architecture.

### **22. What should students remember?**

## **TanStack Query – Concept Map**

**useQuery()**

Retrieve server data

**queryKey**

Identify cached data

**staleTime**

Control freshness

**useMutation()**

Change server data

**invalidateQueries()**

Mark cached data stale

**QueryClient**

Manage the query cache

**Ravi Sir's closing message**

> A React developer must understand components, props, state and Hooks.
>
> A full-stack engineer must also understand how data travels between frontend, backend and database.
>
> TanStack Query helps us manage that journey efficiently.
>
> But remember: A library can manage caching. It cannot replace your understanding of data consistency, API contracts and application architecture.
 