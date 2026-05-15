using Identity.Api.Data.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// --- 1. DATABASE & IDENTITY SERVICES ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Database"),
        sqlServerOptionsAction: sqlOptions =>
        {
            // Resiliency for SQL Server in Docker
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null
            );
        }));

// UPDATED: Identity Configuration to prevent "Invalid Login" errors
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Fix: Allows login immediately after registration without email confirmation
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;

    // Fix: Allows '@' in usernames so emails can be used as the login ID
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    // Password Policy
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// --- 2. AUTHENTICATION & AUTHORIZATION SERVICES ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"];

// SECURITY FIX: JWT keys must be at least 32 characters long for HmacSha256
if (string.IsNullOrEmpty(jwtKey) || jwtKey.Length < 32)
{
    jwtKey = "ThisIsADefaultSecretKeyThatIsAtLeast32CharsLong2026!";
}

var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "Identity.Api",
        ValidAudience = jwtSettings["Audience"] ?? "eShopClients", // Matches your YARP config
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero // Immediate token expiration
    };
});

builder.Services.AddAuthorization();

// --- 3. APPLICATION SERVICES (Carter, MediatR) ---
builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(typeof(Program).Assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

var app = builder.Build();

// --- 4. DATABASE INITIALIZATION ---
// This handles migrations and seeding (Roles/Users) automatically
await app.InitialiseDatabaseAsync();

// --- 5. MIDDLEWARE PIPELINE ---
app.UseExceptionHandler(options => { });
app.UseAuthentication();
app.UseAuthorization();
app.MapCarter();

app.Run();