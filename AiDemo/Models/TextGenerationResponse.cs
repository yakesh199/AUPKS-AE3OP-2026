namespace AiDemo.Models;

public class TextGenerationResponse
{
    public List<OutputItem> Output { get; set; } = new();
}

public class OutputItem
{
    public List<ContentItem> Content { get; set; } = new();
}

public class ContentItem
{
    public string? Type { get; set; }
    public string? Text { get; set; }
}
