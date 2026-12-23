# **Transflower TAP – Today's Session Notes**

23 December 2026 | React, TypeScript, UI Routing, Local Storage and REST API Integration

Today's TAP session focused on building an understanding of how a modern React application is architected, how components communicate, and how frontend applications interact with data persistence mechanisms.

The central theme was **moving from component-level programming towards application-level software engineering.**

## **1. Topics covered today**


**1. React UI Routing**

- Why traditional HTML anchor navigation is insufficient for SPA experiences.
- Installing `react-router-dom`.
- `BrowserRouter`, `Routes`, `Route`.
- `Link`, `NavLink`, `Navigate`.
- Nested routing and URL parameters.


**2. Browser Storage**

- Local Storage
- Session Storage
- Cookies
- IndexedDB
- Browser extension storage
- Storage Buckets
- `JSON.stringify()` and `JSON.parse()`.


**3. Product Service Architecture**

- Product interface and entities.
- Product Service class.
- CRUD operations.
- Array methods: `map`, `filter`, `find`, `reduce`, `splice`.
- Spread operator.
- Separation of concerns.


**4. React Hooks and REST API**

- `useState()`
- `useEffect()`
- Asynchronous programming.
- `try...catch`.
- Fetching data using REST APIs.
- Connecting React frontend with backend services.

## **2. Application architecture discussed**

One of the important learning outcomes was understanding the separation of application responsibilities.

```plaintext
                 React Application
                        |
                 Application Routes
                        |
             +----------+----------+
             |          |          |
           Login     Product      Cart
             |        Pages        |
             |          |          |
             +----------+----------+
                        |
                  Service Layer
                        |
                 Repository Layer
                        |
              +---------+---------+
              |                   |
          Local Storage        REST API
              |                   |
          Browser Data       ASP.NET Core
                                  |
                               Database
```

This architecture allows us to change the underlying data source without unnecessarily changing the UI components.

## **3. Important programming concepts**

| Concept         | Practical application        |
| --------------- | ---------------------------- |
| Interface       | Define Product structure     |
| Class           | Implement Product Service    |
| CRUD            | Manage product information   |
| JSON.stringify  | Convert objects into strings |
| JSON.parse      | Convert strings into objects |
| Spread operator | Copy and extend objects      |
| reduce()        | Calculate or generate values |
| filter()        | Select matching products     |
| find()          | Find product using ID        |
| map()           | Generate UI elements         |
| useState()      | Manage component state       |
| useEffect()     | Manage side effects          |
| fetch()         | Invoke REST APIs             |

## **4. SOLID principles discussed**

Three important principles were introduced:

- **SRP – Single Responsibility Principle:** Product Service manages product data operations; Product List component manages presentation.
- **OCP – Open/Closed Principle:** Design components so that implementations can be extended without unnecessary modification.
- **LSP – Liskov Substitution Principle:** Substitutable implementations should preserve the expected behavior of their contracts.

An important architectural exercise was replacing Local Storage operations with REST API operations while keeping the UI responsibilities largely unchanged.

## **5. Important architecture comparison**

**Version 1 – Local Storage**

```plaintext
React Component
      |
      v
Product Service
      |
      v
Local Storage
      |
      v
Browser
```

**Version 2 – REST API**

```plaintext
React Component
      |
      v
Product Service
      |
      v
Fetch()
      |
      v
ASP.NET Core Web API
      |
      v
Database
```

Architectural learning

The UI should not need to know all the details of where the data is stored.

## **6. Practical assignments for students**

Based on today's session, students should complete these exercises:

1. Create a React application with Login, Register, Counter and Product components.
2. Implement routing using `react-router-dom`.
3. Create nested routes for Product Details, Edit Product and Add to Cart.
4. Create a Product interface in TypeScript.
5. Implement Product Service using Local Storage.
6. Implement Add, Update, Delete and Get All operations.
7. Replace Local Storage with REST API calls using `fetch()`.
8. Display products using React `map()`.
9. Handle asynchronous operations and exceptions.
10. Maintain separation between components and services.

## **7. What students should understand after today's session**

The most important lesson is not React Router or Local Storage syntax.

It is the ability to think about an application as a collection of independent responsibilities.

**The software engineering thought process**

1. Identify entities.
2. Define responsibilities.
3. Create services.
4. Separate data access from presentation.
5. Define application navigation.
6. Connect components through state.
7. Integrate external REST APIs.
8. Apply SOLID principles.

## **8. Next learning direction**

The next logical step is to build a complete React + ASP.NET Core E-Commerce application.

```plaintext
React + TypeScript
       |
       v
React Router
       |
       v
Product / Cart / Login
       |
       v
Service Layer
       |
       v
Fetch API
       |
       v
ASP.NET Core Web API
       |
       v
Entity Framework Core
       |
       v
MySQL Database
```

**Mentor's closing message**

> Yesterday, we were learning how to write components.
>
> Today, we started learning how to connect components.
>
> Tomorrow, we should learn how to design an application.
>
> Remember: A good programmer writes functions. A good software engineer designs responsibilities, relationships and interactions.

