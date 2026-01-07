# Inventory Management System - Setup Guide

## Project Overview

This Inventory Management System consists of:
- **Web API Backend** (Onion Architecture)
- **Console Client Application**
- **SQL Server Database**

## Solution Structure

### Backend Solution (`InventoryManagement.slnx`)

1. **InventoryManagement.Domain** (No dependencies)
   - Contains: `Product` entity and business rules
   - Purpose: Core domain model with no external dependencies

2. **InventoryManagement.Application** (Depends on Domain)
   - Contains: Interfaces (`IProductRepository`, `IProductService`) and business logic (`ProductService`)
   - Purpose: Defines contracts and implements business rules

3. **InventoryManagement.Infrastructure** (Depends on Application & Domain)
   - Contains: ADO.NET repository implementation (`ProductRepository`) and file logging (`FileLogger`)
   - Purpose: Data access and logging implementations

4. **InventoryManagement.API** (Depends on Application)
   - Contains: Controllers (`ProductsController`), DI configuration, Swagger setup
   - Purpose: HTTP API endpoints and request handling

### Client Solution (`InventoryManagement.Client.slnx`)

- **InventoryManagement.Client**
  - Console application that communicates with the API using HTTP and JSON

## Step-by-Step Setup Instructions

### Step 1: Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Connect to: `EPINHYDW14F0\MSSQLSERVER01`
3. Open and execute: `Database/CreateDatabase.sql`
4. This will:
   - Create the `ProductDB` database
   - Create the `Products` table
   - Insert sample data

### Step 2: Configure Connection String

The connection string is already configured in `InventoryManagement.API/appsettings.json`:
```json
"ConnectionStrings": {
  "ProductDB": "Server=EPINHYDW14F0\\MSSQLSERVER01;Database=ProductDB;Integrated Security=true;TrustServerCertificate=true;"
}
```

If your SQL Server instance is different, update this connection string.

### Step 3: Fix NuGet Source Issue (If Needed)

If you encounter NuGet errors about Azure DevOps feed:
1. Open `nuget.config` in your user profile or project
2. Remove or disable the Azure DevOps feed that's causing issues
3. Or run: `dotnet nuget remove source <source-name>`

### Step 4: Restore Packages and Build

```bash
# Navigate to project root
cd C:\Mini_Projects\Inventory_Management

# Restore packages for backend
dotnet restore InventoryManagement.slnx

# Build backend solution
dotnet build InventoryManagement.slnx

# Restore and build client
dotnet restore InventoryManagement.Client/InventoryManagement.Client.csproj
dotnet build InventoryManagement.Client/InventoryManagement.Client.csproj
```

### Step 5: Run the API

```bash
cd InventoryManagement.API
dotnet run
```

The API will start on:
- HTTPS: `https://localhost:7119`
- HTTP: `http://localhost:5266`

Swagger UI will be available at: `https://localhost:7119` (root URL)

### Step 6: Test API with Swagger

1. Open browser: `https://localhost:7119`
2. Test all endpoints:
   - GET `/api/products` - Get all products
   - GET `/api/products/{id}` - Get product by ID
   - POST `/api/products` - Create product
   - PUT `/api/products/{id}` - Update product
   - DELETE `/api/products/{id}` - Delete product
   - GET `/api/products/search?searchTerm=...` - Search products

### Step 7: Configure Client API URL

Update `InventoryManagement.Client/Program.cs`:
```csharp
private static readonly string ApiBaseUrl = "https://localhost:7119/api/";
// Or use HTTP: "http://localhost:5266/api/"
```

### Step 8: Run the Console Client

```bash
cd InventoryManagement.Client
dotnet run
```

## Architecture Explanation

### Why Onion Architecture?

**Onion Architecture** ensures:
- **Separation of Concerns**: Each layer has a specific responsibility
- **Dependency Inversion**: Inner layers don't depend on outer layers
- **Testability**: Easy to mock dependencies
- **Maintainability**: Changes in one layer don't affect others

### Layer Responsibilities

1. **Domain Layer** (Center)
   - Pure business entities
   - No dependencies on infrastructure or frameworks
   - Contains business rules (e.g., `Product.IsValid()`)

2. **Application Layer**
   - Defines interfaces (contracts)
   - Implements business logic
   - Orchestrates operations
   - Validates business rules

3. **Infrastructure Layer**
   - Implements data access (ADO.NET)
   - Implements logging
   - Handles external concerns (database, files)

4. **API Layer**
   - HTTP endpoints
   - Request/Response handling
   - Dependency Injection configuration
   - Error handling

### Dependency Flow

```
API → Application → Domain
Infrastructure → Application → Domain
```

**Key Rule**: Dependencies always flow inward. Domain has no dependencies.

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create new product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |
| GET | `/api/products/search?searchTerm=...` | Search products |

## Logging

Logs are written to: `Logs/inventory-management.log`

Logged operations:
- Product creation
- Product updates
- Product deletions
- Search operations
- Errors and exceptions

## Database Schema

**Products Table:**
- `ProductId` (INT, Primary Key, Identity)
- `Name` (NVARCHAR(255))
- `Category` (NVARCHAR(100))
- `Price` (DECIMAL(18,2))
- `Quantity` (INT)
- `IsActive` (BIT)
- `CreatedDate` (DATETIME)

## Troubleshooting

### API Not Starting
- Check if port 7119 or 5266 is available
- Verify SQL Server is running
- Check connection string in `appsettings.json`

### Client Cannot Connect
- Ensure API is running
- Check API URL in `Program.cs`
- For HTTPS, you may need to trust the development certificate

### Database Connection Issues
- Verify SQL Server instance name
- Check Windows Authentication is enabled
- Ensure database exists

### NuGet Package Errors
- Remove problematic NuGet sources
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Restore packages again

## Next Steps

1. Test all API endpoints using Swagger
2. Test all operations using the Console Client
3. Review logs in `Logs/inventory-management.log`
4. Customize as needed for your requirements
