using AuthCheck.Api.Configurations;
using AuthCheck.Application;
using AuthCheck.Application.UseCases.Auth.Register;
using AuthCheck.Infrastructure;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

// Registro de los validadores de FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<RegisterValidator>();
builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddControllers();

// 1. CONFIGURA EL SERVICIO DE FORWARDED HEADERS
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    // ESTAS DOS LÍNEAS SON LA CLAVE:
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            //builder
            //       .AllowAnyOrigin()
            //       .AllowAnyHeader()
            //       .AllowAnyMethod();
            builder.SetIsOriginAllowed(_ => true)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
        });
});

var app = builder.Build();

app.MapDefaultEndpoints();

app.UseMiddleware<AuthCheck.Api.Middlewares.GlobalExceptionHandlingMiddleware>();

// 2. USA EL MIDDLEWARE DE FORWARDED HEADERS (¡MUY IMPORTANTE EL ORDEN!)
//    Debe ser una de las primeras cosas que se configuran.
app.UseForwardedHeaders();

app.UseCors("AllowAll");

app.UseDefaultFiles();
app.UseStaticFiles();

//if (app.Environment.IsDevelopment())
//{
app.MapOpenApi();
app.UseSwaggerUi(options =>
{
    options.Path = "/openapi";
    options.DocumentPath = "/openapi/v1.json";
});
//app.UseReDoc(options =>
//{
//    options.Path = "/openapi";
//    options.DocumentTitle = "AuthCheck API Documentation";
//    options.DocumentPath = "/openapi/v1.json";
//});
//}


app.UseHttpsRedirection();
app.UseAuthentication(); // <-- Importante
app.UseMiddleware<AuthCheck.Api.Middlewares.TenantResolutionMiddleware>();
app.UseMiddleware<AuthCheck.Api.Middlewares.LanguageResolutionMiddleware>();
app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("index.html");

// Run the application using the environment-aware runner
await app.RunAppAsync();


