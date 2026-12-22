using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class CreateModel : PageModel
{
    private readonly ProductApiClient _products;

    public CreateModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty]
    public Product Input { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.ProductID = 0;
            var created = await _products.CreateAsync(Input);
            return RedirectToPage("./Details", new { id = created.ProductID });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ModelState.AddModelError("", "Could not confirm the save. Check the product list before trying again.");
            return Page();
        }
    }
}
