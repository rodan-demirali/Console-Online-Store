<!-- # Multilayered Online Store Application

## Task
You have to develop a .NET console application that will simulate the work of an online store.

[Intro](/Documentation/Intro.md)
[General Description](/Documentation/GeneralDescription.md)
[Implement Database structure](/Documentation/DBImplementation.md)
[Implement Guest functionality](/Documentation/GuestFunctionality.md)
[Implement Registered User functionality](/Documentation/RegisteredUserFunctionality.md)
[Implement Administrator functionality](/Documentation/AdministratorFunctionality.md)
 -->

# Console Online Store 🛒

A fully functional, enterprise-grade console e-commerce application built with **C#** and **.NET 8**. This project demonstrates a clean **N-Tier Architecture**, robust state management, and strict adherence to modern coding standards.

## 🌟 Key Features

- **Role-Based Access Control:** Distinct menus and capabilities for Guests, Registered Customers, and Administrators.
- **Secure Authentication:** Passwords are cryptographically hashed using modern `SHA256.HashData`.
- **State Machine Logic:** Enforces valid order transitions (e.g., A "New Order" can become "Canceled" or "Paid", but "Delivered" cannot revert to "New Order").
- **Relational Database:** Full integration with Entity Framework Core and SQLite for persistent data storage.
- **100% Quality Score:** Codebase is fully optimized, documented, and passes rigorous SonarQube and StyleCop static analysis with zero code smells.

## 🏗️ Architecture & Tech Stack

- **Language:** C# (.NET 8)
- **Data Access:** Entity Framework Core (EF Core), SQLite
- **Design Patterns:** \* N-Tier Architecture (Presentation, BLL, DAL)
  - Repository Pattern
  - Dependency Injection
- **Testing:** NUnit (In-Memory Database testing)

## 🚀 How to Run

1. Clone the repository to your local machine.
2. Open the solution in Visual Studio or your preferred IDE.
3. Set `ConsoleApp1` as the Startup Project.
4. Run the application (`Ctrl + F5`). The SQLite database and mock data will generate automatically on the first run.

**Default Administrator Login:**

- **Username:** `admin`
- **Password:** `admin`
