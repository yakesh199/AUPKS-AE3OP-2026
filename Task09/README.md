# Task 09 – Backend and Frontend, Part 1

This .NET 10 Minimal API follows [the Part 1 tutorial](https://github.com/icebeam7/oop-tutorials/tree/main/06-backend-frontend). It uses Entity Framework Core to work with the Products table in Azure SQL. Swagger UI provides a way to try the API before building the frontend.

## Run the API

Install the .NET 10 SDK. Open a terminal in the folder containing CompanySolution.slnx. Replace YOUR_CONNECTION_STRING with the full connection string from Moodle, keeping the single quotes in PowerShell or Bash. Run the command locally and keep the password out of Git.

```sh
cd backend/Backend.Api
dotnet user-secrets set "ConnectionStrings:AzureSql" 'YOUR_CONNECTION_STRING'
dotnet run
```

Open [Swagger UI](http://localhost:5090/swagger). On later runs, the secret is already saved on your computer. You only need to run `dotnet run` from the Backend.Api folder.

## Test in Swagger

Open a route, select **Try it out**, enter the values and select **Execute**. Use only a product you created for update and delete tests.

| Method | Route | Result |
| --- | --- | --- |
| GET | /api/products | Lists products |
| GET | /api/products/{id} | Gets one product or returns 404 |
| POST | /api/products | Creates a product and returns 201 with its ID |
| PUT | /api/products/{id} | Updates a product or returns 404 |
| DELETE | /api/products/{id} | Returns 204 on success or 404 for a missing ID |
| GET | /api/products/search?query=Tea | Finds names containing Tea. Blank searches return 400 |

Use this example for POST. Copy the returned productID for GET, PUT and DELETE. For PUT, change unitsInStock and send the full body again.

```json
{
  "productName": "Task 09 Test Tea",
  "category": "Drinks",
  "unitPrice": 3.50,
  "unitsInStock": 12,
  "discontinued": false
}
```

## How it works

Program.cs connects the app to SQL Server and sets up Swagger. ProductEndpoints.cs matches each URL to a method in IProductService. ProductService.cs uses AppDbContext to read and save Product objects asynchronously.
