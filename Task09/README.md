# Task 09 - Backend and Frontend Part 1

Backend for the Products API, built with .NET 10 Minimal API, EF Core (Azure SQL) and Swagger UI.

Tutorial: https://github.com/icebeam7/oop-tutorials/tree/main/06-backend-frontend (steps 1-7)

## Structure

```
CompanySolution.slnx
backend/Backend.Api/
  Models/Product.cs
  Data/AppDbContext.cs
  Services/IProductService.cs
  Services/ProductService.cs
  Endpoints/ProductEndpoints.cs
  Program.cs
```

## Setup

The Azure SQL connection string is not stored in this repository. Set it locally with Secret Manager:

```bash
cd backend/Backend.Api
dotnet user-secrets set "ConnectionStrings:AzureSql" "<connection-string-from-Moodle>"
```

## Run

```bash
cd backend/Backend.Api
dotnet run
```

Then open the Swagger UI at the HTTPS URL shown in the terminal, for example `https://localhost:7241/swagger`.

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get one product by id |
| POST | `/api/products` | Add a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product |
| GET | `/api/products/search?query=mouse` | Search products by name |
