# **TAP Session Notes – December 24, 2026**

## **Topic: Solution Architecture and Data Repositories**

**Mentor:** Ravi Tambade – Transflower

### **1. Understanding Solution Architecture**

Ravi Sir explained how to design the solution architecture for an Online Shopping Application by mapping business requirements and product backlog user stories to software components and development squads.

The objective is to divide a large application into smaller, manageable projects with clearly defined responsibilities.

**Example: Online Shopping Application**

```plaintext
             ONLINE SHOPPING SYSTEM
                       |
          +------------+------------+
          |                         |
       FRONTEND                  BACKEND
       (React)                (ASP.NET Core)
                                   |
                    +--------------+-------------+
                    |                            |
                 WEB API                     DATA PROJECT
                    |                            |
                    |                       Repositories
                    |                            |
                    |               +------------+-----------+
                    |               |                        |
                    |          UserRepository          ProductRepository
                    |               |                        |
                    +---------------+------------------------+
                                    |
                              DATA STORAGE
                                    |
                            +-------+-------+
                            |               |
                         JSON Files       MySQL
```

### **2. Mapping Product Backlog to Solution Architecture**

The architecture should emerge from business requirements and user stories.

For example:

| User Story                                    | Squad                | Backend Component      |
| --------------------------------------------- | -------------------- | ---------------------- |
| As a user, I want to register                 | Authentication Squad | User API               |
| As a user, I want to log in                   | Authentication Squad | Authentication Service |
| As a customer, I want to view products        | Product Squad        | Product API            |
| As a customer, I want to search products      | Product Squad        | Product Repository     |
| As a customer, I want to add products to cart | Shopping Cart Squad  | Cart API               |
| As a customer, I want to place orders         | Order Squad          | Order API              |

**Important concept:** User stories describe what the business needs. Architecture identifies the software components required to implement those needs.

### **3. Understanding Solution Projects**

The discussion introduced the idea of organizing an application into multiple projects.

A typical ASP.NET Core solution can contain:

```plaintext
OnlineShopping.sln
       |
       +-- OnlineShopping.WebAPI
       |       |
       |       +-- Controllers
       |       +-- Program.cs
       |
       +-- OnlineShopping.Data
       |       |
       |       +-- DbContext
       |       +-- Configurations
       |
       +-- OnlineShopping.Models
       |       |
       |       +-- User.cs
       |       +-- Product.cs
       |
       +-- OnlineShopping.Repositories
       |       |
       |       +-- UserRepository.cs
       |       +-- ProductRepository.cs
       |
       +-- OnlineShopping.Services
               |
               +-- UserService.cs
               +-- ProductService.cs
```

Each project has a separate responsibility.

| Project      | Responsibility                      |
| ------------ | ----------------------------------- |
| WebAPI       | Handles HTTP requests and responses |
| Models       | Defines application entities        |
| Data         | Manages database connectivity       |
| Repositories | Implements data access operations   |
| Services     | Implements business logic           |

### **4. Serialization and Database Connectivity**

Ravi Sir discussed two approaches to persisting application data.

**Approach 1: Serialization**

Objects can be converted into JSON and stored in files.

Example:

```csharp
var json = JsonSerializer.Serialize(products);

File.WriteAllText("products.json", json);
```

To retrieve the data:

```csharp
var json = File.ReadAllText("products.json");

var products =
    JsonSerializer.Deserialize<List<Product>>(json);
```

**Approach 2: ORM / Data Access Framework**

Instead of manually managing JSON files, applications can use ORM frameworks such as Entity Framework Core.

```plaintext
C# Objects
    |
    v
Entity Framework Core
    |
    v
Database Provider
    |
    v
MySQL Database
```

Entity Framework Core maps C# objects to relational database tables and provides database querying and persistence capabilities.

### **5. Understanding Repository Pattern**

A Repository provides an abstraction between business logic and data storage.

For example, a Product Repository handles product-related data operations.

```csharp
public class ProductRepository
{
    public List<Product> GetAll()
    {
        // Retrieve products
        return new List<Product>();
    }

    public Product? GetById(int id)
    {
        // Retrieve product by ID
        return null;
    }

    public void Add(Product product)
    {
        // Insert product
    }
}
```

Similarly, a User Repository handles user-related data operations.

```csharp
public class UserRepository
{
    public User? GetByUsername(string username)
    {
        // Retrieve user
        return null;
    }

    public void Add(User user)
    {
        // Register user
    }
}
```

These examples illustrate responsibilities; actual implementations would connect to JSON storage or a database.

### **6. Understanding the Complete Request Flow**

Consider a customer requesting the product catalog.

```plaintext
       REACT COMPONENT
              |
              | fetch("/api/products")
              v
        PRODUCTS API
              |
              v
       PRODUCT CONTROLLER
              |
              v
        PRODUCT SERVICE
              |
              v
       PRODUCT REPOSITORY
              |
              v
       ENTITY FRAMEWORK CORE
              |
              v
          MYSQL DB
```

Each component has a specific responsibility:

1. React initiates the request.
2. API receives the HTTP request.
3. Controller handles the endpoint.
4. Service executes business rules.
5. Repository accesses product data.
6. ORM communicates with the database.
7. Response travels back to React.

### **7. Key Learning Outcomes**

Students should understand:

1. How business user stories influence solution architecture.
2. How to divide an application into multiple projects.
3. How squads can work independently on different modules.
4. The difference between serialization and database persistence.
5. What ORM frameworks do.
6. Why repositories are useful.
7. The responsibilities of UserRepository and ProductRepository.
8. How Web API, Services, Repositories and Databases collaborate.

### **8. Practical Assignment – Online Shopping Backend**

Build a modular ASP.NET Core backend for an Online Shopping Application.

**Phase 1 – Basic Architecture**

- Create an ASP.NET Core Web API project.
- Create Models and Data projects.
- Implement Product and User models.

**Phase 2 – Repository Development**

- Create ProductRepository.
- Create UserRepository.
- Initially use JSON file serialization.

**Phase 3 – Service Development**

- Implement ProductService.
- Implement UserService.
- Introduce business rules.

**Phase 4 – Database Integration**

- Integrate Entity Framework Core.
- Configure MySQL connectivity.
- Replace JSON file persistence with database persistence.

**Phase 5 – Frontend Integration**

- Connect React components to Web API endpoints.
- Implement product listing and registration.
- Test CRUD operations.

### **9. Mentor's Takeaway**

> Don't start building classes randomly. Start with business requirements, identify responsibilities, define boundaries, and then create projects.

A good software architecture is not about creating more projects or writing more interfaces.

It is about managing complexity through separation of responsibilities.

**Remember:**

- User stories define requirements.
- Architecture defines boundaries.
- Services implement business rules.
- Repositories manage data access.
- Databases provide persistence.
- APIs connect independent applications.

**The real engineering skill is learning how to transform a product backlog into a working software system.**