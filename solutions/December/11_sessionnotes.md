# **TAP Session Notes – December 24, 2026**

## **Topic: Reusable Web APIs and Project Backlog Management**

**Mentor:** Ravi Tambade\
**Program:** Transflower Acceleration Program (TAP)\
**Project Context:** React + ASP.NET Core Web API – Online Shopping Application

### **1. Introduction: Think in Business Capabilities, Not Just Screens**

Imagine a team developing an Online Shopping Application.

The application needs several capabilities:

- User Login
- User Registration
- Product Entry
- Product Editing
- Product Removal

A beginner may think of these as five screens to develop.

An experienced software engineer thinks differently:

- What business capability does each requirement represent?
- Which API should expose that capability?
- What data does it need?
- Which team member can develop it independently?
- How will all components work together?

This shift in thinking moves students from simply writing code towards designing software solutions.

### **2. Reusable and Isolated Web APIs**

Ravi Sir recommended building separate, reusable Web APIs instead of putting every operation into one tightly coupled application module.

For the Online Shopping Application, consider two independent API capabilities.

**A. Authentication API**

Responsible for user identity and access.

| Endpoint             | HTTP method | Responsibility      |
| -------------------- | ----------- | ------------------- |
| `/api/auth/register` | POST        | Register a user     |
| `/api/auth/login`    | POST        | Authenticate a user |

**B. Product Catalog API**

Responsible for product information and catalog management.

| Endpoint             | HTTP method | Responsibility     |
| -------------------- | ----------- | ------------------ |
| `/api/products`      | GET         | Fetch all products |
| `/api/products/{id}` | GET         | Fetch one product  |
| `/api/products`      | POST        | Add a product      |
| `/api/products/{id}` | PUT         | Edit a product     |
| `/api/products/{id}` | DELETE      | Remove a product   |

The two APIs have different responsibilities, data models, and business rules.

They can be developed, tested, deployed, and reused independently, subject to the application's integration requirements.

### **3. Understanding the Product Backlog**

A Product Backlog is an ordered collection of requirements, features, improvements, and technical work needed to build a product.

For the Online Shopping Application, the backlog can be organized as follows:

| ID     | Product Backlog Item | Business Capability | Priority |
| ------ | -------------------- | ------------------- | -------- |
| PBI-01 | User Login           | Authentication      | High     |
| PBI-02 | User Registration    | Authentication      | High     |
| PBI-03 | Product Entry        | Product Catalog     | High     |
| PBI-04 | Product Edit         | Product Catalog     | Medium   |
| PBI-05 | Product Removal      | Product Catalog     | Medium   |

Each backlog item can be converted into user stories.

**Example: User Login**

As a registered customer, I want to log in using my username and password so that I can access the shopping application.

Acceptance criteria:

- User can enter username and password.
- Frontend sends credentials to the login API.
- Backend validates the credentials.
- Successful login returns an appropriate response.
- Invalid credentials return an authentication error.
- The frontend displays the result.

**Example: Product Entry**

As an administrator, I want to add a product with its name, price, and description so that customers can view it in the catalog.

Acceptance criteria:

- Administrator can enter product details.
- Frontend submits product information.
- Backend validates the request.
- Product is saved in the database.
- API returns the created product.

### **4. Breaking the Backlog into Development Components**

One important lesson is that a user story may require changes across multiple application layers.

For example, consider Product Entry.

**Product Entry – Work Breakdown**

**Frontend Task**

Create `AddProduct.tsx` with product entry form and submit handler.

**Backend Task**

Implement `POST /api/products` with request validation.

**Database Task**

Create the Products table with appropriate columns and constraints.

**Integration Task**

Connect the frontend, API, and database; verify successful product creation.

This breakdown makes the work visible and allows different developers to contribute to the same feature.

### **5. Parallel Development Through Squad Allocation**

Ravi Sir highlighted an important industry practice: multiple team members can work simultaneously on different layers of the same application.

Consider a team of six developers.

| Team member | Responsibility                          |
| ----------- | --------------------------------------- |
| Developer 1 | Authentication database tables          |
| Developer 2 | Authentication Web APIs                 |
| Developer 3 | Login and Registration React components |
| Developer 4 | Product database tables                 |
| Developer 5 | Product Catalog Web APIs                |
| Developer 6 | Product management React components     |

## **Parallel Development Model**

**Product Backlog**

Login · Register · Add · Edit · Remove Product

**Authentication Squad**

Database

Web API

React UI

**Product Squad**

Database

Web API

React UI

**Integration and Testing**

Connect components and validate end-to-end user stories.

The key to parallel development is agreeing on interfaces before implementation begins.

For example, the Product API developer and React developer should agree on the request and response structure before coding independently.

### **6. Contract-First Development**

Suppose the Product API developer is building an endpoint while the React developer is building the product form.

They should agree on a common contract.

**POST&#x20;**`/api/products`

Request:

```json
{
    "name": "Laptop",
    "description": "Development laptop",
    "price": 55000
}
```

Response:

```json
{
    "id": 101,
    "name": "Laptop",
    "description": "Development laptop",
    "price": 55000
}
```

Once the contract is agreed upon:

- Frontend developers can use mock responses.
- Backend developers can implement the endpoint.
- Database developers can prepare the schema.
- Integration can happen after individual components are ready.

This reduces dependency-related delays.

### **7. Project Backlog and Sprint Execution**

The backlog can be organized into small development sprints.

An illustrative two-sprint plan:

| Sprint   | Features                                       | Expected outcome                         |
| -------- | ---------------------------------------------- | ---------------------------------------- |
| Sprint 1 | User Login, User Registration, Product Listing | Basic authentication and product viewing |
| Sprint 2 | Product Entry, Product Edit, Product Removal   | Product management functionality         |

Each backlog item should have:

1. User story.
2. Acceptance criteria.
3. API specification.
4. Database requirements.
5. Frontend requirements.
6. Test cases.
7. Definition of Done.

**Definition of Done:** A feature is not complete merely because its code is written. It should be implemented, tested, integrated, and demonstrated against its acceptance criteria.

### **8. Practical Lab: Build an Online Shopping Application as a Team**

**Problem statement:** Develop a small Online Shopping Application using React, ASP.NET Core Web API, and a relational database.

Divide the students into two squads.

**Squad A – Authentication**

- Create Users database table.
- Develop Register API.
- Develop Login API.
- Create Login and Registration React components.
- Test successful and unsuccessful login scenarios.

**Squad B – Product Catalog**

- Create Products database table.
- Develop GET Products API.
- Develop POST Product API.
- Develop PUT Product API.
- Develop DELETE Product API.
- Create Product List and Product Management React components.

**Joint integration:**

- Connect React to both APIs.
- Verify data transportation using JSON.
- Test the complete application.
- Demonstrate the user stories.

### **9. Learning Outcomes**

After this session, students should be able to:

- Understand reusable and independently testable Web APIs.
- Separate Authentication and Product Catalog responsibilities.
- Identify and organize Product Backlog Items.
- Convert business requirements into user stories.
- Break user stories into frontend, backend, and database tasks.
- Allocate work across development squads.
- Understand parallel development and its dependencies.
- Apply contract-first development.
- Integrate independently developed components.

### **Mentor's Takeaway**

Think about a software project as a team sport.

A football team does not ask every player to perform the same responsibility. Each player has a role, but everyone works towards the same goal.

Software engineering works similarly.

One developer designs the database. Another builds the API. Another develops the frontend. But all of them must understand the same requirement and follow the same contract.

**The Product Backlog defines what to build. Architecture defines how components collaborate. Sprint planning defines who builds what. Integration proves that the team has built a working product.**

*Don't distribute coding tasks randomly. Decompose business capabilities, define contracts, assign ownership, and build together.*