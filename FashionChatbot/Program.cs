// Program.cs
// Entry point for the FashionChatbot ASP.NET Core MVC application.
// Configures services, session middleware, and the HTTP request pipeline.

using FashionChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Service registrations ─────────────────────────────────────────────────────

// MVC controllers with Razor views
builder.Services.AddControllersWithViews();

// IHttpClientFactory — used by AIService to create HttpClient instances
builder.Services.AddHttpClient<AIService>();

// Application services
builder.Services.AddScoped<AIService>();
builder.Services.AddScoped<ProductService>();

// Makes IHttpContextAccessor available for injection (used in ChatController)
builder.Services.AddHttpContextAccessor();

// Distributed in-memory cache required by the session provider
builder.Services.AddDistributedMemoryCache();

// Session middleware — stores conversation history per browser tab
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
});

// ── HTTP pipeline ─────────────────────────────────────────────────────────────

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session must be placed after UseRouting and before MapControllerRoute
app.UseSession();

app.UseAuthorization();

// Default route → Chat/Index (the chat page)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Chat}/{action=Index}/{id?}");

app.Run();
