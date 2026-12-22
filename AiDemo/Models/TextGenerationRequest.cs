using System.Text.Json.Serialization;

namespace AiDemo.Models;

public class TextGenerationRequest
{
    public string Input { get; set; } = "";
    public string Model { get; set; } = "";

    [JsonPropertyName("max_output_tokens")]
    public int MaxOutputTokens { get; set; } = 1000;
}
