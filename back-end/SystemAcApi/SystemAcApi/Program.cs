using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using MinimalCqrs;
using Scalar.AspNetCore;
using System.Text;
using SystemAcApi.Features.Kardex.Shared;
using SystemAcApi.Common.Authentication;
using SystemAcApi.Common.Endpoints;
using SystemAcApi.Common.Errors;
using SystemAcApi.Common.Persistence;
using SystemAcApi.Configurations;
using SystemAcApi.Features.Consultas.Shared;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Configuration 'ConnectionStrings:DefaultConnection' is required.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddMinimalCqrsFromAssemblyContaining<Program>();
builder.Services.AddScoped<IValorizacionService, ValorizacionService>();
builder.Services.AddScoped<MovimientoInventarioService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddHttpClient<ApisPeruClient>(client =>
{
    client.BaseAddress = new Uri("https://dniruc.apisperu.com/api/v1/");
    client.Timeout = TimeSpan.FromSeconds(15);
});

var externalJwtOptions = builder.Configuration.GetSection(ExternalJwtOptions.SectionName).Get<ExternalJwtOptions>()
    ?? throw new InvalidOperationException($"Configuration section '{ExternalJwtOptions.SectionName}' is required.");
externalJwtOptions.Validate();

builder.Services.AddSingleton(externalJwtOptions);
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(externalJwtOptions.SigningKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = true,
            ValidIssuer = externalJwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = externalJwtOptions.Audience,
            ValidateLifetime = true,
            RequireExpirationTime = true,
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

//Refactorizar Cors:AllowedOrigins q vengan del secrect
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException("Configuration 'Cors:AllowedOrigins' must contain at least one frontend origin.");
}

builder.Services.AddCors(options =>
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Authorization", "Content-Type", "X-Tenant-Code")));

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("Frontend");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference().AllowAnonymous(); // https://localhost:7107/scalar
}

app.UseAuthentication();
app.UseAuthorization();
app.MapEndpoints();

// Run the application using the environment-aware runner
await app.RunAppAsync();
