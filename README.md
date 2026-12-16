# Maison — Restaurant Management System

An independently implemented educational C# Windows Forms application for small restaurants. The general concept was inspired by [Pink-Restaurant](https://github.com/Byan401/Pink-Restaurant); its source files and assets are not included. Review your institution's policy on AI assistance and disclose assistance where required.

## Run on Windows

1. Install Visual Studio 2022 (17.8 or later) with the **.NET desktop development** workload and .NET 8 SDK.
2. Open `Maison.csproj` and allow NuGet package restore (`Microsoft.Data.Sqlite`).
3. Press F5. On first launch, create your administrator username and a password of at least 10 characters. There is no shared default password.
4. The application creates a local SQLite database at `%LOCALAPPDATA%\Maison\maison.db`. Demo dishes and tables are initialized once. Currency is TRY.

Alternatively use `dotnet restore` and `dotnet run --project Maison.csproj` on Windows with .NET 8 installed.

## Modules

- Dashboard: counts, table availability and paid revenue.
- Menu & categories: administrator CRUD, staff read access; deactivate dishes that have historical orders.
- Dining tables: administrator CRUD and live occupancy derived from open orders.
- Orders: multiple dishes per order, quantity checks, transactional creation, status transitions, order details.
- Sales reports: date-filtered paid orders and best sellers, Excel-compatible CSV export. Dates refer to order creation, not the time of payment.
- Staff accounts: administrator-only creation, role changes and deletion of unused accounts.

## Database design

Six tables: Users, Categories, MenuItems, DiningTables, Orders, OrderItems. `Database/schema.sql` and `Database/seed.sql` are embedded and automatically run on first launch. Monetary amounts use integer minor units to avoid floating-point rounding in storage. Historical line prices are stored at order creation. Foreign keys prevent deletion of referenced records. A partial unique index prevents two open orders occupying the same table.

```mermaid
erDiagram
  USERS ||--o{ ORDERS : creates
  CATEGORIES ||--o{ MENUITEMS : contains
  DININGTABLES ||--o{ ORDERS : hosts
  ORDERS ||--o{ ORDERITEMS : includes
  MENUITEMS ||--o{ ORDERITEMS : references
```

## Code organization

- `Program.cs`: startup and login/logout lifecycle.
- `Data.cs`: database operations, password authentication and transactional order service; models are Session and BasketLine.
- `LoginForm.cs`: first administrator setup and sign-in.
- `MainForm.cs`: six modules, event handlers, reusable editors and role checks.
- `Theme.cs`: shared interface controls and colors.

Passwords use PBKDF2-SHA256 with random salts. SQL input is bound through parameters. The local database is not encrypted and this is a single-workstation educational prototype, not a production POS or payment processor.

## Verification status

The SQLite schema and representative CRUD and reporting statements were tested independently using Python SQLite. The Windows Forms application has not yet been compiled or run on Windows. Follow the manual test checklist before presentation or submission.

## Publishing

Create an empty GitHub repository named `Maison-Restaurant-Management`. From the extracted project folder, run:

```bash
git init
git add .
git commit -m "Initial Maison desktop application"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/Maison-Restaurant-Management.git
git push -u origin main
```

Replace YOUR_USERNAME with your GitHub username. Do not commit database files or credentials. Add your team's details and an appropriate license only after deciding ownership and institutional requirements.
