# Task 10 – Product inventory

[Backend and Frontend, Part 2](https://github.com/icebeam7/oop-tutorials/blob/main/06-backend-frontend/08-create-razor-pages-project.md) covers steps 8–16. This folder contains both .NET 10 projects. The Razor Pages frontend calls the Task 09 API over HTTP. Only the API connects to Azure SQL.

## Run locally

Open two terminals in the Task10 folder. Install the .NET 10 SDK and run `dotnet build` to build both projects.

### Terminal 1 – API

If you already set up Task 09 on this computer, the backend uses the same User Secrets ID. Otherwise, replace YOUR_CONNECTION_STRING with the Moodle value and run this command once in PowerShell or Bash. Keep the connection string out of Git.

```sh
dotnet user-secrets set "ConnectionStrings:AzureSql" 'YOUR_CONNECTION_STRING' --project backend/Backend.Api
```

Start the API and leave it running.

```sh
dotnet run --project backend/Backend.Api
```

[Swagger UI](http://localhost:5090/swagger) lists the API routes.

### Terminal 2 – Website

```sh
dotnet run --project frontend/Frontend.Web
```

Open [Products](http://localhost:5091/Products). If the API port changes, update BackendApi.BaseUrl in frontend/Frontend.Web/appsettings.Development.json.

## Try the product pages

1. Create a test product with a unique name, a category, a price and a stock count.
2. Check the details page. Return to Products and search for part of the name. Clear restores the full list.
3. Edit your product and save. The form rejects empty names, empty categories, negative prices and negative stock counts.
4. Open Delete and cancel to keep the product. Confirm deletion only for your own test product.
