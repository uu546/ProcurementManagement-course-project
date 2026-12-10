using Microsoft.AspNetCore.Identity;
using ProcurementManagementWeb.Application.Constants;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс инициализирует таблицу ролей начальными данными.
/// </summary>
public static class DataIdentityRoleSeeder
{
    /// <summary>
    /// Метод проверяет существование и создает роли.
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервисов.</param>
    public static async Task SeedRoleAsync(this IServiceProvider serviceProvider,
       RoleManager<IdentityRole<int>> roleManager, CancellationToken cancellationToken = default)
    {
        string[] roles =
        {
            AppRoles.Employee,
            AppRoles.DepartmentManager
        };

        foreach (string role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<int> { Name = role });
            }
        }
    }
}
