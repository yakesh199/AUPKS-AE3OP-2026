using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class IndexModel : PageModel
{
    private readonly ProductApiClient _products;

    public IndexModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty(SupportsGet = true)]
    public string? Query { get; set; }
    public List<Product> Items { get; private set; } = new();
    public string? ErrorMessage { get; private set; }

    public async Task OnGetAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Query))
            {
                Items = await _products.GetAllAsync();
            }
            else
            {
                Items = await _products.SearchAsync(Query.Trim());
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ErrorMessage = "Could not load products. Check that the backend is running and try again.";
        }
    }
}
