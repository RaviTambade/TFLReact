# **Transflower Learning Session**

## **The Journey from Pages to Living Applications – Understanding SPA and React**

The uploaded session material introduces an important concept that should precede React development: **Single Page Application (SPA)**.

The central teaching message is:

> SPA is not about React or Angular. SPA is about thinking in systems, not pages.

This is a natural continuation of the React Learning Roadmap.

## **1. Learning objectives**

By the end of this session, students should be able to:

1. Explain traditional Multi-Page Applications (MPA).
2. Understand Single Page Application architecture.
3. Differentiate SPA and MPA.
4. Explain how React supports SPA development.
5. Understand component-based architecture.
6. Explain state-driven UI updates.
7. Understand client-side routing.
8. Describe how React communicates with backend REST APIs.

## **2. The classroom analogy**

**MPA – Railway Reservation Office**

Every task requires another entry and a new page request.


**SPA – Modern Airport**

Enter once. Navigate between different facilities without leaving the application.

## **3. Understanding the architecture**

**Traditional MPA flow**

```plaintext
User
 |
 v
Browser
 |
 | HTTP Request
 v
Web Server
 |
 | Generate HTML
 v
Browser
 |
 | Full Page Reload
 v
New Page
```

**Modern SPA flow**

```plaintext
User
 |
 v
React Application
 |
 v
React Component
 |
 v
User Interaction
 |
 v
State Change
 |
 v
UI Re-render
 |
 v
Fetch API
 |
 v
Backend REST API
 |
 v
JSON Response
 |
 v
Updated UI
```

The important distinction:

- MPA: Navigation commonly requests a new HTML document.
- SPA: Navigation and interaction commonly update the existing application without a full document reload.

## **4. SPA vs MPA**

| Dimension    | SPA                               | MPA                          |
| ------------ | --------------------------------- | ---------------------------- |
| HTML loading | Initially one document            | Multiple documents           |
| Navigation   | Client-side                       | Usually server-side          |
| UI updates   | Dynamic                           | Often full-page              |
| State        | Often maintained in browser       | Often reconstructed          |
| SEO          | Requires additional consideration | Traditionally simpler        |
| Examples     | Gmail, Google Maps                | Traditional content websites |

**Mentor observation:** Neither architecture is universally superior. Engineers select architecture according to product requirements.

## **5. How React fits into SPA**

React provides several important capabilities:

**Component-Based Architecture**

Break the application into reusable components.

```plaintext
App
 |
 +-- Header
 |
 +-- Sidebar
 |
 +-- ProductList
 |      |
 |      +-- ProductCard
 |
 +-- Footer
```

**Virtual DOM**

React uses reconciliation to determine the necessary DOM updates when the rendered output changes.

**React Router**

Navigates between components without a full browser document reload.

**State Management**

State represents changing application data. React updates the UI when relevant state changes.

## **6. Hands-on classroom exercise**

Ask students to build a simple product application.

**Problem statement: Transflower Retail Store**

Requirements:

- Display a list of products.
- Navigate to product details.
- Add products to cart.
- Display cart count.
- Fetch products from REST API.
- Maintain cart state.

Expected architecture:

```plaintext
             App.tsx
                |
        BrowserRouter
                |
          Routes / Views
                |
       +--------+--------+
       |        |        |
     Home    Products    Cart
                |
           ProductList
                |
           ProductCard
                |
           ProductService
                |
             Fetch()
                |
          ASP.NET Core API
                |
             Database
```

## **7. Knowledge-check questions**

**SPA & React Quiz**

0/5 answered

**1. What is the main characteristic of an SPA?**

Multiple HTML documents for navigation

Dynamic updates without full document reload

No JavaScript required



**2. What is the responsibility of React components?**

Manage database tables

Build reusable UI elements

Host REST APIs



**3. What happens when React state changes?**

The browser always reloads

React schedules an update and renders the affected UI

The server generates a new HTML document



**4. Which technology provides client-side routing?**

React Router

SQL Server

Entity Framework



**5. How does React commonly communicate with a backend?**

Direct database access

REST APIs using HTTP

Direct access to server memory

Submit answers

## **8. Mentor's conclusion**

I would conclude this session with three statements on the classroom board:

1. **MPA:** Think in pages.
2. **SPA:** Think in applications.
3. **React:** Think in components and state.

> First understand how a web application works. Then understand how React helps us build one.

That is how we move students from HTML pages to interactive applications, and eventually to full-stack software engineering.

*Source: Transflower Learning Session – The Journey from Pages to Living Applications.*