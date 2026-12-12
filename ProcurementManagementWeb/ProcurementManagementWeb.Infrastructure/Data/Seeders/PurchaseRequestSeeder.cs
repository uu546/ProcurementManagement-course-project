using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Domain.Enums;
using ProcurementManagementWeb.Infrastructure.Identity;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс инициализирует таблицу заявок на закупку начальными данными.
/// </summary>
public static class PurchaseRequestSeeder
{
    /// <summary>
    /// Метод инициализирует таблицу заявок на закупку начальными данными.
    /// </summary>
    /// <param name="services">Провайдер сервисов.</param>
    /// <param name="db">Контекст БД.</param>
    /// <param name="userManager">Менеджер пользователей.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public static async Task SeedPurchaseRequestAsync(this IServiceProvider services,
        ApplicationDbContext db, UserManager<ApplicationUser> userManager,
        CancellationToken cancellationToken = default)
    {
        if (await db.PurchaseRequests.AnyAsync(cancellationToken))
        {
            return;
        }

        IList<ApplicationUser> employees = await userManager.GetUsersInRoleAsync(AppRoles.Employee);

        if (employees.Count == 0)
        {
            return;
        }

        ApplicationUser creator = employees[0];

        List<ProductEntity> products = await db.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .Take(2)
            .ToListAsync(cancellationToken);

        if (products.Count < 2)
        {
            return;
        }

        PurchaseRequestEntity purchaseRequest = new()
        {
            CreatorDepartmentId = creator.DepartmentId,
            CreatedBy = creator.Id,
            CreatorFullName = $"{creator.LastName} {creator.FirstName}",
            Status = PurchaseRequestStatusEnum.PendingApproval,
            CreatedAt = DateTime.UtcNow,
            PurchaseRequestItemEntities =
            [
                new()
                {
                    ProductId = products[0].Id,
                    Quantity = 10,
                    ProductUnitPrice = products[0].Price
                },
                new()
                {
                    ProductId = products[1].Id,
                    Quantity = 2,
                    ProductUnitPrice = products[1].Price
                }
            ]
        };

        await db.PurchaseRequests.AddAsync(purchaseRequest, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}
