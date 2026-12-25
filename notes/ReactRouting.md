# **Transflower Learning – TAP Session Notes**

## **React Router: Navigation, Dynamic Routes, Nested Routes and Route Guards**

**By Ravi Tambade – Chief Mentor, Transflower Learning**

**Today's central idea:** A React application is like a smart building. It has multiple rooms, corridors, and restricted areas. React Router manages how users move between those rooms without leaving the building.

## **1. Your React App is a Smart Building**

Imagine constructing a smart office building.

The building has one structure, but inside it are many rooms:

- Home
- About
- Contact
- Dashboard
- Reports
- Settings

A user moves between rooms without leaving the building.

**Smart Building – React Application**

**React Application**

One Single Page Application (SPA)

**Home**

**About**

**Contact**

**Dashboard**

Restricted area

React Router manages navigation between these components.

**Mentor's explanation:**

React Router is the building's navigation system. It checks the URL (the address on the door) and decides which component should be displayed.

## **2. Why do we need routing?**

In traditional websites:

1. User clicks a link.
2. Browser requests a new HTML page.
3. Server sends the HTML.
4. Browser reloads the page.

In a React Single Page Application:

1. The application loads one HTML document.
2. React manages the user interface.
3. React Router responds to URL changes.
4. The matching component is rendered without a full page reload.

| Traditional website              | React SPA                          |
| -------------------------------- | ---------------------------------- |
| Multiple page requests           | One application shell              |
| Full page reload                 | Client-side navigation             |
| Server commonly selects the page | React Router selects the component |

## **3. Core characters of React Router**

Install the library:

```bash
npm install react-router-dom
```

| Component       | Building analogy      | Responsibility                  |
| --------------- | --------------------- | ------------------------------- |
| `BrowserRouter` | City Mayor            | Enables browser-based routing   |
| `Routes`        | Control Room          | Matches the current URL         |
| `Route`         | Road and destination  | Connects a path to a component  |
| `Link`          | Smart elevator button | Navigates without a full reload |
| `useParams`     | Visitor information   | Reads dynamic URL parameters    |
| `Outlet`        | Room inside a room    | Displays nested route content   |
| `Navigate`      | Redirection system    | Redirects to another route      |

### **BrowserRouter**

Wrap the application with `BrowserRouter`.

```typescript
import { BrowserRouter } from "react-router-dom";
import ReactDOM from "react-dom/client";
import App from "./App";

ReactDOM.createRoot(document.getElementById("root")!).render(
  <BrowserRouter>
    <App />
  </BrowserRouter>
);
```

### **Routes and Route**

```typescript
import { Routes, Route, Link } from "react-router-dom";

function Home() {
  return <h2>Home Page</h2>;
}

function About() {
  return <h2>About Page</h2>;
}

function Contact() {
  return <h2>Contact Page</h2>;
}

function App() {
  return (
    <>
      <nav>
        <Link to="/">Home</Link> |
        <Link to="/about">About</Link> |
        <Link to="/contact">Contact</Link>
      </nav>

      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/about" element={<About />} />
        <Route path="/contact" element={<Contact />} />
      </Routes>
    </>
  );
}

export default App;
```

**Classroom discussion:**

What happens when the user clicks About?

1. URL changes to `/about`.
2. React Router checks the configured routes.
3. It finds the matching route.
4. The `About` component gets rendered.
5. The application does not perform a full page reload.

**Important:** Prefer React Router's `Link` for internal navigation instead of ordinary `<a href>` links, which normally trigger a browser navigation.

## **4. Dynamic routing – URL becomes data**

Consider a student portal.

Every student has a profile:

```plaintext
/profile/ravi
/profile/shilpa
/profile/pratik
```

Do we need three different components?

No. We can reuse one component and pass the changing value through the URL.

```typescript
<Route path="/profile/:username" element={<Profile />} />
```

Read the parameter using `useParams()`:

```typescript
import { useParams } from "react-router-dom";

function Profile() {
  const { username } = useParams();

  return (<h2>Profile of {username}</h2>);
}

export default Profile;
```

**Mentor insight:** The URL is not just a navigation address. It can also carry data that helps the application decide what to display.

## **5. Nested routing – rooms inside rooms**

Imagine a dashboard containing reports and settings.

```plaintext
/dashboard
    |
    |-- /reports
    |
    |-- /settings
```

The dashboard layout remains common while its content changes.

Use `Outlet` to identify where nested components should appear.

```typescript
import { Outlet, Link } from "react-router-dom";

function Dashboard() {
  return (
    <div>
      <h2>Dashboard</h2>

      <nav>
        <Link to="reports">Reports</Link> |
        <Link to="settings">Settings</Link>
      </nav>

      <Outlet />
    </div>
  );
}
```

Configure the routes:

```typescript
<Routes>
  <Route path="/dashboard" element={<Dashboard />}>
    <Route path="reports" element={<Reports />} />
    <Route path="settings" element={<Settings />} />
  </Route>
</Routes>
```

When the URL is `/dashboard/reports`, React renders the Dashboard component and places Reports inside its `Outlet`.

## **6. Route guards – security at the door**

Now imagine that the dashboard is restricted. Only authenticated users should enter. A route guard checks the user's authentication state before rendering a protected component.

```typescript
import { Navigate } from "react-router-dom";

type ProtectedRouteProps = {
  element: React.ReactNode;
  isAuthenticated: boolean;
};

function ProtectedRoute({element, isAuthenticated }: ProtectedRouteProps) {

  return isAuthenticated ? element : <Navigate to="/login" replace />;
}

export default ProtectedRoute;
```

Use the guard:

```typescript
<Route path="/dashboard" element={ <ProtectedRoute element={<Dashboard />} isAuthenticated={isAuthenticated} />}/>
```

If the user is authenticated, Dashboard is displayed. Otherwise, the user is redirected to Login.

## **7. Authentication Context – central identity system**

Suppose the application has 30 components. Should every component independently check whether the user is logged in? That would create unnecessary duplication. React Context provides a shared authentication state.

```typescript
import { createContext, useContext, useState, type ReactNode } from "react";

type AuthContextType = {isAuthenticated: boolean; setIsAuthenticated: (value: boolean) => void; };

const AuthContext = createContext<AuthContextType | undefined>(undefined );

export function AuthProvider({children}: {children: ReactNode;}) {
  const [isAuthenticated, setIsAuthenticated] =useState(false);

  return (
    <AuthContext.Provider value={{ isAuthenticated, setIsAuthenticated }} >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error("useAuth must be used inside AuthProvider");
  }

  return context;
}
```

Wrap the application:

```typescript
<BrowserRouter>
  <AuthProvider>
    <App />
  </AuthProvider>
</BrowserRouter>
```

Now any component inside `AuthProvider` can access authentication state through `useAuth()`. This example demonstrates shared UI state. A real application must connect it to a genuine authentication API.

## **8. Complete application navigation flow**

```plaintext
                  Browser
                     |
                     v
             React Application
                     |
               BrowserRouter
                     |
                  Routes
                     |
          +----------+----------+
          |          |          |
          v          v          v
         Home      Login     Dashboard
                               |
                         ProtectedRoute
                               |
                       Authentication?
                          /       \
                        No         Yes
                        |           |
                        v           v
                      Login     Dashboard
                                  |
                                Outlet
                                  |
                          +-------+-------+
                          |               |
                          v               v
                        Reports         Settings
```

## **9. Engineering lesson: route guard is not API security**

This is an important distinction for full-stack developers.

- **Authentication:** Who are you?
- **Authorization:** What are you allowed to do?
- **Route guarding:** Which frontend screen should you be allowed to see?

A React route guard improves navigation and user experience. It does not secure backend data by itself.

For example, hiding the Admin dashboard link does not stop someone from directly calling an Admin API.

The ASP.NET Core backend must independently validate the user's identity and permissions using mechanisms such as JWT authentication and `[Authorize]` policies.

## **10. Practical TAP lab – Student Management Portal**

Build a React application with these routes:

| URL                   | Component | Access        |
| --------------------- | --------- | ------------- |
| `/`                   | Home      | Public        |
| `/login`              | Login     | Public        |
| `/profile/:username`  | Profile   | Authenticated |
| `/dashboard`          | Dashboard | Authenticated |
| `/dashboard/reports`  | Reports   | Mentor/Admin  |
| `/dashboard/settings` | Settings  | Authenticated |

**Student tasks:**

1. Install React Router.
2. Configure `BrowserRouter`, `Routes` and `Route`.
3. Create Home, Login and Dashboard components.
4. Implement dynamic profile routing.
5. Create nested Dashboard routes using `Outlet`.
6. Implement a reusable `ProtectedRoute`.
7. Share login state through `AuthContext`.
8. Add role-based UI navigation for Student, Mentor and Admin.

## **11. Knowledge check**

**TAP routing quiz**

0/4 answered

**1. Which component enables browser-based routing?**

Route

BrowserRouter

Link



**2. Which hook reads /profile/:username?**

useState

useEffect

useParams



**3. Which component renders nested route content?**

Outlet

Navigate

Routes



**4. Does a React route guard secure an ASP.NET Core API?**

Yes

No



Check answers

## **Final mentor message**

> Routing is not about navigation alone. It is about application architecture, security and user experience.
>
> Understand how URLs connect to components. Understand how components connect to state. Understand how state controls the user experience.
>
> Do not just learn React Router syntax. Learn how to design a multi-user application.
 