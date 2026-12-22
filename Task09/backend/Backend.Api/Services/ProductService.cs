using Backend.Api.Data;
using Backend.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;

    public ProductService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        return await _db.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products.FindAsync(id);
    }

    public async Task<Product> AddAsync(Product product)
    {
        // The database assigns the ID.
        product.ProductID = 0;
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var current = await GetByIdAsync(id);
        if (current == null)
        {
            return null;
        }

        current.ProductName = product.ProductName;
        current.Category = product.Category;
        current.UnitPrice = product.UnitPrice;
        current.UnitsInStock = product.UnitsInStock;
        current.Discontinued = product.Discontinued;

        await _db.SaveChangesAsync();
        return current;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Product>> SearchAsync(string term)
    {
        return await _db.Products
            .Where(product => product.ProductName.Contains(term))
            .ToListAsync();
    }
}
