# Task 08 – Async programming

This ASP.NET Core Razor Pages app sends an image description to MAI-Image-2.6 or a question to GPT-5. It follows the [asynchronous programming tutorial](https://github.com/icebeam7/oop-tutorials/tree/main/05-asynchronous-programming).

## Run locally

Install the .NET 10 SDK. Open a terminal in the folder containing AiDemo.csproj. Replace YOUR_KEY with the class key from Moodle in the terminal only. Keep the key out of the project and GitHub.

```sh
dotnet user-secrets set "Foundry:Endpoint" "https://fai-foundry.services.ai.azure.com/"
dotnet user-secrets set "Foundry:ImageModel" "MAI-Image-2.6"
dotnet user-secrets set "Foundry:TextModel" "gpt-5"
dotnet user-secrets set "Foundry:ApiKey" "YOUR_KEY"
dotnet run
```

Open [the local app](http://localhost:5072). The settings stay on your computer. Next time you only need to run `dotnet run`.

## Try it

- Enter “A red tram crossing a bridge at sunset” and click **Generate image**.
- Enter “Write a four-line poem about Prague” and click **Generate text**.

Each submission shows the latest result. The other input can stay blank.

## How it works

The two buttons in Pages/Index.cshtml call different methods in Pages/Index.cshtml.cs. Each method checks its input, creates a request and uses `await` to wait for Foundry without blocking the server thread. The classes in Models describe the JSON sent and received. The page displays the image or answer when the request finishes.
