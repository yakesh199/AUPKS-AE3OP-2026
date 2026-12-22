using AiDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace AiDemo.Pages;

public class IndexModel : PageModel
{
    private readonly IConfiguration _config;
    private readonly IHttpClientFactory _factory;

    public IndexModel(IConfiguration config, IHttpClientFactory factory)
    {
        _config = config;
        _factory = factory;
    }

    [BindProperty]
    public string? Prompt { get; set; }

    [BindProperty]
    public string? TextPrompt { get; set; }

    public string? GeneratedImageUrl { get; set; }
    public string? TextAnswer { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnPostGenerateImageAsync()
    {
        if (string.IsNullOrWhiteSpace(Prompt))
        {
            ErrorMessage = "Describe the image first.";
            return;
        }

        var endpoint = _config["Foundry:Endpoint"];
        var key = _config["Foundry:ApiKey"];
        var model = _config["Foundry:ImageModel"];

        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key) ||
            string.IsNullOrWhiteSpace(model))
        {
            ErrorMessage = "Check your image settings in User Secrets.";
            return;
        }

        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("api-key", key);
        var url = endpoint.TrimEnd('/') + "/mai/v1/images/generations";
        var request = new ImageGenerationRequest { Prompt = Prompt, Model = model };

        try
        {
            using var response = await client.PostAsJsonAsync(url, request);
            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = "Image request failed. HTTP " + (int)response.StatusCode;
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<ImageGenerationResponse>();
            var image = result?.Data?.FirstOrDefault()?.Base64Image;
            if (string.IsNullOrEmpty(image))
            {
                ErrorMessage = "No image was returned.";
                return;
            }

            GeneratedImageUrl = "data:image/png;base64," + image;
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not connect to Foundry.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The image request timed out.";
        }
        catch (JsonException)
        {
            ErrorMessage = "Could not read the image response.";
        }
    }

    public async Task OnPostGenerateTextAsync()
    {
        if (string.IsNullOrWhiteSpace(TextPrompt))
        {
            ErrorMessage = "Enter a question first.";
            return;
        }

        var endpoint = _config["Foundry:Endpoint"];
        var key = _config["Foundry:ApiKey"];
        var model = _config["Foundry:TextModel"];

        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key) ||
            string.IsNullOrWhiteSpace(model))
        {
            ErrorMessage = "Check your text settings in User Secrets.";
            return;
        }

        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("api-key", key);
        var url = endpoint.TrimEnd('/') + "/openai/v1/responses?api-version=v1";
        var request = new TextGenerationRequest { Input = TextPrompt, Model = model };

        try
        {
            using var response = await client.PostAsJsonAsync(url, request);
            if (!response.IsSuccessStatusCode)
            {
                ErrorMessage = "Text request failed. HTTP " + (int)response.StatusCode;
                return;
            }

            var result = await response.Content.ReadFromJsonAsync<TextGenerationResponse>();
            // GPT-5 can return reasoning items before the answer.
            if (result?.Output != null)
            {
                foreach (var item in result.Output)
                {
                    if (item.Content == null) continue;

                    foreach (var part in item.Content)
                    {
                        if (part.Type == "output_text")
                        {
                            TextAnswer += part.Text;
                        }
                    }
                }
            }

            if (string.IsNullOrWhiteSpace(TextAnswer))
            {
                ErrorMessage = "No answer was returned.";
            }
        }
        catch (HttpRequestException)
        {
            ErrorMessage = "Could not connect to Foundry.";
        }
        catch (TaskCanceledException)
        {
            ErrorMessage = "The text request timed out.";
        }
        catch (JsonException)
        {
            ErrorMessage = "Could not read the text response.";
        }
    }
}
