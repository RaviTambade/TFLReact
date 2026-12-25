# **TAP Learning Session: React + TypeScript + ASP.NET Core**

## **Authentication and Authorization – JWT, Protected Routes and Role-Based Access Control**

### **1. The story: How does a Student Management Portal recognize you?**

Imagine a Student Management Portal used by three types of people:

- Student
- Mentor
- Administrator

Each person logs in using their credentials.

But should every user see the same dashboard?

**Student:** No, Sir. A student should see courses and attendance. A mentor should see students and assessments. An administrator should manage the entire portal.

Correct!

This introduces two important concepts:

- **Authentication:** Who are you?
- **Authorization:** What are you allowed to do?

Think of an office building.

At the entrance, the security guard checks your identity. That is authentication.

After entering, your access card determines which rooms you can enter. That is authorization.

**User enters credentials**

**Authentication**

Verify username and password

**Authorization**

Check roles and permissions

**Display permitted dashboard and resources**

### **2. Authentication vs Authorization**

| Authentication                     | Authorization                              |
| ---------------------------------- | ------------------------------------------ |
| Verifies identity                  | Checks access rights                       |
| Happens during login               | Happens when accessing protected resources |
| Uses credentials or identity proof | Uses roles, claims and policies            |
| Example: Is this Ravi?             | Can Ravi access the Admin Dashboard?       |

A user can be authenticated but not authorized to access a particular resource.

For example, a student can successfully log in but should not be able to delete another student's record.

### **3. Understand JWT**

JWT stands for **JSON Web Token**.

It is a compact token format commonly used to represent claims about an authenticated user.

After successful login, the ASP.NET Core backend can issue a signed JWT to the React application.

The React application sends the token with subsequent API requests.

```plaintext
React Login Form
       |
       | username + password
       v
ASP.NET Core Authentication API
       |
       | Verify credentials
       v
JWT Issued
       |
       v
React receives token
       |
       | Authorization: Bearer <token>
       v
Protected ASP.NET Core API
       |
       | Validate token
       v
Return authorized response
```

### **4. Anatomy of a JWT**

A JWT commonly has three parts:

```plaintext
HEADER.PAYLOAD.SIGNATURE
```

| Part      | Purpose                                 |
| --------- | --------------------------------------- |
| Header    | Token type and signing algorithm        |
| Payload   | Claims such as user ID, role and expiry |
| Signature | Protects token integrity                |

Example decoded payload:

```json
{
  "sub": "101",
  "name": "Amit",
  "role": "Student",
  "exp": 1893456000
}
```

Important: JWT payloads are normally encoded, not encrypted. Anyone possessing a token can generally decode its payload. Never place passwords, secrets or sensitive personal data inside it.

### **5. Build the authentication API in ASP.NET Core**

Let's start with the backend because security must be enforced by the server.

Our React application is only the client. It must never be trusted to decide whether a user is allowed to access protected business data.

**Step 1: Install JWT Bearer authentication**

In the ASP.NET Core Web API project:

```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
```

**Step 2: Configure JWT settings**

For learning purposes, we can define these settings in `appsettings.json`:

```json
{
  "Jwt": {
    "Issuer": "TransflowerAPI",
    "Audience": "TransflowerReactApp",
    "ExpiryMinutes": 30
  }
}
```

The signing key must be stored securely outside source control, such as in development user secrets or a production secret manager. Never commit a real signing key to Git.

**Step 3: Configure authentication middleware**

In `Program.cs`:

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var jwtSettings = builder.Configuration.GetSection("Jwt");

var signingKey = builder.Configuration["Jwt:SigningKey"]
    ?? throw new InvalidOperationException(
        "JWT signing key is not configured.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings["Issuer"],

                ValidateAudience = true,
                ValidAudience = jwtSettings["Audience"],

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(signingKey)
                ),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(1)
            };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

Notice the middleware order:

1. `UseAuthentication()` identifies the user.
2. `UseAuthorization()` checks whether the identified user has permission.

This order matters.

### **6. Create a login endpoint**

A real application should use ASP.NET Core Identity or another established identity solution for user management, password hashing, account lockout and credential verification.

For our learning example, assume an `IUserService` securely verifies credentials and returns a user record.

```csharp
public record LoginRequest(
    string Email,
    string Password
);

public record UserInfo(
    int Id,
    string Email,
    string Role
);
```

The controller:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;

    public AuthController(
        IConfiguration configuration,
        IUserService userService)
    {
        _configuration = configuration;
        _userService = userService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var user = await _userService.ValidateCredentialsAsync(
            request.Email,
            request.Password
        );

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password"
            });
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:SigningKey"]!
            )
        );

        var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );

        return Ok(new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(token),

            user = new UserInfo(
                user.Id,
                user.Email,
                user.Role
            )
        });
    }
}
```

`IUserService` and its `ValidateCredentialsAsync()` method are application-specific. They must verify passwords using a secure password-hashing implementation, not by comparing plaintext passwords.

The example illustrates token creation, not a complete production authentication system.

### **7. Protect backend APIs**

Now create a protected Students API.

```csharp
[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(new[]
        {
            new { Id = 1, Name = "Amit" },
            new { Id = 2, Name = "Priya" }
        });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        return NoContent();
    }
}
```

Understand the difference:

```csharp
[Authorize]
```

Only authenticated users can access the endpoint.

```csharp
[Authorize(Roles = "Admin")]
```

Only authenticated users with the Admin role can access the endpoint.

An authenticated student trying to delete a record receives `403 Forbidden`.

An unauthenticated request to a protected endpoint normally receives `401 Unauthorized`.

### **8. Understand HTTP security responses**

| Status code | Meaning               | Example                              |
| ----------- | --------------------- | ------------------------------------ |
| 200         | OK                    | Login or API request succeeded       |
| 201         | Created               | Student registered                   |
| 400         | Bad Request           | Invalid input                        |
| 401         | Unauthorized          | Missing or invalid credentials/token |
| 403         | Forbidden             | User lacks permission                |
| 404         | Not Found             | Resource does not exist              |
| 500         | Internal Server Error | Unexpected server failure            |

Remember:

- **401:** The request has not established an acceptable authenticated identity.
- **403:** The server understands the identity but denies access.

### **9. Create React authentication types**

Now move to the React frontend.

`src/types/Auth.ts`

```typescript
export interface LoginRequest {
    email: string;
    password: string;
}

export interface AuthUser {
    id: number;
    email: string;
    role: string;
}

export interface LoginResponse {
    accessToken: string;
    user: AuthUser;
}
```

These types describe the contract between the React application and the ASP.NET Core login API.

### **10. Create the authentication service**

`src/services/AuthService.ts`

```typescript
import type {LoginRequest, LoginResponse} from "../types/Auth";

const API_URL =import.meta.env.VITE_API_URL ??"https://localhost:7001/api";

export const AuthService = {

    async login(credentials: LoginRequest): Promise<LoginResponse> {

        const response = await fetch(
            `${API_URL}/auth/login`,
            {
                method: "POST",
                headers: {"Content-Type": "application/json"},
                body: JSON.stringify(credentials)
            }
        );

        if (!response.ok) {
            throw new Error("Invalid email or password");
        }

        return response.json() as Promise<LoginResponse>;
    }
};
```

This service only communicates with the login endpoint. The authentication state will be managed separately.

### **11. Where should we store the JWT?**

This is an important engineering decision.

A common beginner approach is:

```typescript
localStorage.setItem("token", accessToken);
```

But storing bearer tokens in `localStorage` exposes them to JavaScript running in the page. If an attacker exploits an XSS vulnerability, they may steal the token.

For a browser application, consider these approaches:

| Storage approach       | Consideration                                                                         |
| ---------------------- | ------------------------------------------------------------------------------------- |
| `localStorage`         | Persistent, but accessible to JavaScript                                              |
| `sessionStorage`       | Tab-scoped persistence, but accessible to JavaScript                                  |
| In-memory state        | Not persistent across page reloads                                                    |
| HttpOnly Secure cookie | JavaScript cannot read it; requires CSRF protections and careful cookie configuration |

**Recommended production direction:** For many first-party browser applications, use a backend-for-frontend (BFF) or a carefully designed cookie-based session using `HttpOnly`, `Secure` and appropriate `SameSite` settings. Protect cookie-authenticated state-changing requests against CSRF.

For this teaching exercise, we will keep the access token in React memory using Context. This avoids writing it to browser storage, but refreshing the page loses the token. Production applications need a deliberate session-renewal design.

### **12. Create AuthContext**

React Context lets components across the application access authentication state without passing props through every level.

`src/context/AuthContext.tsx`

```typescript
import {createContext,useContext,useState} from "react";
import type { ReactNode } from "react";
import type { AuthUser } from "../types/Auth";

interface AuthContextType {
    user: AuthUser | null;
    token: string | null;

    login: (user: AuthUser,token: string) => void;
    logout: () => void;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({children}: {children: ReactNode}) {

    const [user, setUser] =useState<AuthUser | null>(null);
    const [token, setToken] =useState<string | null>(null);

    function login(user: AuthUser,token: string) {
        setUser(user);
        setToken(token);
    }

    function logout() {
        setUser(null);
        setToken(null);
    }

    return (

        <AuthContext.Provider value={{user,token,login,logout}}>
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

What did we build?

- `AuthContext` – the shared authentication state container.
- `AuthProvider` – makes authentication state available.
- `useAuth()` – provides a convenient way to access it.
- `login()` – stores the authenticated user and token in memory.
- `logout()` – clears the authentication state.

### **13. Configure AuthProvider**

Update `main.tsx`:

```typescript
import React from "react";
import ReactDOM from "react-dom/client";

import App from "./App";

import { AuthProvider } from "./context/AuthContext";

ReactDOM.createRoot(document.getElementById("root")!).render(

    <React.StrictMode>
        <AuthProvider>
            <App />
        </AuthProvider>
    </React.StrictMode>
);
```

Now any component inside `App` can access the authentication context.

### **14. Build the Login component**

`src/components/Login.tsx`

```typescript
import { useState } from "react";
import { useNavigate } from "react-router-dom";

import { AuthService } from "../services/AuthService";
import { useAuth } from "../context/AuthContext";

function Login() {

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);
    const { login } = useAuth();
    const navigate = useNavigate();

    async function handleLogin(event: React.FormEvent<HTMLFormElement>) {

        event.preventDefault();

        setLoading(true);
        setError("");

        try {

            const result = await AuthService.login({email,password});

            login(result.user,result.accessToken);

            navigate("/dashboard", {replace: true});

        }
        catch {
            setError("Login failed. Check your credentials.");
       }
        finally {

            setLoading(false);

        }
    }

    return (

        <div>

            <h2>Student Portal Login</h2>

            <form onSubmit={handleLogin}>

                <input
                    type="email"
                    placeholder="Email"
                    value={email}
                    onChange={e => setEmail(e.target.value)}
                    required
                />

                <input
                    type="password"
                    placeholder="Password"
                    value={password}
                    onChange={e => setPassword(e.target.value)}
                    required
                />

                <button
                    type="submit"
                    disabled={loading}
                >
                    {loading ? "Logging in..." : "Login"}
                </button>

            </form>

            {error && <p>{error}</p>}

        </div>
    );
}

export default Login;
```

The login process now looks like this:

```plaintext
Login Component
      |
      v
AuthService.login()
      |
      v
POST /api/auth/login
      |
      v
ASP.NET Core verifies credentials
      |
      v
JWT + User Information
      |
      v
AuthContext.login()
      |
      v
Navigate to Dashboard
```

### **15. Send JWT with protected API requests**

After login, the React application needs to send the token with protected API calls.

Create an authenticated API client.

`src/services/AuthenticatedApi.ts`

```typescript
const API_URL =
    import.meta.env.VITE_API_URL ??
    "https://localhost:7001/api";

export async function authenticatedFetch(
    endpoint: string,
    token: string,
    options: RequestInit = {}
) {

    const headers = new Headers(options.headers);

    headers.set(
        "Authorization",
        `Bearer ${token}`
    );

    const response = await fetch(
        `${API_URL}${endpoint}`,
        {
            ...options,
            headers
        }
    );

    if (!response.ok) {
        throw new Error(
            `Request failed: ${response.status}`
        );
    }

    return response;
}
```

Example usage:

```typescript
const response = await authenticatedFetch(
    "/students",
    token
);

const students = await response.json();
```

The browser sends a request similar to:

```http
GET /api/students HTTP/1.1
Host: localhost:7001
Authorization: Bearer eyJ...
```

ASP.NET Core JWT middleware validates the token before allowing the request to reach the protected endpoint.

### **16. Implement Protected Routes using React Router**

Imagine someone enters this URL directly:

```plaintext
http://localhost:5173/dashboard
```

Should an unauthenticated visitor see the dashboard?

No.

We need a route guard.

`src/routes/ProtectedRoute.tsx`

```typescript
import { Navigate, Outlet } from "react-router-dom";

import { useAuth } from "../context/AuthContext";

function ProtectedRoute() {

    const { token } = useAuth();

    if (!token) {
        return (<Navigate to="/login" replace />);
    }

    return <Outlet />;
}

export default ProtectedRoute;
```

Understand the logic:

- If the user has no token, redirect to login.
- If the user is authenticated, render the nested route through `Outlet`.

This is a frontend navigation guard, not a security boundary. The backend must independently validate every protected API request.

### **17. Implement Role-Based Access Control**

Now imagine the portal has three dashboards:

| Role    | Dashboard         |
| ------- | ----------------- |
| Student | Student Dashboard |
| Mentor  | Mentor Dashboard  |
| Admin   | Admin Dashboard   |

Create a role-based route guard.

`src/routes/RoleRoute.tsx`

```typescript
import {
    Navigate,
    Outlet
} from "react-router-dom";

import { useAuth } from "../context/AuthContext";

interface RoleRouteProps {
    allowedRoles: string[];
}

function RoleRoute({
    allowedRoles
}: RoleRouteProps) {

    const { user } = useAuth();

    if (!user) {
        return <Navigate to="/login" replace />;
    }

    if (!allowedRoles.includes(user.role)) {
        return <Navigate to="/unauthorized" replace />;
    }

    return <Outlet />;
}

export default RoleRoute;
```

The route guard checks the user's role before displaying a page.

### **18. Configure the application routes**

`src/App.tsx`

```typescript
import {
    BrowserRouter,
    Routes,
    Route
} from "react-router-dom";

import Login from "./components/Login";

import ProtectedRoute from "./routes/ProtectedRoute";
import RoleRoute from "./routes/RoleRoute";

import StudentDashboard from "./components/StudentDashboard";
import MentorDashboard from "./components/MentorDashboard";
import AdminDashboard from "./components/AdminDashboard";

import Unauthorized from "./components/Unauthorized";

function App() {

    return (

        <BrowserRouter>

            <Routes>

                <Route path="/login" element={<Login />} />
                <Route path="/unauthorized" element={<Unauthorized />} />
                <Route element={<ProtectedRoute />}>
                    <Route path="/dashboard" element={<StudentDashboard />} />
                    <Route element={<RoleRoute allowedRoles={["Mentor"]} /> }>
                        <Route path="/mentor" element={<MentorDashboard />} />
                    </Route>
                    <Route element={<RoleRoute allowedRoles={["Admin"]} />}>
                        <Route path="/admin" element={<AdminDashboard />} />
                    </Route>
                </Route>
            </Routes>
        </BrowserRouter>
    );
}

export default App;
```

For a complete application, add the Student role to the Student Dashboard route using the same `RoleRoute` pattern.

### **19. How does backend authorization work with frontend routing?**

This is an important distinction. Suppose a student manually changes the browser URL:

```plaintext
/admin
```

React's RoleRoute can redirect the student. 

But what if the student bypasses React and directly calls:

```plaintext
DELETE /api/students/101
```

The backend must still reject that request. Therefore, enforce authorization on the API:

```csharp

[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    // Delete student from database
    return NoContent();
}
```

**Two layers of protection**

**React Route Guard**

Controls frontend navigation and user experience

**ASP.NET Core Authorization**

Enforces actual access control on protected resources

Frontend guards improve user experience. Backend authorization provides the security enforcement.

### **20. Integrate authentication with TanStack Query**

We have already learned React Query. Now combine both concepts. A protected student query needs an authenticated API request.

```typescript
import { useQuery } from "@tanstack/react-query";

import { useAuth } from "../context/AuthContext";

import { authenticatedFetch } from "../services/AuthenticatedApi";

import type { Student } from "../types/Student";

function StudentList() {

    const { token } = useAuth();

    const query = useQuery({
        queryKey: ["students"],
        enabled: !!token,
        queryFn: async (): Promise<Student[]> => {
            const response = await authenticatedFetch("/students", token!);
            return response.json();
        }

    });

    if (query.isPending) { return <p>Loading students...</p>; }

    if (query.isError) { return <p>{query.error.message}</p>;}

    return (

        <ul>
            {query.data.map(student => (
                <li key={student.id}>
                    {student.name}
                </li>
            ))}
        </ul>
    );
}

export default StudentList;
```

The `enabled` option prevents the query from executing before a token is available.

For production, also consider:

- Including the authenticated user identity in the query key.
- Clearing or removing user-specific cached data on logout.
- Handling token expiry and `401` responses.
- Cancelling requests when authentication changes.

For example:

```typescript
queryKey: ["students", user?.id]
```

This helps distinguish data belonging to different authenticated users.

### **21. Logout functionality**

When the user clicks Logout, we should clear authentication state and user-specific cached data.

Example:

```typescript
import { useNavigate } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";

import { useAuth } from "../context/AuthContext";

function LogoutButton() {

    const { logout } = useAuth();
    const queryClient = useQueryClient();
    const navigate = useNavigate();

    function handleLogout() {

        logout();
        queryClient.clear();

        navigate("/login", {replace: true});
    }

    return (
        <button onClick={handleLogout}>Logout</button>
    );
}

export default LogoutButton;
```

In a cookie-based session design, logout must also call the backend to invalidate the server-side session or revoke the refresh-token/session record and expire the cookie. Clearing React state alone is not sufficient.

### **22. Important security considerations**

| Security concept  | Engineering practice                                          |
| ----------------- | ------------------------------------------------------------- |
| Password storage  | Use a password-hashing solution such as ASP.NET Core Identity |
| JWT signing key   | Store securely; never expose it to React                      |
| Token expiry      | Use short-lived access tokens                                 |
| Refresh tokens    | Rotate, revoke and protect them appropriately                 |
| HTTPS             | Encrypt communication                                         |
| XSS               | Prevent injection; use safe rendering and security controls   |
| CSRF              | Protect cookie-authenticated state-changing requests          |
| API authorization | Enforce roles or policies on the backend                      |
| Logout            | Clear client state and handle server session/token revocation |

**Mentor's reminder:** Hiding an Admin button is not security. Protecting the Admin API is security.

### **23. TAP hands-on laboratory**



Full-stack project

**Build the Transflower Student Management Portal**



Your application should support three roles:
**Student**

Courses, attendance, profile


**Mentor**

Students, assessments, guidance


**Admin**

Users, roles, reports

**Functional requirements**

| Module                | Expected functionality           |
| --------------------- | -------------------------------- |
| Login                 | Verify credentials               |
| Registration          | Register users securely          |
| JWT                   | Issue and validate access tokens |
| AuthContext           | Manage authentication state      |
| Protected Routes      | Prevent unauthorized navigation  |
| RoleRoute             | Restrict pages by role           |
| Authenticated API     | Send bearer token                |
| Backend Authorization | Enforce roles and policies       |
| Logout                | Clear session and cached data    |

**Suggested project structure**

```plaintext
src/
│
├── components/
│   ├── Login.tsx
│   ├── StudentDashboard.tsx
│   ├── MentorDashboard.tsx
│   ├── AdminDashboard.tsx
│   └── LogoutButton.tsx
│
├── context/
│   └── AuthContext.tsx
│
├── routes/
│   ├── ProtectedRoute.tsx
│   └── RoleRoute.tsx
│
├── services/
│   ├── AuthService.ts
│   └── AuthenticatedApi.ts
│
├── types/
│   └── Auth.ts
│
├── App.tsx
└── main.tsx
```

### **24. Mentor's assessment questions**

1. What is the difference between authentication and authorization?
2. What are the three parts of a JWT?
3. Why should a JWT payload not contain passwords?
4. What is the purpose of `Authorization: Bearer`?
5. What is the difference between HTTP 401 and 403?
6. Why is React ProtectedRoute not sufficient to secure an API?
7. What is the role of React Context in authentication?
8. Why should user-specific TanStack Query cache be cleared on logout?
9. Why is localStorage not an ideal place for sensitive bearer tokens?
10. How does backend role-based authorization work?

### **25. The complete architecture**

## **Transflower Full-Stack Application**

**React + TypeScript**

Login · Dashboard · Components · Router

**Authentication and Client State**

AuthContext · Protected Routes · TanStack Query

**ASP.NET Core Web API**

JWT Authentication · Authorization · Business Services

**Database**

Users · Roles · Students · Courses · Attendance

### **Ravi Sir's closing message**

> Authentication answers: Who are you?
>
> Authorization answers: What are you allowed to do?
>
> Frontend architecture manages the user experience. Backend architecture enforces the business rules.
>
> Never trust the browser with your application's security.
>
> A good engineer does not just build a login screen. A good engineer designs a secure identity and access-management system.

