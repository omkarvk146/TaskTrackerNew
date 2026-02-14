using TaskTracker.UI.Components;
using TaskTracker.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// ================= Razor Components =================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ================= HttpClient =================
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7294/")
});

// ================= Token Service (IMPORTANT) =================
builder.Services.AddScoped<TokenService>();

var app = builder.Build();

// ================= Middleware =================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();

// ================= Razor Mapping =================
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
