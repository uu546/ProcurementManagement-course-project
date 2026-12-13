using ProcurementManagementWeb.Application.Dto.Output;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса прогноза потребностей в закупках.
/// </summary>
public interface IForecastService
{
    /// <summary>
    /// Метод получает прогноз по товару для отдела текущего авторизованного пользователя.
    /// </summary>
    /// <param name="productId">Id товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Прогноз, история и ориентировочная стоимость.</returns>
    Task<ForecastOutput> GetForecastAsync(int productId, CancellationToken cancellationToken = default);
}
