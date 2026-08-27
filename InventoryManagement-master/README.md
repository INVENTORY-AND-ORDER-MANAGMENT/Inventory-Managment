# Laboratory Inventory Management System
# LIMS 


# Laboratory Inventory Management System

Web application for managing laboratory supplies, suppliers, and purchase orders. Built with ASP.NET Core MVC and Entity Framework Core.

## Features

- Track lab supplies with quantity monitoring and reorder alerts

- Manage supplier information and contact details  

- Create and track purchase orders with partial fulfillment support

- Upload product images

- Role-based access control (Admin/User roles)

- Responsive Bootstrap UI with DataTables



## Tech Stack

**Backend:** ASP.NET Core 8.0 MVC, Entity Framework Core, SQL Server, ASP.NET Core Identity

**Frontend:** Bootstrap 5, jQuery, DataTables

**Patterns:** Repository Pattern, Unit of Work, Dependency Injection

## Architecture

Layered architecture: Presentation → Models → Data Access → Database

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later

- SQL Server (LocalDB, Express, or higher)

- Visual Studio 2022 or Visual Studio Code

### Installation

1. Update the connection string in `appsettings.json`:

```json

   {

     "ConnectionStrings": {

       "DefaultConnection": "Server=(LocalDb)\\MSSQLLocalDb;Database=LIMS;Trusted_Connection=True;TrustServerCertificate=True;"

     }

   }

```

2. Restore packages: `dotnet restore`

3. Apply migrations: `cd InventoryManagement` then `dotnet ef database update`

4. Run the app: `dotnet run`



## Project Structure
InventoryManagement/
│
├── Inventory.DataAccess/              # Data access layer (talks to the database)
│   ├── Data/
│   │   └── AppDbContext.cs            # EF Core database context
│   ├── Migrations/                    # Database schema history
│   └── Repository/                    # Repository pattern implementation
│       ├── IRepository/               # Repository interfaces
│       ├── LabSupplyRepository.cs
│       ├── SupplierRepository.cs
│       ├── PurchaseOrderRepository.cs
│       └── UnitOfWork.cs
│
├── Inventory.Models/                  # Domain models & ViewModels
│   ├── Models/
│   │   ├── LabSupply.cs
│   │   ├── Supplier.cs
│   │   ├── PurchaseOrder.cs
│   │   └── IssueOrder.cs
│   ├── ViewModels/
│   │   └── LabSupplyVM.cs
│   └── ApplicationUser.cs             # Extended Identity user
│
├── Inventory.Utility/                 # Shared constants & services
│   ├── SD.cs                          # Static role/status constants
│   ├── EmailSender.cs
│   └── DbInitializer.cs               # Seeds default roles/admin user
│
└── InventoryManagement/               # Main web application
    ├── Areas/
    │   ├── Admin/                     # Admin dashboard, CRUD pages
    │   │   ├── Controllers/
    │   │   └── Views/
    │   └── Identity/                  # Login, register, account management
    ├── Controllers/
    │   └── Api/                       # REST API endpoints
    ├── Views/
    │   └── Shared/                    # Layout & partial views
    ├── wwwroot/                       # Static frontend assets
    │   ├── css/
    │   ├── js/
    │   └── images/
    ├── appsettings.json                # App configuration
    └── Program.cs                      # Application entry point

## Core Entities

- **LabSupply** — name, quantity on hand, reorder point, image, linked supplier

- **Supplier** — name, contact person, contact email

- **PurchaseOrder** — linked supply, order date, quantity, status

## Development

- Build: `dotnet build`

- Test: `dotnet test`

- New migration: `dotnet ef migrations add MigrationName --startup-project ../InventoryManagement`