using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Interfaces.Repositories;

/// <summary>
/// Интерфейс репозитория товаров.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Метод получает список товаров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список товаров.</returns>
    Task<IReadOnlyList<ProductEntity>> GetProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает товар по Id.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные товара.</returns>
    Task<ProductEntity?> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает товары по списку Id для цен при создании заявки.
    /// </summary>
    /// <param name="productIds">Список Id товаров.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список найденных товаров.</returns>
    Task<IReadOnlyList<ProductEntity>> GetProductByIdsAsync(IEnumerable<int> productIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод проверяет существование товара по коду отдела.
    /// </summary>
    /// <param name="code">Код товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Признак проверки.</returns>
    Task<bool> CheckProductExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает товар.
    /// </summary>
    /// <param name="entity">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CreateProductAsync(ProductEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод обновляет товар.
    /// </summary>
    /// <param name="entity">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateProductAsync(ProductEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод удаляет товар. При наличии связанных записей БД отклонит удаление (FK Restrict).
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
}