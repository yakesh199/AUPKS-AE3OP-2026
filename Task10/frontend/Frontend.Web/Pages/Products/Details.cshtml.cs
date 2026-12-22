using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly ProductApiClient _products;

    public DetailsModel(ProductApiClient products)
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
}
