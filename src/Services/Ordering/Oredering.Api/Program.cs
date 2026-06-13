using Oredering.Api;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data.Extensions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- ADD AUTHENTICATION SERVICES ---
// We transition from Authority-based validation to Symmetric Key validation 
// to match the manual token generation in the Identity Service.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        // These MUST match the values in Identity.API appsettings.json exactly
        ValidIssuer = "Identity.Api",
        ValidAudience = "eShopClients",
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("ThisIsMySecretKeyForMyStartupAppointmentSystem2026!")),

        NameClaimType = "name"
    };
});

builder.Services.AddAuthorization();
// ------------------------------------

builder.Services
    .AddApplicationServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddApiServices(builder.Configuration);

var app = builder.Build();

// --- MIDDLEWARE PIPELINE ---
app.UseAuthentication(); // Must come before UseAuthorization
app.UseAuthorization();

app.UseApiServices();

if (app.Environment.IsDevelopment())
{
    await app.InitialiseDatabseAsync();
}

app.Run();  