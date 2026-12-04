using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CSE325_Sevens.Components;
using CSE325_Sevens.Components.Account;
using CSE325_Sevens.Data;
using Npgsql;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Configure the web server to listen on a dynamic port provided by the cloud hosting environment
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// Register Razor components and enable Interactive Server rendering mode
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Set up cascading authentication state and custom Identity state providers for Blazor
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped(typeof(IdentityRedirectManager));
builder.Services.AddScoped(typeof(AuthenticationStateProvider), typeof(IdentityRevalidatingAuthenticationStateProvider));

// Configure cookie-based authentication schemes for local and external logins
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Configure ASP.NET Core Identity rules, Entity Framework stores, and token providers
builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

// Helper function to sanitize environment variables by removing escaped or literal newline characters
static string CleanEnv(string key) =>
    (Environment.GetEnvironmentVariable(key) ?? "").Replace("\\n", "").Replace("\n", "").Trim();

// Build the PostgreSQL connection string from cloud environment variables, or fall back to appsettings.json
var pgHost = CleanEnv("PGHOST");
var connectionString = !string.IsNullOrEmpty(pgHost)
    ? new NpgsqlConnectionStringBuilder
    {
        Host = pgHost,
        Database = CleanEnv("PGDATABASE"),
        Username = CleanEnv("PGUSER"),
        Password = CleanEnv("PGPASSWORD"),
        SslMode = SslMode.Require
    }.ConnectionString
    : builder.Configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Register the Entity Framework database context using PostgreSQL (Npgsql)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Persist data protection keys to the database so user sessions survive app restarts
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<ApplicationDbContext>();

// Add detailed database error pages in development and a no-op email sender placeholder
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

var app = builder.Build();

// Configure error handling, HSTS, and HTTPS redirection based on the current environment
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Re-execute requests to a custom "/not-found" page when a 404 or error status occurs
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

// Serve static files and enable anti-forgery protection for form submissions
app.MapStaticAssets();
app.UseAntiforgery();

// Map the root Blazor App component and additional Identity endpoints (login, register, etc.)
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAdditionalIdentityEndpoints();

app.Run();
