using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

class Program
{
    static string endpoint = "https://fai-foundry.services.ai.azure.com/";
    static string apiKey = "Oc0e7lnZL1CnzxTWZsQLMR3BJ0sCYCFUTTGlqLSvXkCoJMywuhnOJQQJ99CJACfhMk5XJ3w3AAAAACOGi6dG";

    static HttpClient client = new HttpClient();
    static JavaScriptSerializer json = new JavaScriptSerializer();

    static void Main()
    {
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        client.DefaultRequestHeaders.Add("api-key", apiKey);
        client.Timeout = TimeSpan.FromMinutes(5);
        json.MaxJsonLength = int.MaxValue;

        Run().Wait();

        Console.ReadLine();
    }

    static async Task Run()
    {
        Console.Write("Enter a topic: ");
        string topic = Console.ReadLine();

        Console.WriteLine("Please wait...");

        Task<string> textTask = GetText(topic);
        Task<string> imageTask = GetImage(topic);

        await Task.WhenAll(textTask, imageTask);

        Console.WriteLine(textTask.Result);
        Console.WriteLine(imageTask.Result);
    }

    static async Task<string> GetText(string topic)
    {
        string body = "{\"model\":\"gpt-5\",\"messages\":[{\"role\":\"user\",\"content\":\"Write a short story about " + topic + "\"}]}";

        var response = await client.PostAsync(endpoint + "openai/v1/chat/completions", new StringContent(body, Encoding.UTF8, "application/json"));
        string result = await response.Content.ReadAsStringAsync();

        dynamic data = json.Deserialize<dynamic>(result);
        return data["choices"][0]["message"]["content"];
    }

    static async Task<string> GetImage(string topic)
    {
        string body = "{\"model\":\"MAI-Image-2.6\",\"prompt\":\"" + topic + "\",\"width\":1024,\"height\":1024}";

        var response = await client.PostAsync(endpoint + "mai/v1/images/generations", new StringContent(body, Encoding.UTF8, "application/json"));
        string result = await response.Content.ReadAsStringAsync();

        dynamic data = json.Deserialize<dynamic>(result);
        File.WriteAllBytes("image.png", Convert.FromBase64String(data["data"][0]["b64_json"]));
        return "Image saved as image.png";
    }
}
