# MyStock ERP System

## 1. Project Overview

MyStock ERP System is a web-based Enterprise Resource Planning (ERP) application developed to manage product information, inventory quantities, and customer orders.
The system provides three main modules: Products, Inventories, and Orders. Each module handles its own business operations and database.
The application is developed using ASP.NET Core Web API with C#, Entity Framework Core, and Microsoft SQL Server. The frontend uses HTML, CSS, and JavaScript to interact with the backend through RESTful API endpoints.

## 2. Key Features

### Products Management

- Create new product records.
- Retrieve and search products by name.
- Delete products that are not associated with existing orders.
- Prevent duplicate products based on product name, type, and model.
- Use RowVersion to detect concurrent product updates.

### Inventory Management

- Automatically create an inventory record when a product is created.
- Retrieve all inventory records.
- Search inventory by product name.
- Increase or decrease available stock quantities.
- Prevent inventory quantities from becoming negative.
- Use RowVersion to detect concurrent stock modifications.

### Order Management

- Create orders containing multiple order items.
- Retrieve all orders.
- Retrieve all orders Items.
- Validate product and inventory references.
- Validate requested quantities against available stock.
- Retrieve product prices from the Product database.
- Deduct inventory quantities when orders are created.
- Restore inventory quantities when orders are deleted.
- Prevent duplicate orders based on order name and details.

## 3. Technologies Used

| Technology | Purpose |
| --- | --- |
| C# | Backend programming language |
| ASP.NET Core Web API (.NET 8) | Backend API development |
| Entity Framework Core | Object-relational mapping (ORM) |
|Microsoft SQL Server  | Database management |
| HTML | Frontend structure |
|CSS  | Frontend styling |
|JavaScript  | Frontend functionality and API integration |
| Postman | API testing and documentation                                           |
|Git  | Version control                                                                        |

## 4. System Architecture

The application follows a modular monolith architecture, with three main business modules:

- Products Module: Manages product information.
- Inventories Module: Manages stock quantities and inventory records.
- Orders Module: Manages customer orders and order items.

Each module has its own database and database context.

The application uses a layered architecture to separate responsibilities:

- Controllers: Handle HTTP requests and return HTTP responses.
- Services: Implement business logic and validation.
- Repositories: Handle database operations.
- Models: Define database entities.
- DTOs: Define the data transferred between the frontend and backend.

### Database Structure

The application uses three separate SQL Server databases:

| Database | Description |
| --- | --- |
| MyStockProduct | Stores product information. |
| MyStockOrder | Stores inventory records and stock quantities. |
| MyStockInventory             | Stores orders and their associated order items. |

The modules are organized within one ASP.NET Core application. They communicate through application services rather than separate microservice HTTP APIs.

## 5. Prerequisites

Before running the application, ensure the following software is installed:

- .NET 8 SDK
- Microsoft SQL Server or SQL Server Express
- SQL Server Management Studio (SSMS), recommended for database management
- Visual Studio Code or Visual Studio
- Postman, for API testing

## 6. Database Configuration

The application requires three SQL Server databases:

- MyStockProduct
- MyStockInventory
- MyStockOrder

Configure the database connection strings in your local development settings.

```json
{
  "ConnectionStrings": {
    "ProductConnection": "Server=localhost\\SQLEXPRESS;Database=MyStockProduct;Trusted_Connection=True;TrustServerCertificate=True;",
    "InventoryConnection": "Server=localhost\\SQLEXPRESS;Database=MyStockInventory;Trusted_Connection=True;TrustServerCertificate=True;",
    "OrderConnection": "Server=localhost\\SQLEXPRESS;Database=MyStockOrder;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Update the SQL Server instance name and authentication settings according to your local environment.

Important: Do not commit real database credentials or sensitive connection strings to the Git repository.

## 7. Installation and Setup

### Step 1: Clone the Repository

```bash
git clone <https://github.com/NicholasTan2001/MyStock.git>
```

Navigate to the project directory:

```bash
cd ERPStockMovement
```

### 
### Step 2: Restore Dependencies

Restore the required NuGet packages:

```bash
dotnet restore
```

### Step 3: Install Entity Framework Core Tools

Install the .NET Entity Framework Core command-line tools:

```bash
dotnet tool install --global dotnet-ef --version 8.*
```

If the tool is already installed, you can skip this step.

### Step 4: Apply Database Migrations

Create the database tables using the existing Entity Framework Core migrations.

```bash
dotnet ef database update --context ProductDbContext

dotnet ef database update --context InventoryDbContext

dotnet ef database update --context OrderDbContext
```

Ensure the SQL Server instance is running and the connection strings are configured correctly before applying migrations.

### Step 5: Run the Application

Start the ASP.NET Core application:

```bash
dotnet run
```

Open the application using the HTTPS or HTTP URL displayed in the terminal.

For example:

```bash
https://localhost:7000
```

The actual URL depends on your application's launch settings.

## 8. API Endpoints

The application exposes RESTful API endpoints for managing products, inventories, and orders.

### Products API

Base URL: /api/products

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | /api/products | Retrieve all products or search by name. |
| POST | /api/products | Create a new product. |
| PUT     | /api/products/{id}              | Update an existing product.                      |
| DELETE        | /api/products/{id}                                | Delete an existing product.                                                 |
###
### Inventories  API

Base URL: /api/inventories

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | /api/inventories | Retrieve all inventory records or search by product name. |
| PUT    | /api/inventories/{id}                 | Update an inventory quantity.                                                          |

### Orders  API

Base URL: /api/orders

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | /api/orders | Retrieve all orders. |
| GET    | /api/orders/{id}            | Retrieve a specific order and its items.                     |
| POST       | /api/orders                            | Create a new order.                                                             |
| DELETE           | /api/orders/{id}                                       | Delete an order and restore inventory quantities.                                                                                |

For detailed request parameters, request bodies, response examples, and error handling, refer to the Postman API documentation.

## 9. API Documentation and Testing

Postman is used to test and document the RESTful API endpoints.

The Postman collection is organized into three folders:

- Products
- Inventories
- Orders

Each API request includes its HTTP method, endpoint, request parameters, request body where applicable, and expected responses.

To import the API documentation:

1. Open Postman.
2. Click Import.
3. Select the exported Postman Collection JSON file.
4. Import the collection.
5. Configure the request base URL according to the running application.

## 10. Error Handling and Data Validation

The application implements validation and error handling to maintain data consistency.

Examples include:

- Required fields must be provided when creating or updating records.
- Product prices must be greater than zero.
- Duplicate product and order records are restricted.
- Inventory quantities cannot be reduced below zero.
- Order quantities cannot exceed available stock.
- Non-existing records return appropriate HTTP 404 responses.
- Invalid requests return HTTP 400 responses.
- Unexpected server errors return HTTP 500 responses.
- RowVersion is used to detect concurrent modifications to product and inventory records.

## 13. Author

Project: MyStock ERP System

Backend: ASP.NET Core Web API (C#)

Database: Microsoft SQL Server

Frontend: HTML, CSS, JavaScript