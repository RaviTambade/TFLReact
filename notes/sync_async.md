# **TAP Session: TypeScript – Advanced Asynchronous Programming**

**Topic:** Promises, Async/Await, Error Handling, Promise.all() and Parallel API Requests

**By Ravi Tambade – Chief Mentor, Transflower Learning**

## **1. Recap: What did we learn in the previous session?**

We learned that JavaScript supports synchronous and asynchronous execution.

Consider a Student Management Portal.

The application needs to:

1. Fetch student details.
2. Fetch attendance records.
3. Fetch examination results.
4. Display the student's dashboard.

All these operations involve communicating with an ASP.NET Core Web API.

The important question is:

**Should we wait for each API request to finish before starting the next request?**

Sometimes yes, sometimes no.

Today we will learn how to make that decision.

## **2. Understanding Promise in TypeScript**

A Promise represents the eventual completion or failure of an asynchronous operation.

A Promise has three states:

- Pending – operation is in progress.
- Fulfilled – operation completed successfully.
- Rejected – operation failed.

Consider this example:

```typescript
function getStudent(): Promise<string> {

    return new Promise((resolve, reject) => {

        setTimeout(() => {

            const success = true;

            if (success) {
                resolve("Ravi");
            }
            else {
                reject(new Error("Student not found"));
            }

        }, 2000);
    });
}
```

Using the Promise:

```typescript
getStudent()
    .then(student => {
        console.log(student);
    })
    .catch(error => {
        console.log(error.message);
    })
    .finally(() => {
        console.log("Operation completed");
    });
```

### **Promise methods**

| Method      | Responsibility             |
| ----------- | -------------------------- |
| `then()`    | Handles successful results |
| `catch()`   | Handles failures           |
| `finally()` | Executes after settlement  |

Notice that `finally()` runs whether the Promise is fulfilled or rejected.

## **3. Async/Await – Making asynchronous code readable**

Imagine that you are coordinating a project team.

You need to:

- Fetch student details.
- Fetch the student's attendance.
- Fetch the student's results.

If one operation depends on another, sequential execution may be necessary.

```typescript
interface Student {
    id: number;
    name: string;
}

async function getStudent(): Promise<Student> {

    const response = await fetch(
        "http://localhost:5124/api/students/1"
    );

    if (!response.ok) {
        throw new Error("Unable to fetch student");
    }

    return await response.json() as Student;
}
```

Usage:

```typescript
async function displayStudent(): Promise<void> {

    try {

        const student = await getStudent();

        console.log(student.name);

    }
    catch (error) {

        console.error(error);

    }
}

displayStudent();
```

**Remember:** An `async` function always returns a Promise, even if you return an ordinary value.

For example:

```typescript
async function getMessage(): Promise<string> {
    return "Hello Transflower";
}
```

## **4. Sequential API calls – One operation after another**

Consider a situation where attendance retrieval requires the student ID obtained from the first API.

```plaintext
Get Student
     |
     v
Obtain Student ID
     |
     v
Get Attendance
     |
     v
Display Dashboard
```

This is a genuine dependency.

### **TypeScript example**

```typescript
interface Student {
    id: number;
    name: string;
}

interface Attendance {
    studentId: number;
    percentage: number;
}

async function getStudent(): Promise<Student> {

    const response = await fetch(
        "http://localhost:5124/api/students/1"
    );

    if (!response.ok) {
        throw new Error("Student API failed");
    }

    return response.json();
}

async function getAttendance(
    studentId: number
): Promise<Attendance> {

    const response = await fetch(
        `http://localhost:5124/api/attendance/${studentId}`
    );

    if (!response.ok) {
        throw new Error("Attendance API failed");
    }

    return response.json();
}

async function loadDashboard(): Promise<void> {

    try {

        const student = await getStudent();

        console.log("Student:", student.name);

        const attendance = await getAttendance(student.id);

        console.log("Attendance:", attendance.percentage);

    }
    catch (error) {

        console.error(error);

    }
}

loadDashboard();
```

The second request starts only after the first request provides the student ID.

**Mentor's observation:** Sequential execution is appropriate when the next operation depends on the previous result.

## **5. Parallel API calls – Promise.all()**

Now imagine a different situation.

The Student Dashboard needs:

- Student profile
- Course list
- Notifications

Suppose these three API calls are independent.

Do we need to wait for one request before starting another?

No!

We can initiate all three requests and wait for their results together.

This is where `Promise.all()` becomes useful.

### **Understanding Promise.all()**

```typescript
const promise1 = fetchStudent();
const promise2 = fetchCourses();
const promise3 = fetchNotifications();

const results = await Promise.all([
    promise1,
    promise2,
    promise3
]);
```

All three operations are initiated without waiting for the previous one to finish.

**Parallel request execution**

**Dashboard**

Starts three independent requests

**Profile API**

Request 1

**Courses API**

Request 2

**Notifications API**

Request 3

**Promise.all()**

Waits for all successful results

**Dashboard Ready**

### **Complete TypeScript example**

```typescript
interface Student {
    id: number;
    name: string;
}

interface Course {
    id: number;
    title: string;
}

interface Notification {
    id: number;
    message: string;
}

async function getStudent(): Promise<Student> {

    const response = await fetch(
        "http://localhost:5124/api/students/1"
    );

    if (!response.ok) {
        throw new Error("Student API failed");
    }

    return response.json();
}

async function getCourses(): Promise<Course[]> {

    const response = await fetch(
        "http://localhost:5124/api/courses"
    );

    if (!response.ok) {
        throw new Error("Courses API failed");
    }

    return response.json();
}

async function getNotifications(): Promise<Notification[]> {

    const response = await fetch(
        "http://localhost:5124/api/notifications"
    );

    if (!response.ok) {
        throw new Error("Notifications API failed");
    }

    return response.json();
}

async function loadDashboard(): Promise<void> {

    try {

        const [student, courses, notifications] =
            await Promise.all([
                getStudent(),
                getCourses(),
                getNotifications()
            ]);

        console.log("Student:", student);
        console.log("Courses:", courses);
        console.log("Notifications:", notifications);

    }
    catch (error) {

        console.error("Dashboard loading failed:", error);

    }
}

loadDashboard();
```

### **Important points about Promise.all()**

- It accepts an array or iterable of Promises.
- It preserves the input order in its returned results.
- It resolves when all input Promises fulfill.
- It rejects as soon as one input Promise rejects.
- It does not automatically cancel the remaining operations when one fails.

**Remember:** Parallel API requests can reduce total waiting time when the operations are independent. They do not guarantee that the server executes them simultaneously.

## **6. Promise.all() vs Promise.allSettled()**

Suppose the Student Dashboard makes three requests.

The profile API succeeds, courses API succeeds, but notifications API fails.

Should the whole dashboard fail?

That depends on the business requirement.

If every result is mandatory, use `Promise.all()`.

If each result should be handled independently, use `Promise.allSettled()`.

### **Example**

```typescript
async function loadDashboard() {

    const results = await Promise.allSettled([
        getStudent(),
        getCourses(),
        getNotifications()
    ]);

    results.forEach((result, index) => {

        if (result.status === "fulfilled") {

            console.log("Success:", index, result.value);

        }
        else {

            console.log("Failed:", index, result.reason);

        }

    });
}

loadDashboard();
```

### **Comparison**

| Method                 | Behavior                                |
| ---------------------- | --------------------------------------- |
| `Promise.all()`        | Rejects if any input rejects            |
| `Promise.allSettled()` | Waits for all inputs to settle          |
| `Promise.race()`       | Settles with the first input to settle  |
| `Promise.any()`        | Fulfills with the first fulfilled input |

## **7. Promise.race() – First settled result**

Imagine you are querying two independent service endpoints for the same information.

You want the first response, whether successful or rejected.

```typescript
const result = await Promise.race([
    fetch("https://service-one.example.com/data"),
    fetch("https://service-two.example.com/data")
]);
```

`Promise.race()` returns the outcome of the first Promise to settle.

It does not automatically cancel the slower request.

## **8. Promise.any() – First successful result**

Now imagine one service is a backup for another.

You want the first successful response.

```typescript
const result = await Promise.any([
    fetch("https://service-one.example.com/data"),
    fetch("https://service-two.example.com/data")
]);
```

If the first request fails but the second succeeds, `Promise.any()` can still succeed.

If every Promise rejects, it rejects with an `AggregateError`.

These examples use illustrative URLs; replace them with actual API endpoints in your project.

## **9. Error handling in asynchronous programming**

A real-world application must handle failures.

Consider these possibilities:

- API server is unavailable.
- Network connection is lost.
- User is unauthorized.
- Requested student does not exist.
- Server returns HTTP 500.
- Response contains invalid JSON.

A good developer does not assume every request succeeds.

### **Recommended pattern**

```typescript
async function getProducts() {

    try {

        const response = await fetch(
            "http://localhost:5124/api/products"
        );

        if (!response.ok) {

            throw new Error(
                `HTTP Error: ${response.status}`
            );

        }

        const data = await response.json();

        return data;

    }
    catch (error) {

        if (error instanceof Error) {
            console.error(error.message);
        }

        throw error;
    }
}
```

Notice that the function rethrows the error after logging it. This allows the calling component to handle the failure too.

**Important:** `fetch()` does not automatically reject when the server responds with HTTP 404 or 500. Always check `response.ok`.

## **10. React practical: Fetch multiple APIs in parallel**

Let's implement the same pattern in our React Student Dashboard.

```typescript
import { useEffect, useState } from "react";

interface Student {
    id: number;
    name: string;
}

interface Course {
    id: number;
    title: string;
}

function App() {

    const [student, setStudent] = useState<Student | null>(null);
    const [courses, setCourses] = useState<Course[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");

    useEffect(() => {

        async function loadDashboard() {

            try {

                const [studentResponse, courseResponse] =
                    await Promise.all([
                        fetch("http://localhost:5124/api/students/1"),
                        fetch("http://localhost:5124/api/courses")
                    ]);

                if (!studentResponse.ok || !courseResponse.ok) {
                    throw new Error("Unable to load dashboard");
                }

                const studentData: Student =
                    await studentResponse.json();

                const courseData: Course[] =
                    await courseResponse.json();

                setStudent(studentData);
                setCourses(courseData);

            }
            catch (err) {

                setError(
                    err instanceof Error
                        ? err.message
                        : "Unknown error"
                );

            }
            finally {

                setLoading(false);

            }
        }

        loadDashboard();

    }, []);

    if (loading) return <p>Loading Dashboard...</p>;

    if (error) return <p>{error}</p>;

    return (
        <div>
            <h2>Student Dashboard</h2>

            <h3>{student?.name}</h3>

            <h3>Courses</h3>

            {courses.map(course => (
                <p key={course.id}>{course.title}</p>
            ))}
        </div>
    );
}

export default App;
```

This example demonstrates parallel HTTP requests and React state updates.

For production use, also consider cancellation with `AbortController` during effect cleanup, so outdated requests do not continue unnecessarily.

## **11. Sequential vs Parallel API execution**

Consider three independent API calls, each taking approximately two seconds.

**Sequential execution**

Each request waits for the previous one.

Student API

Course API

Notification API

# **\~6 seconds**

**Parallel execution**

All three requests start together.

Student API

Course API

Notification API

# **\~2 seconds**

Illustrative timing, assuming each API takes two seconds and requests can overlap. Actual latency depends on network and server conditions.

The general principle:

- Sequential execution: total waiting time can approach the sum of operation times.
- Parallel execution: total waiting time can approach the duration of the slowest operation.

Use parallel execution only when the operations are independent and the server can handle the concurrent requests.

## **12. Practical TAP Lab – Student Dashboard Integration**

Assignment

**Problem statement:** Build a React Student Dashboard that consumes three independent ASP.NET Core APIs.

Backend endpoints:

```plaintext
GET /api/students/1
GET /api/courses
GET /api/notifications
```

Frontend responsibilities:

| Component        | Responsibility              |
| ---------------- | --------------------------- |
| StudentProfile   | Display student information |
| CourseList       | Display enrolled courses    |
| NotificationList | Display announcements       |
| Dashboard        | Coordinate API calls        |
| LoadingPanel     | Display loading status      |
| ErrorPanel       | Display API errors          |

### **Sprint tasks**

1. Create TypeScript interfaces for Student, Course and Notification.
2. Create three API service methods.
3. Use `Promise.all()` to invoke the three methods.
4. Display loading and error states.
5. Implement `Promise.allSettled()` as an alternative.
6. Compare the behavior when one endpoint fails.
7. Explain why sequential requests are unnecessary when the APIs are independent.

### **Suggested project structure**

```plaintext
src/
 |
 +-- models/
 |    +-- Student.ts
 |    +-- Course.ts
 |    +-- Notification.ts
 |
 +-- services/
 |    +-- StudentService.ts
 |    +-- CourseService.ts
 |    +-- NotificationService.ts
 |
 +-- components/
 |    +-- StudentProfile.tsx
 |    +-- CourseList.tsx
 |    +-- NotificationList.tsx
 |
 +-- App.tsx
```

## **13. Knowledge check**

**TAP Assessment**

0/5 answered

**1. Which Promise method waits for all operations to fulfill?**

Promise.race()

Promise.all()

Promise.any()



**2. Which method waits for every operation to settle, even when some fail?**

Promise.allSettled()

Promise.any()

Promise.race()



**3. When should we use sequential API calls?**

When requests are independent

When the second request depends on the first result

Always



**4. Does fetch reject automatically for HTTP 404?**

Yes

No

Only in TypeScript



**5. What does Promise.any() return?**

First settled result

First fulfilled result

All results



Submit assessment

## **14. Mentor's closing message**

Students, imagine building a real-world application.

One API request may retrieve customer details. Another may retrieve orders. A third may retrieve payment history.

Your responsibility as an engineer is to understand the dependencies between these operations.

Do not blindly write `await` everywhere.

Ask yourself:

- Does this operation depend on the previous result?
- Can these requests start independently?
- What happens if one request fails?
- Should the remaining requests continue?
- How will the UI communicate loading and errors?

These questions separate a syntax learner from a software engineer.

> **Good programming is not about executing more instructions. It is about coordinating work intelligently.**

**Next learning milestone:** TypeScript Object-Oriented Programming – Classes, Interfaces, Inheritance, Abstract Classes, Access Modifiers and SOLID principles.