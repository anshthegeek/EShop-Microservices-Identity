using Microsoft.AspNetCore.Authentication.Cookies;
using Refit;
using Shopping.Web.Infrastructure;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Razor Pages
builder.Services.AddRazorPages();

// 2. Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// 3. Register the TokenHandler
builder.Services.AddTransient<TokenHandler>();

// 4. Configure Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "ShoppingAppCookie";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// 5. Setup API Gateway Address
var gatewayAddress = builder.Configuration["ApiSettings:GatewayAddress"]
                     ?? throw new InvalidOperationException("Gateway Address not found in appsettings.json.");

// 🌟 STEP 5.5: Production-Ready MassTransit & RabbitMQ Configuration
// 🌟 STEP 5.5: Production-Ready MassTransit Configuration
builder.Services.AddMassTransit(config =>
{
    config.UsingRabbitMq((context, cfg) =>
    {
        // Explicitly get the host name string value safely from the merged appsettings configuration
        var rabbitMqHost = builder.Configuration["MessageBroker:Host"];

        if (string.IsNullOrEmpty(rabbitMqHost))
        {
            rabbitMqHost = "localhost";
        }

        // Configure the direct host endpoint cleanly without duplicate cluster string strings
        cfg.Host(rabbitMqHost, "/", h =>
        {
            cfg.ConfigureEndpoints(context);
        });
    });

    config.AddOptions<MassTransitHostOptions>().Configure(options =>
    {
        var rabbitMqHost = builder.Configuration["MessageBroker:Host"] ?? "localhost";

        // Disable blocking completely on your local machine to bypass network bridge delays
        options.WaitUntilStarted = (rabbitMqHost != "localhost");
        options.StartTimeout = TimeSpan.FromSeconds(10);
    });
});

// 6. Register Refit Clients
builder.Services.AddRefitClient<ICatalogService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

builder.Services.AddRefitClient<IIdentityService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress));

builder.Services.AddRefitClient<IBasketService>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(gatewayAddress))
    .AddHttpMessageHandler<TokenHandler>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();