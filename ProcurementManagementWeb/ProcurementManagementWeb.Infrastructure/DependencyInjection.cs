using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Interfaces;
using ProcurementManagementWeb.Infrastructure.Data;
using ProcurementManagementWeb.Infrastructure.Identity;
using ProcurementManagementWeb.Infrastructure.Interfaces;
using ProcurementManagementWeb.Infrastructure.Ml;
using ProcurementManagementWeb.Infrastructure.Repositories;
using ProcurementManagementWeb.Infrastructure.Services;
using System.Text;

namespace ProcurementManagementWeb.Infrastructure;

/// <summary>
/// Класс регистрирует зависимости слоя Infrastructure в контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод добавляет инициализацию сервисов слоя Infrastructure в коллекцию сервисов. 
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    /// <returns>Коллекция зарегистрированных сервисов.</returns>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options => { options.UseNpgsql(connectionString); });

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddHttpContextAccessor();

        ServicesInit(services);
        MlInit(services, configuration);
        AuthServicesInit(services);
        IdentityInit(services);
        AuthenticationInit(services, configuration);

        return services;
    }

    /// <summary>
    /// Метод регистрирует сервисы.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    private static void ServicesInit(IServiceCollection services)
    {
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();
        services.AddScoped<IApprovalRoutingPolicy, ApprovalRoutingPolicy>();
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
    }

    /// <summary>
    /// Метод регистрирует сервисы ML-модуля.
    /// </summary>
    /// <param name="services">Регистрация зависимостей.</param>
    /// <param name="configuration">Конфигурация приложения.</param>
    private static void MlInit(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MlOptions>(configuration.GetSection("Ml:HistoryCsvPath"));
        services.Configure<HoltWintersOptions>(configuration.GetSection("Ml:HoltWinters"));

        services.AddSingleton<IPurchaseHistoryProvider, PurchaseHistoryProvider>();
        services.AddSingleton<IForecastProvider, ExponentialSmoothingForecastProvider>();
        services.AddSingleton<IForecastProvider, HoltWintersForecastProvider>();
        services.AddSingleton<IForecastBacktester, HoltWintersForecastProvider>();
    }

    /// <summary>
    /// Метод регистрирует сервисы аутентификации, регистрации.
    /// </summary>
    /// <param name="services">Регистрация зависимостей.</param>
    private static void AuthServicesInit(IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
    }

    /// <summary>
    /// Метод регистрирует Identity сервисы.
    /// </summary>
    /// <param name="services">Регистрация зависимостей.</param>
    private static void IdentityInit(IServiceCollection services)
    {
        // TODO: Временная настройка.
        services.Configure<IdentityOptions>(options =>
        {
            options.Password.RequiredLength = 1;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.User.RequireUniqueEmail = true;
        });

        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<int>>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
    }

    /// <summary>
    /// Метод регистрирует сервисы аутентификации.
    /// </summary>
    /// <param name="services">Регистрация зависимостей.</param>
    private static void AuthenticationInit(IServiceCollection services, IConfiguration configuration)
    {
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
                    ValidIssuer = configuration["Jwt:Issuer"]!,
                    ValidAudience = configuration["Jwt:Audience"]!,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                        configuration["Jwt:SecretKey"]!)),
                    ClockSkew = TimeSpan.Zero,
                };
            });

        // Настройка авторизации
        services.AddAuthorization(options => options.DefaultPolicy =
            new AuthorizationPolicyBuilder
                    (JwtBearerDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser()
                .Build());
    }
}