using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс предсказания хвоста ряда для оценки качества модели.
/// </summary>
public interface IForecastBacktester
{
    /// <summary>
    /// Минимальное число обучающих наблюдений.
    /// </summary>
    int MinimumTrainObservations { get; }

    /// <summary>
    /// Метод обучает модель на обучающем ряде и предсказывает заданное число следующих месяцев.
    /// </summary>
    /// <param name="train">Обучающая часть ряда.</param>
    /// <param name="tailLength">Число предсказываемых месяцев.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Неотрицательные прогнозные значения.</returns>
    Task<IReadOnlyList<int>> PredictTailAsync(IReadOnlyList<PurchaseHistoryPoint> train, int tailLength,
        CancellationToken cancellationToken = default);
}