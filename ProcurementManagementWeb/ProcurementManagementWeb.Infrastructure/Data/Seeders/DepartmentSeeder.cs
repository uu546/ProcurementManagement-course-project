using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс инициализации таблицу отделов начальными данными.
/// </summary>
public static class DepartmentSeeder
{
    /// <summary>
    /// Метод инициализирует таблицу отделов начальными данными.
    /// </summary>
    public static async Task SeedDepartmentAsync(this IServiceProvider services,
        ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Departments.AnyAsync(cancellationToken))
        {
            return;
        }

        List<DepartmentEntity> departments =
        [
            new() { Code = "IT", Name = "IT-отдел" },
            new() { Code = "SALES", Name = "Отдел продаж" },
            new() { Code = "HR", Name = "Отдел кадров" },
            new() { Code = "FINANCE", Name = "Финансовый отдел" }
        ];

        await db.Departments.AddRangeAsync(departments, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}