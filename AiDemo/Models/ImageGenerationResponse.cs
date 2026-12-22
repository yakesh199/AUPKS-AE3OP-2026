using System.Text.Json.Serialization;

namespace AiDemo.Models;

public class ImageGenerationResponse
{
    public List<ImageData> Data { get; set; } = new();
}

public class ImageData
{
    [JsonPropertyName("b64_json")]
    public string? Base64Image { get; set; }
}
