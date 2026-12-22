using Backend.Api.Models;
using Backend.Api.Services;

namespace Backend.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        app.MapGet("/api/products", async (IProductService service) =>
        {
            var products = await service.GetAllAsync();
            return Results.Ok(products);
        });

        app.MapGet("/api/products/{id:int}", async (int id, IProductService service) =>
        {
            var product = await service.GetByIdAsync(id);
            if (product == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(product);
        });

        app.MapPost("/api/products", async (Product product, IProductService service) =>
        {
            var created = await service.AddAsync(product);
            return Results.Created("/api/products/" + created.ProductID, created);
        });

        app.MapPut("/api/products/{id:int}", async (int id, Product product, IProductService service) =>
        {
            var updated = await service.UpdateAsync(id, product);
            if (updated == null)
            {
                return Results.NotFound();
            }
            return Results.Ok(updated);
        });

        app.MapDelete("/api/products/{id:int}", async (int id, IProductService service) =>
        {
            bool deleted = await service.DeleteAsync(id);
            if (!deleted)
            {
                return Results.NotFound();
            }
            return Results.NoContent();
        });

        app.MapGet("/api/products/search", async (string query, IProductService service) =>
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Results.BadRequest("Enter a product name.");
            }

            var matches = await service.SearchAsync(query.Trim());
            return Results.Ok(matches);
        });
    }
}
