using System.Net;
using Frontend.Web.Models;

namespace Frontend.Web.Services;

public class ProductApiClient
{
    private readonly HttpClient _client;
    private const string Url = "api/products";

    public ProductApiClient(HttpClient client)
    {
        _client = client;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _client.GetFromJsonAsync<List<Product>>(Url) ?? new List<Product>();
    }

    public async Task<List<Product>> SearchAsync(string query)
    {
        var path = Url + "/search?query=" + Uri.EscapeDataString(query);
        return await _client.GetFromJsonAsync<List<Product>>(path) ?? new List<Product>();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var response = await _client.GetAsync(Url + "/" + id);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>();
    }

    public async Task<Product> CreateAsync(Product product)
    {
        using var response = await _client.PostAsJsonAsync(Url, product);
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<Product>();
        return created ?? throw new HttpRequestException("Missing product in response.");
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        using var response = await _client.PutAsJsonAsync(Url + "/" + id, product);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var response = await _client.DeleteAsync(Url + "/" + id);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
}
