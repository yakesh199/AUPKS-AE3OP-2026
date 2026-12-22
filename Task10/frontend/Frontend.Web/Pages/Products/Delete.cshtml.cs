using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly ProductApiClient _products;

    public DeleteModel(ProductApiClient products)
    {
        _products = products;
    }

    public Product? Item { get; private set; }
    public string? ErrorMessage { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var product = await _products.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            Item = product;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ErrorMessage = "Could not load this product. Please try again.";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        try
        {
            bool deleted = await _products.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            return RedirectToPage("./Index");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ErrorMessage = "Could not confirm deletion. Check the product list before trying again.";
            return Page();
        }
    }
}
