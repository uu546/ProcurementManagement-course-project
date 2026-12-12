using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Identity;
using System.Data;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс инициализирует менеджеров отдела.
/// </summary>
public static class UserSeeder
{
    /// <summary>
    /// Метод создаёт по одному менеджеру на отдел.
    /// </summary>
    /// <param name="services">Провайдер сервисов.</param>
    /// <param name="db">Контекст БД.</param>
    /// <param name="userManager">Менеджер пользователей.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public static async Task SeedManagerAsync(this IServiceProvider services,
        ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

        try
        {
            (string Email, string FirstName, string LastName, string DepartmentCode)[] managers =
            [
                ("manager.it@demo.local", "Ирина", "Менеджерова", "IT"),
            ("manager.sales@demo.local", "Сергей", "Продажин", "SALES"),
            ("manager.hr@demo.local", "Ольга", "Кадрова", "HR"),
            ("manager.finance@demo.local", "Фёдор", "Финансов", "FINANCE")
            ];

            foreach ((string email, string firstName, string lastName, string departmentCode) in managers)
            {
                if (await userManager.FindByEmailAsync(email) is not null)
                {
                    continue;
                }

                DepartmentEntity? department = await db.Departments
                    .FirstOrDefaultAsync(d => d.Code == departmentCode, cancellationToken);

                if (department is null)
                {
                    continue;
                }

                ApplicationUser user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    DepartmentId = department.Id,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager.CreateAsync(user, "demo");

                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, AppRoles.DepartmentManager);
                }
            }

            await transaction.CommitAsync(cancellationToken);
        }

        catch
        {
            await transaction.RollbackAsync(cancellationToken);

                throw;
        }
    }

    /// <summary>
    /// Метод создаёт сотрудников в каждом отделе.
    /// </summary>
    /// <param name="services">Провайдер сервисов.</param>
    /// <param name="db">Контекст БД.</param>
    /// <param name="userManager">Менеджер пользователей.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public static async Task SeedEmployeeAsync(this IServiceProvider services,
        ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted);

        try
        {
            (string Email, string FirstName, string LastName, string DepartmentCode)[] employees =
            [
                ("employee.it@demo.local", "Алексей", "Сотрудник ИТ", "IT"),
            ("employee.sales@demo.local", "Виктор", "Сотрудник Продажин", "SALES"),
            ("employee.hr@demo.local", "Виктория", "Сотрудник Кадрова", "HR"),
            ("employee.finance@demo.local", "Никита", "Сотрудник Финансов", "FINANCE")
            ];

            foreach ((string email, string firstName, string lastName, string departmentCode) in employees)
            {
                if (await userManager.FindByEmailAsync(email) is not null)
                {
                    continue;
                }

                DepartmentEntity? department = await db.Departments
                    .FirstOrDefaultAsync(d => d.Code == departmentCode, cancellationToken);

                if (department is null)
                {
                    continue;
                }

                ApplicationUser user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    DepartmentId = department.Id,
                    EmailConfirmed = true
                };

                IdentityResult createResult = await userManager.CreateAsync(user, "demo");

                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, AppRoles.Employee);
                }
            }

            await transaction.CommitAsync(cancellationToken);
        }

        catch
        {
            await transaction.RollbackAsync(cancellationToken);

            throw;
        }
    }
}
