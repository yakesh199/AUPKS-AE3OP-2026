# Task 08 — Async programming (AiDemo)

ASP.NET Core Razor Pages app that calls Microsoft Foundry asynchronously:
MAI-Image for image generation and GPT-5 for text generation.

## Setup

`UserSecretsId` is already in `AiDemo.csproj`, so skip `dotnet user-secrets init`.

```
cd AiDemo
dotnet user-secrets set "Foundry:Endpoint" "https://fai-foundry.services.ai.azure.com/"
dotnet user-secrets set "Foundry:ImageModel" "MAI-Image-2.6"
dotnet user-secrets set "Foundry:TextModel" "gpt-5"
dotnet user-secrets set "Foundry:ApiKey" "PASTE_KEY_FROM_MOODLE"
dotnet run
```

Open the URL printed in the terminal.

## Files

- `Models/` — request and response classes for both models
- `Pages/Index.cshtml` — prompt input, image preview, text box, two buttons
- `Pages/Index.cshtml.cs` — `OnPostGenerateImage` and `OnPostGenerateText`
- `Program.cs` — Razor Pages + `AddHttpClient()`

Secrets live in Secret Manager, never in this repo.
