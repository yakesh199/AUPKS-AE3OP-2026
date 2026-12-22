using Frontend.Web.Models;
using Frontend.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Frontend.Web.Pages.Products;

public class EditModel : PageModel
{
    private readonly ProductApiClient _products;

    public EditModel(ProductApiClient products)
    {
        _products = products;
    }

    [BindProperty]
    public Product Input { get; set; } = new();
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
            Input = product;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ErrorMessage = "Could not load this product. Please try again.";
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            Input.ProductID = id;
            bool updated = await _products.UpdateAsync(id, Input);
            if (!updated)
            {
                return NotFound();
            }
            return RedirectToPage("./Details", new { id });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            ModelState.AddModelError("", "Could not confirm the save. Check the product list before trying again.");
            return Page();
        }
    }
}
