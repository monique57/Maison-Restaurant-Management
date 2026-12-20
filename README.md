# MAISON
### Restaurant Management System â€” v1.0.0

**Serve better. Manage smarter.**

## Project Overview

Maison is a desktop restaurant management application developed
using C#, Windows Forms and SQLite. It simplifies restaurant
operations by integrating menu management, dining table management,
order processing, staff administration and sales reporting into
a single application.

Developed as a Visual Programming graduation project.

## Key Features

- Professional dashboard with sales analytics
- Password authentication and role-based access
- Menu management with search and category filtering
- Interactive dining table management
- Point-of-sale ordering interface
- Automatic order total calculation
- Printable customer receipts and PDF printing
- Sales reports and CSV export
- Persistent SQLite database
- Custom application branding

## Technologies

| Component | Technology |
|---|---|
| Language | C# |
| Framework | .NET 10 |
| User Interface | Windows Forms |
| Database | SQLite |
| Database Access | Microsoft.Data.Sqlite |
| Version Control | Git and GitHub |
| Architecture | Object-Oriented Programming |

## System Architecture

```mermaid
flowchart TD
    A[Administrator or Staff] --> B[Windows Forms Interface]
    B --> C[Authentication Service]
    B --> D[Order Service]
    B --> E[Receipt Service]
    B --> F[Database Access Class]
    C --> F
    D --> F
    E --> F
    F --> G[(SQLite Database)]
```

## Database Design

The application uses six relational database tables.

```mermaid
erDiagram
    USERS ||--o{ ORDERS : creates
    CATEGORIES ||--o{ MENUITEMS : contains
    DININGTABLES ||--o{ ORDERS : hosts
    ORDERS ||--o{ ORDERITEMS : includes
    MENUITEMS ||--o{ ORDERITEMS : references

    USERS {
        INTEGER Id PK
        TEXT Username
        TEXT PasswordHash
        TEXT Salt
        TEXT Role
    }

    CATEGORIES {
        INTEGER Id PK
        TEXT Name
    }

    MENUITEMS {
        INTEGER Id PK
        INTEGER CategoryId FK
        TEXT Name
        INTEGER PriceCents
        INTEGER Active
    }

    DININGTABLES {
        INTEGER Id PK
        TEXT Name
        INTEGER Capacity
    }

    ORDERS {
        INTEGER Id PK
        INTEGER TableId FK
        INTEGER UserId FK
        TEXT CreatedAt
        TEXT Status
    }

    ORDERITEMS {
        INTEGER Id PK
        INTEGER OrderId FK
        INTEGER MenuItemId FK
        INTEGER Quantity
        INTEGER UnitPriceCents
    }
```

## Application Modules

| Module | Responsibility |
|---|---|
| Dashboard | Operational statistics and sales analytics |
| Menu and Categories | Menu CRUD, search and filtering |
| Dining Tables | Seating management and availability |
| Orders | POS, order processing and receipts |
| Sales Reports | Revenue analysis and CSV export |
| Staff Accounts | User administration and permissions |

## Security and Data Integrity

- PBKDF2-SHA256 password hashing with random salts
- Parameterized SQL queries
- Administrator and staff permissions
- Primary and foreign key constraints
- Input validation and exception handling
- Database transactions for order creation
- Integer monetary storage to reduce rounding errors

## Project Structure

```text
Maison-Restaurant-Management/
    Database/
        schema.sql
        seed.sql
    Data.cs
    LoginForm.cs
    MainForm.cs
    ReceiptService.cs
    Program.cs
    Theme.cs
    Maison.csproj
    Maison.ico
    README.md
    TEST-CHECKLIST.md
    .gitignore
```

## Installation and Usage

Requirements:

- Windows
- .NET 10 SDK for development
- .NET 10 Desktop Runtime for the framework-dependent release

Run from Command Prompt:

```cmd
dotnet restore
dotnet build -c Release
dotnet run -c Release
```

On first launch, create an administrator account using a
username of 3â€“40 characters and a password of at least
10 characters.

The SQLite database is initialized automatically and stored
locally in the user's application data directory.

## Testing

Manual testing covers authentication, CRUD operations,
order processing, receipt generation, reporting,
user permissions and database persistence.

## Limitations

Maison is an educational, single-workstation restaurant
management prototype. It does not process real bank card
payments or produce certified fiscal invoices. The local
SQLite database is not encrypted.

## Acknowledgments

The restaurant management concept was inspired by
[Pink-Restaurant](https://github.com/Byan401/Pink-Restaurant).

Maison was implemented with AI-assisted development,
with its own interface, database structure and application
functionality.

## Version

Version 1.0.0

<!-- MAISON-TEAM-START -->
## Project Team

- ABDUL SAMAD HAFIZI
- Areej Asif
- Mary-Monique .C. Igboekwu

Visual Programming Final Project, 2026-2027
<!-- MAISON-TEAM-END -->
