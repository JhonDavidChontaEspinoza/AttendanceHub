using AuthCheck.Application.Dtos;
using AuthCheck.Application.Interfaces;
using AuthCheck.Application.UseCases.Auth.Login;
using AuthCheck.Application.UseCases.Auth.Refresh;
using AuthCheck.Domain.Entities;
using AuthCheck.Infrastructure.Configuration;
using AuthCheck.Infrastructure.Email;
using AuthCheck.Infrastructure.Persistence;
using AuthCheck.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using Npgsql;

namespace AuthCheck.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Configurar EF Core y PostgreSQL con NpgsqlDataSource y Dynamic JSON
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(dataSource,
                npgsqlOptionsAction: sqlOptions =>
                {
                    sqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "auth_check");
                });
                options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
            });

        // Agrega y valida tus opciones
        services.AddOptions<FrontEndUrlsOptionsDto>()
            .Bind(configuration.GetSection(FrontEndUrlsOptionsDto.SectionName))
            .ValidateDataAnnotations() // Usa los atributos [Required], [Url], etc.
            .ValidateOnStart(); // Hace que la app falle al iniciar si la config es inválida
        services.Configure<MailjetSettings>(configuration.GetSection("Mailjet"));
        // 2. Configurar ASP.NET Core Identity               
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.SignIn.RequireConfirmedAccount = true;

            // 1. Asignamos nombres a nuestros providers
            options.Tokens.EmailConfirmationTokenProvider = "AccountActivation";
            options.Tokens.PasswordResetTokenProvider = "PasswordReset";
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders() // Mantenemos los defaults

        // 2. Registramos los providers nombrados
        .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>("AccountActivation")
        .AddTokenProvider<DataProtectorTokenProvider<ApplicationUser>>("PasswordReset");

        // --- 3. CONFIGURAMOS LOS TIEMPOS DE VIDA ---

        // Tiempos por defecto (si no se especifica)
        services.Configure<DataProtectionTokenProviderOptions>(options =>
            options.TokenLifespan = TimeSpan.FromHours(2));

        // Token de Activación de Cuenta: 24 horas
        services.Configure<DataProtectionTokenProviderOptions>("AccountActivation", options =>
            options.TokenLifespan = TimeSpan.FromHours(24));

        // Token de Reseteo de Contraseña: 1 hora
        services.Configure<DataProtectionTokenProviderOptions>("PasswordReset", options =>
            options.TokenLifespan = TimeSpan.FromHours(1));

        // 3. Configurar Autenticación con JWT
        services.AddAuthentication(options =>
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
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.")))
            };
        });

        // Cargar la configuración de appsettings para los tokens de propósito
        services.Configure<PurposeTokenSettings>(configuration.GetSection("PurposeToken"));

        // 4. Registrar nuestros servicios de infraestructura
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<ILanguageProvider, LanguageProvider>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddSingleton<ITokenGeneratorService, JwtTokenGeneratorService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IEmailTemplateService, EmbeddedEmailTemplateService>();
        services.AddSingleton<IPurposeTokenService, PurposeTokenService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IQrLoginSessionService, QrLoginSessionService>();
        services.AddScoped<AuthCheck.Infrastructure.Persistence.Seeders.PermissionRuntimeSeeder>();

        // Register use cases that depend on infrastructure services
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RefreshTokenUseCase>();

        return services;
    }
}


