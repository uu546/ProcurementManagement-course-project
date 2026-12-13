using ProcurementManagementWeb.Application.Dto.Output;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса оценки качества прогноза (бэктест).
/// </summary>
public interface IForecastBacktestService
{
    /// <summary>
    /// Метод оценивает качество SSA на holdout-хвосте всех рядов истории.
    /// </summary>
    /// <param name="windowSize">Окно SSA или null (из конфигурации).</param>
    /// <param name="seriesLength">Буфер ряда или null (из конфигурации).</param>
    /// <param name="holdout">Число точек хвоста (по умолчанию 3).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Метрики по сериям и агрегат.</returns>
    Task<BacktestOutput> GetBacktestAsync(int? windowSize = null, int? seriesLength = null, int holdout = 3,
        CancellationToken cancellationToken = default);
}
