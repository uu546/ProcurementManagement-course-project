using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Services;

namespace ProcurementManagementWeb.Application;

/// <summary>
/// Класс регистрирует зависимости слоя Application в контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Метод добавляет инициализацию сервисов слоя Application в коллекцию сервисов. 
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    /// <returns>Коллекция зарегистрированных сервисов.</returns>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddAutoMapper(cfg => cfg.AddMaps(typeof(DependencyInjection).Assembly));

        ServicesInit(services);

        return services;
    }

    /// <summary>
    /// Метод регистрирует сервисы.
    /// </summary>
    /// <param name="services">Коллекция сервисов.</param>
    private static void ServicesInit(IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
        services.AddScoped<IApprovalService, ApprovalService>();
        services.AddScoped<IForecastService, ForecastService>();
        services.AddScoped<IForecastBacktestService, ForecastBacktestService>();
    }
}
