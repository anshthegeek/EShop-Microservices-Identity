using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using BuildingBlocks.Exceptions.Handler;
using Basket.API.Data;
using Discount.Grpc;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------
// 1. DATA SERVICES (Postgres via Marten & Redis)
// ---------------------------------------------------------
builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Database")!);
    // Important: Marten uses the UserName as the Primary Key
    opts.Schema.For<ShoppingCart>().Identity(x => x.UserName);
}).UseLightweightSessions();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// Repository Pattern with Decorator for Caching
builder.Services.AddScoped<IBasketRepository, BasketRepository>();
builder.Services.Decorate<IBasketRepository, CachedBasketRepository>();

// ---------------------------------------------------------
// 2. gRPC CLIENT (Discount API Communication)
// ---------------------------------------------------------
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

// ---------------------------------------------------------
// 3. MASSTRANSIT (RabbitMQ Event Publishing)
// ---------------------------------------------------------
builder.Services.AddMassTransit(config =>
{
    config.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["MessageBroker:Host"], h =>
        {
            h.Username(builder.Configuration["MessageBroker:UserName"] ?? "guest");
            h.Password(builder.Configuration["MessageBroker:Password"] ?? "guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

// ---------------------------------------------------------
// 4. AUTHENTICATION & AUTHORIZATION
// ---------------------------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["IdentityUrl"] ?? "http://identity.api:8080";
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "Identity.Api",
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"] ?? "ThisIsMySecretKeyForMyStartupAppointmentSystem2026!")
            ),
            ClockSkew = TimeSpan.Zero,
            // PRODUCTION FIX: Maps the token 'name' or 'sub' claim to User.Identity.Name
            NameClaimType = "name",
            RoleClaimType = "role"
        };

        options.BackchannelHttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
    });

builder.Services.AddAuthorization();

// ---------------------------------------------------------
// 5. INFRASTRUCTURE (MediatR, Carter, Handlers)
// ---------------------------------------------------------
builder.Services.AddCarter();
// Add this line in Basket.API/Program.cs
builder.Services.AddHttpContextAccessor();

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

// ---------------------------------------------------------
// 6. HEALTH CHECKS
// ---------------------------------------------------------
builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!)
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!);

var app = builder.Build();

// ---------------------------------------------------------
// 7. MIDDLEWARE PIPELINE
// ---------------------------------------------------------
app.UseExceptionHandler(options => { });


// Security Middleware must come before Carter/Endpoints
app.UseAuthentication();
app.UseAuthorization();

app.MapCarter();

app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();