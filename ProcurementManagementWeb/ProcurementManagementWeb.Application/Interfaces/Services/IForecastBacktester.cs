using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс бэктеста SSA-модели.
/// </summary>
public interface IForecastBacktester
{
    /// <summary>
    ///WindowSize из конфигурации по умолчанию.
    /// </summary>
    int DefaultWindowSize { get; }

    /// <summary>
    /// SeriesLength из конфигурации по умолчанию.
    /// </summary>
    int DefaultSeriesLength { get; }

    /// <summary>
    /// Метод обучает модель на train-ряде и предсказывает holdout-хвост.
    /// </summary>
    /// <param name="train">Обучающая часть ряда.</param>
    /// <param name="windowSize">Длина окна SSA.</param>
    /// <param name="seriesLength">Длина буфера ряда.</param>
    /// <param name="holdout">Число предсказываемых точек.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Прогнозные значения (float).</returns>
    Task<IReadOnlyList<float>> PredictHoldoutAsync(IReadOnlyList<PurchaseHistoryPoint> train,
        int windowSize, int seriesLength, int holdout, CancellationToken cancellationToken = default);
}
