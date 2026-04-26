# Kirana Bazar: Project Study & Architecture Report

## 1. Project Overview
**Kirana Bazar** is a web-based Inventory Management System designed specifically for local grocery stores (Kiranas). The application provides a complete CRUD (Create, Read, Update, Delete) interface to manage product catalogs, track stock levels, organize items into categories, and visualize business metrics through a centralized dashboard.

## 2. Technology Stack
The project is built using modern web development standards with a focus on simplicity, performance, and security.

*   **Backend Framework:** ASP.NET Core Razor Pages (.NET 10)
*   **Programming Language:** C#
*   **Database:** MySQL
*   **Data Access Strategy:** Raw ADO.NET using the `MySql.Data` library (No ORMs like Entity Framework were used, ensuring highly optimized and transparent SQL queries).
*   **Frontend UI:** HTML5, vanilla CSS, Bootstrap 5 (for responsive grids and UI components), Bootstrap Icons, and Google Fonts (Inter).
*   **State Management:** ASP.NET Core Session State and `TempData`.

---

## 3. Core Architectural Concepts

### 3.1. The Razor Pages Pattern
Unlike the traditional MVC (Model-View-Controller) pattern, Razor Pages groups files by feature. Each page consists of two linked files:
*   **The View (`.cshtml`):** Contains the HTML markup and Razor syntax (`@`) to render dynamic data.
*   **The PageModel (`.cshtml.cs`):** Acts as the controller/view-model. It contains C# logic, handles HTTP requests (`OnGet`, `OnPost`), interacts with the database, and exposes data properties for the View to render.

### 3.2. Data Binding (`[BindProperty]`)
The application heavily utilizes the `[BindProperty]` attribute in the PageModels. When an HTML form is submitted, ASP.NET Core automatically maps the form input fields (like `name="Product.Name"`) directly to the C# object properties, eliminating the need to manually parse HTTP request bodies.

### 3.3. Session-Based Authentication
To secure the application, a custom authentication system was implemented:
*   **Configuration:** Configured in `Program.cs` using `builder.Services.AddSession()`.
*   **Login Flow:** The `/Landing` page accepts hardcoded credentials. Upon success, an `"IsLoggedIn"` flag is stored in `HttpContext.Session`.
*   **Auth Guards:** Every protected page (Dashboard, Products, Categories) implements an "Auth Guard" at the very beginning of its `OnGet()` method. If the session flag is missing, the user is instantly redirected to the login page.

### 3.4. Secure Database Interaction (ADO.NET)
Instead of relying on an ORM, the project uses manual ADO.NET connections.
*   **Parameterized Queries:** To prevent **SQL Injection** attacks, user inputs are *never* concatenated directly into SQL strings. Instead, `MySqlCommand.Parameters.AddWithValue()` is used exclusively.
*   **Try-Catch Blocks:** Every database interaction is wrapped in robust error handling to prevent application crashes and log errors silently to the console if the database goes offline.

---

## 4. Application Workflow

### Phase 1: Authentication & Onboarding
1. **Landing Page (`/`)**: Unauthenticated users are presented with a hero section and feature highlights.
2. **Login Modal**: Users enter credentials (`admin`/`admin123`). 
3. **Session Initialization**: The `LandingModel` validates the input and sets `HttpContext.Session`.

### Phase 2: The Dashboard (`/dashboard`)
Upon login, users land on the Dashboard.
*   **Aggregate Queries**: The `IndexModel` executes SQL `COUNT()` and `SUM()` functions to calculate the Total Products, Total Categories, Low Stock Items, and Total Inventory Value (Price × Quantity).
*   **Alert Table**: A secondary query fetches a localized list of products where `StockQuantity < 10` to immediately warn the store owner.

### Phase 3: Category Management (`/Categories`)
Categories act as the foundational data layer.
*   **Referential Integrity Guard:** Before a category can be deleted (`Pages/Categories/Delete`), the application runs a `COUNT` query on the `products` table. If any products are currently linked to the category, the application blocks the deletion to prevent orphaned product records and database constraint crashes.

### Phase 4: Product Management (`/Products`)
Products are the core entity.
*   **Foreign Key Linking:** When creating or editing a product, a dropdown menu is dynamically populated by querying the `categories` table.
*   **Search & Filtering:** The Products `Index` page handles `GET` parameters (`?search=x&categoryId=y`). The C# code dynamically builds a SQL `WHERE` clause based on the presence of these parameters to filter the list.
*   **Visual Stock Indicators:** The Razor View includes inline `if/else` logic to render colored Bootstrap badges (Red for low stock, Yellow for medium, Green for healthy stock).

---

## 5. UI/UX and Feedback Mechanisms

*   **Global Layout (`_Layout.cshtml`)**: Contains the shared navigation bar, footer, and CSS variables. This ensures UI consistency across all pages and single-source-of-truth editing.
*   **TempData for Flash Messages**: After a successful CRUD operation (like creating a product), a message is stored in `TempData["SuccessMessage"]`. Because `TempData` survives exactly one HTTP redirect, it allows the user to be redirected back to the Index page while still seeing a green "Product Created Successfully" alert. A small JavaScript snippet auto-dismisses these alerts after 4 seconds.
*   **Design System**: A strict color palette is enforced (Kirana Green `#198754`). Shadows, hover animations (`transform: translateY(-2px)`), and rounded corners give the application a premium, modern feel distinct from generic bootstrap templates.

## 6. Conclusion
The Kirana Bazar project demonstrates a robust, monolithic web application architecture. By bypassing bulky ORMs in favor of direct ADO.NET, the application remains lightweight and highly performant. The use of Razor Pages keeps frontend markup tightly coupled to its specific backend logic, making the codebase highly maintainable and easy to scale as the store's needs grow.
