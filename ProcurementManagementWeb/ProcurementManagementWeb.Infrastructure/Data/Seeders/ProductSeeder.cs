using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Data.Seeders;

/// <summary>
/// Класс инициализирует таблицу товаров начальными данными.
/// </summary>
public static class ProductSeeder
{
    /// <summary>
    /// Метод инициализирует таблицу товаров начальными данными.
    /// </summary>
    /// <param name="services">Провайдер сервисов.</param>
    /// <param name="db">Контекст БД.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    public static async Task SeedProductAsync(this IServiceProvider services,
        ApplicationDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Products.AnyAsync(cancellationToken))
        {
            return;
        }

        List<ProductEntity> products =
         [
            new() { Code = "MON-DELL-24", Name = "Монитор Dell 24\"", Price = 25000,
                ImageUrl = "/images/products/monitor-dell.jpg" },

            new() { Code = "LAPTOP-HP", Name = "Ноутбук HP", Price = 85000,
                ImageUrl = "/images/products/laptop-hp.jpg" },

            new() { Code = "KEYBOARD-LOGI", Name = "Клавиатура Logitech", Price = 4500,
                ImageUrl = "/images/products/keyboard-logi.jpg" },

            new() { Code = "MOUSE-LOGI", Name = "Мышь Logitech", Price = 3500,
                ImageUrl = "/images/products/mouse-logi.jpg" },

            new() { Code = "HEADSET-SONY", Name = "Наушники Sony", Price = 12000,
                ImageUrl = "/images/products/headset-sony.jpg" },

            new() { Code = "WEBCAM-LOGI", Name = "Веб-камера Logitech", Price = 8000,
                ImageUrl = "/images/products/webcam-logi.jpg" },

            new() { Code = "CHAIR-ERGO", Name = "Офисное кресло", Price = 35000,
                ImageUrl = "/images/products/chair-ergo.jpg" },

            new() { Code = "DESK-ADJ", Name = "Стол регулируемый", Price = 45000,
                ImageUrl = "/images/products/desk-adj.jpg" },

             new() { Code = "SOFA", Name = "Диван офисный", Price = 45000,
                ImageUrl = null }
         ];

        await db.Products.AddRangeAsync(products, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }
}