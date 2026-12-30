using ProcurementManagementWeb.Application.Dto.Output;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса проверки прогноза на фактических данных истории.
/// </summary>
public interface IForecastBacktestService
{
    /// <summary>
    /// Метод сравнивает прогноз модели с фактом по хвосту каждого ряда истории.
    /// </summary>
    /// <param name="tailLength">Число последних месяцев, скрытых от модели.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Факт и прогноз по точкам каждого ряда.</returns>
    Task<BacktestOutput> GetBacktestAsync(int tailLength = 3, CancellationToken cancellationToken = default);
}