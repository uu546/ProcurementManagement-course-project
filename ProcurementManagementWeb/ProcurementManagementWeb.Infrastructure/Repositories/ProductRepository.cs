using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Data;
using System.Data;

namespace ProcurementManagementWeb.Infrastructure.Repositories;

/// <summary>
/// Класс реализует методы репозитория товаров.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="db">Контекст БД.</param>
    public ProductRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductEntity>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        List<ProductEntity> result = await _db.Products
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ToListAsync(cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<ProductEntity?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        ProductEntity? result = await _db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == productId, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductEntity>> GetProductByIdsAsync(IEnumerable<int> productIds,
        CancellationToken cancellationToken = default)
    {
        List<ProductEntity> result = await _db.Products
            .AsNoTracking()
            .Where(e => productIds.Contains(e.Id))
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<bool> CheckProductExistsByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        bool result = await _db.Products
           .AsNoTracking()
           .AnyAsync(d => d.Code == code, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task CreateProductAsync(ProductEntity entity, CancellationToken cancellationToken = default)
    {
        await _db.Products.AddAsync(entity, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateProductAsync(ProductEntity entity, CancellationToken cancellationToken = default)
    {
        int affected = await _db.Products
            .Where(p => p.Id == entity.Id)
            .ExecuteUpdateAsync(set => set
            .SetProperty(p => p.Name, entity.Name)
            .SetProperty(p => p.Price, entity.Price)
            .SetProperty(p => p.ImageUrl, p => entity.ImageUrl), 
            cancellationToken);

        if (affected <= 0)
        {
            throw new KeyNotFoundException($"Ошибка при обновлении товара: " +
                                           $"товар не найден. ProductId: {entity.Id}.");
        }
    }

    /// <inheritdoc />
    public async Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default)
    {
        int deletedProduct = await _db.Products
            .Where(p => p.Id == productId)
            .ExecuteDeleteAsync(cancellationToken);

        if (deletedProduct <= 0)
        {
            throw new KeyNotFoundException($"Ошибка при удалении товара: " +
                                           $"товар не найден. ProductId: {productId}.");
        }

        //using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(
        //    IsolationLevel.ReadCommitted, cancellationToken);

        //try
        //{
        //    await _db.PurchaseRequestItems
        //        .Where(p => p.ProductId == productId)
        //        .ExecuteDeleteAsync(cancellationToken);

        //    int deletedProduct = await _db.Products
        //        .Where(p => p.Id == productId)
        //        .ExecuteDeleteAsync(cancellationToken);

        //    if (deletedProduct <= 0)
        //    {
        //        throw new KeyNotFoundException($"Ошибка при удалении товара: " +
        //                                       $"товар не найден. ProductId {productId}.");
        //    }

        //    await transaction.CommitAsync(cancellationToken);
        //}

        //catch
        //{
        //    await transaction.RollbackAsync(cancellationToken);

        //    throw;
        //}
    }
}