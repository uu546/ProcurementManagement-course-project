using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс провайдера ML-прогноза потребностей в закупках.
/// </summary>
public interface IForecastProvider
{
    /// <summary>
    /// Минимальное число наблюдений ряда для прогноза.
    /// </summary>
    int MinimumObservations { get; }

    /// <summary>
    /// Метод прогнозирует количество закупок на заданное число месяцев вперёд.
    /// </summary>
    /// <param name="points">Точки ряда, упорядоченные по году и месяцу.</param>
    /// <param name="horizon">Горизонт прогноза в месяцах.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Неотрицательные прогнозные значения без округления.</returns>
    Task<IReadOnlyList<double>> PredictAsync(IReadOnlyList<PurchaseHistoryPoint> points, int horizon,
        CancellationToken cancellationToken = default);
}