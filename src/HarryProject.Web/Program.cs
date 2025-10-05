using HarryProject.Web.Components;
using HarryProject.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Configure HttpClient for API calls - will be updated for Azure
builder.Services.AddHttpClient<SiteServices>(client =>
{
    // This will be configured differently for Azure deployment
    var baseUrl = builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5243";
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
