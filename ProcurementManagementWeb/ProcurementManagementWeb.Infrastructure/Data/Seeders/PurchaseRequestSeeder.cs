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

        IList<ApplicationUser> creators = (await userManager.GetUsersInRoleAsync(AppRoles.Employee)).Take(3).ToList();

        IList<ProductEntity> products = await db.Products
         .AsNoTracking()
         .OrderBy(p => p.Id)
         .Take(6)
         .ToListAsync(cancellationToken);

        List<PurchaseRequestEntity> purchaseRequests = new();
        int productIndex = 0;
        foreach (var c in creators)
        {
            purchaseRequests.Add(new PurchaseRequestEntity
            {
                CreatorDepartmentId = c.DepartmentId,
                CreatedBy = c.Id,
                CreatorFullName = $"{c.LastName} {c.FirstName}",
                Status = PurchaseRequestStatusEnum.PendingApproval,
                CreatedAt = DateTime.UtcNow,
                PurchaseRequestItemEntities =
           [
               new()
                {
                    ProductId = products[productIndex++].Id,
                    Quantity = 10,
                    ProductUnitPrice = products[0].Price
                },
                new()
                {
                    ProductId = products[productIndex++].Id,
                    Quantity = 2,
                    ProductUnitPrice = products[1].Price
                }
           ]
            });
        }

        await db.PurchaseRequests.AddRangeAsync(purchaseRequests, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}