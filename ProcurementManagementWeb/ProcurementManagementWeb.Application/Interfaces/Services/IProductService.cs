using ProcurementManagementWeb.Application.Dto.Input.Product;
using ProcurementManagementWeb.Application.Dto.Output;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса товаров.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Метод получает список товаров.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список товаров.</returns>
    Task<IReadOnlyList<ProductOutput>> GetProductsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает товар по Id.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные товара.</returns>
    Task<ProductOutput> GetProductByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает товар.
    /// </summary>
    /// <param name="input">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CreateProductAsync(CreateProductInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод обновляет товар.
    /// </summary>
    /// <param name="input">Данные товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateProductAsync(UpdateProductInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод удаляет товар.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task DeleteProductAsync(int productId, CancellationToken cancellationToken = default);
}