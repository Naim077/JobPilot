using JP.DataAccess;
using JP.DataAccess.Interface;
using JP.Entities.Identity;
using JP.Facade;
using JP.Web.UI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

// Current authenticated user resolver for EF Core global tenant query filters
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HttpContextCurrentUser>();
builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<HttpContextCurrentUser>());

// Shared Data Protection key ring: Web UI encrypts mailbox OAuth tokens and Web Service decrypts them.
var dataProtectionKeyPath = builder.Configuration["DataProtection:KeyRingPath"];
if (string.IsNullOrWhiteSpace(dataProtectionKeyPath))
{
    dataProtectionKeyPath = Path.GetFullPath(Path.Combine(
        builder.Environment.ContentRootPath, "..", "JP.Web.UI", "App_Data", "DataProtection-Keys"));
}
else if (!Path.IsPathRooted(dataProtectionKeyPath))
{
    dataProtectionKeyPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, dataProtectionKeyPath));
}

Directory.CreateDirectory(dataProtectionKeyPath);
builder.Services.AddDataProtection()
    .SetApplicationName(builder.Configuration["DataProtection:ApplicationName"] ?? "JobPilot")
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeyPath));

// Microsoft SQL Server / EF Core 10 Data Access layer
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

builder.Services.AddJobPilotDataAccess(connectionString);

// ASP.NET Core Identity backed by ApplicationDbContext and UUIDv7 AppUser
builder.Services.AddIdentity<AppUser, IdentityRole<Guid>>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 8;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.Cookie.Name = "JobPilot.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

// JobPilot Business Facades (11 module facades + unified IJobPilotFacade)
builder.Services.AddJobPilotFacades();

// Local document storage helper for Profile Vault uploads
builder.Services.AddScoped<LocalDocumentStorageService>();

// Server-side Google OAuth authorization-code exchange and Gmail profile verification.
builder.Services.AddHttpClient<GoogleOAuthClient>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

// Gemini CV parser is hosted separately in the cv-parser FastAPI service.
var cvParserBaseUrl = builder.Configuration["Services:CvParser:BaseUrl"] ?? "http://127.0.0.1:8001/";
if (!Uri.TryCreate(cvParserBaseUrl, UriKind.Absolute, out var cvParserUri))
    throw new InvalidOperationException("Services:CvParser:BaseUrl must be an absolute URL.");

builder.Services.AddHttpClient<CvParserClient>(client =>
{
    client.BaseAddress = new Uri(cvParserUri.AbsoluteUri.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromMinutes(2);
});

// MVC Controllers & Razor Views
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
