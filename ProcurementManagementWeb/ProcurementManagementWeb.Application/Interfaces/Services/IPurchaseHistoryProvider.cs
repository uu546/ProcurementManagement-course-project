using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс провайдера истории закупок для ML-модуля.
/// </summary>
public interface IPurchaseHistoryProvider
{
    /// <summary>
    /// Метод получает все временные ряды истории.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список рядов.</returns>
    Task<IReadOnlyList<PurchaseHistorySeries>> GetAllSeriesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает ряд истории пары отдел–товар.
    /// </summary>
    /// <param name="departmentCode">Код отдела.</param>
    /// <param name="productCode">Код товара.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Точки ряда.</returns>
    Task<IReadOnlyList<PurchaseHistoryPoint>> GetSeriesAsync(string departmentCode, string productCode,
        CancellationToken cancellationToken = default);
}
