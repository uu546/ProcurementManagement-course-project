using Microsoft.EntityFrameworkCore;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс приминения миграций.
/// </summary>
public static class ApplyMigrationSeeder
{
    /// <summary>
    /// Метод применяет миграции Ef Core.
    /// </summary>
    /// <param name="serviceProvider">Провайдер сервисов.</param>
    /// <param name="db">Контекст базы данных.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns></returns>
    public static async Task ApplyMigrateAsync(this IServiceProvider serviceProvider, ApplicationDbContext db,
        CancellationToken cancellationToken = default)
    {
        await db.Database.MigrateAsync(cancellationToken);
    }
}