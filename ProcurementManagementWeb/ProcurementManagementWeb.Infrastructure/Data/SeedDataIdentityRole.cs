using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProcurementManagementWeb.Application.Constants;

/// <summary>
/// Класс инициализирует таблицу ролей начальными данными.
/// </summary>
namespace ProcurementManagementWeb.Infrastructure.Data;

public static class SeedDataIdentityRole
{
    /// <summary>
    /// Метод проверяет существование и создает роли.
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервисов.</param>
    public static async Task SeedRoleAsync(this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = serviceProvider.CreateScope();

        ApplicationDbContext db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await db.Database.MigrateAsync(cancellationToken);

        RoleManager<IdentityRole<int>> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<
            int>>>();

        foreach (string role in new[] { AppRoles.Employee, AppRoles.DepartmentManager })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int> { Name = role });
            }
        }
    }
}
