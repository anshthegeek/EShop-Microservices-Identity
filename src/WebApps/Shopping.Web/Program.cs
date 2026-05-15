using Microsoft.AspNetCore.Authentication.Cookies;
using Refit;
using Shopping.Web.Infrastructure;    
var builder = WebApplication.CreateBuilder(args);

// 1. Add Razor Pages
builder.Services.AddRazorPages();

// 2. Add HttpContextAccessor
// This is mandatory so TokenHandler can access the current user's session
builder.Services.AddHttpContextAccessor();

// 3. Register the TokenHandler
// Using Transient ensures a fresh handler is used for each scoped request
builder.Services.AddTransient<TokenHandler>();

// 4. Configure Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";

        // IMPORTANT: Ensure the cookie is accessible across the app
        options.Cookie.Name = "ShoppingAppCookie";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;

        // Security settings
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// 5. Setup API Gateway Address
var gatewayAddress = builder.Configuration["ApiSettings:GatewayAddress"]
                     ?? throw new InvalidOperationException("Gateway Address not found in appsettings.json.");

// 6. Register Refit Clients

// CATALOG (Public access - No TokenHandler needed)
builder.Services.AddRefitClient<ICatalogService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

// IDENTITY (Used for Login/Register - No TokenHandler needed here)
builder.Services.AddRefitClient<IIdentityService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

// BASKET (Secure access - MUST use TokenHandler)
builder.Services.AddRefitClient<IBasketService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<TokenHandler>();

// ORDERING (Secure access - MUST use TokenHandler)
builder.Services.AddRefitClient<IOrderingService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<TokenHandler>();

var app = builder.Build();

// 7. Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// CRITICAL ORDER: Authentication must always come BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();