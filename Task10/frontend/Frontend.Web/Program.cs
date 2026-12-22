using Frontend.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var backendUrl = builder.Configuration["BackendApi:BaseUrl"] ?? "http://localhost:5090/";
builder.Services.AddHttpClient<ProductApiClient>(client =>
{
    client.BaseAddress = new Uri(backendUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
