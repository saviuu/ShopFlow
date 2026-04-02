using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ShopFlow.Identity.Api.Data;
using ShopFlow.Identity.Api.Models.DTOs;
using ShopFlow.Identity.Api.Services;
using ShopFlow.MessageBus;

var builder = WebApplication.CreateBuilder(args);

// ---- Database ----
builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Authentication ----
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!))
        };
    });

builder.Services.AddAuthorization();

// ---- Services ----
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ---- MessageBus (MassTransit + RabbitMQ) ----
builder.Services.AddShopFlowMessageBus(builder.Configuration);

// ---- Swagger ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ---- CORS ----
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ---- Middleware ----
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthentication();
app.UseAuthorization();

// ---- Auto Migrate ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await db.Database.MigrateAsync();
}

// ============================================
// ENDPOINTS
// ============================================

var auth = app.MapGroup("/api/auth").WithTags("Authentication");

auth.MapPost("/register", async (
    RegisterRequest request,
    IValidator<RegisterRequest> validator,
    IAuthService authService) =>
{
    var validation = await validator.ValidateAsync(request);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await authService.RegisterAsync(request);
    return result is not null
        ? Results.Created($"/api/auth/profile", result)
        : Results.Conflict(new { message = "Email already registered" });
})
.WithName("Register")
.Produces<AuthResponse>(StatusCodes.Status201Created)
.ProducesValidationProblem()
.Produces(StatusCodes.Status409Conflict);

auth.MapPost("/login", async (
    LoginRequest request,
    IValidator<LoginRequest> validator,
    IAuthService authService) =>
{
    var validation = await validator.ValidateAsync(request);
    if (!validation.IsValid)
        return Results.ValidationProblem(validation.ToDictionary());

    var result = await authService.LoginAsync(request);
    return result is not null
        ? Results.Ok(result)
        : Results.Unauthorized();
})
.WithName("Login")
.Produces<AuthResponse>()
.ProducesValidationProblem()
.Produces(StatusCodes.Status401Unauthorized);

auth.MapGet("/profile", async (
    IAuthService authService,
    HttpContext httpContext) =>
{
    var userIdClaim = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (userIdClaim is null || !Guid.TryParse(userIdClaim, out var userId))
        return Results.Unauthorized();

    var profile = await authService.GetProfileAsync(userId);
    return profile is not null ? Results.Ok(profile) : Results.NotFound();
})
.RequireAuthorization()
.WithName("GetProfile")
.Produces<UserProfile>()
.Produces(StatusCodes.Status401Unauthorized);

// ---- Health Check ----
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "identity" }))
   .WithTags("Health");

app.Run();
