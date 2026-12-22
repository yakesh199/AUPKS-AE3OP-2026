namespace AiDemo.Models;

public class ImageGenerationRequest
{
    public string Prompt { get; set; } = "";
    public string Model { get; set; } = "";
    public int Width { get; set; } = 1024;
    public int Height { get; set; } = 768;
}
