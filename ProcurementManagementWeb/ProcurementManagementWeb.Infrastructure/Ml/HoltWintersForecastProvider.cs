using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;
using ProcurementManagementWeb.Infrastructure.Helpers;

namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс реализует прогноз методом Хольта-Уинтерса (аддитивная сезонность).
/// </summary>
public sealed class HoltWintersForecastProvider : IForecastProvider, IForecastBacktester
{
    private readonly HoltWintersOptions _options;
    private readonly ILogger<HoltWintersForecastProvider> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="options">Параметры метода.</param>
    /// <param name="logger">Логгер.</param>
    public HoltWintersForecastProvider(IOptions<HoltWintersOptions> options,
        ILogger<HoltWintersForecastProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public int MinimumObservations => _options.SeasonLength * _options.MinimumSeasons;

    /// <inheritdoc />
    public int MinimumTrainObservations => MinimumObservations;

    /// <inheritdoc />
    public Task<int> GetPredictNextMonthAsync(IReadOnlyList<PurchaseHistoryPoint> points,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            if (points is null || points.Count < MinimumObservations)
            {
                throw new InvalidOperationException(
                    "Ошибка при построении прогноза: " +
                    $"недостаточно исторических данных. Observations: {points?.Count ?? 0}. " +
                    $"Required: {MinimumObservations}.");
            }

            double[] series = HoltWintersAlgorithmHelper.PrepareSeries(points, cancellationToken);

            HoltWintersState state = HoltWintersAlgorithmHelper.Fit(series, _options, cancellationToken);

            int result = HoltWintersAlgorithmHelper.Forecast(state, _options, series.Length)[0];

            return Task.FromResult(result);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при расчете прогноза методом Хольта–Уинтерса.");

            throw;
        }
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<int>> PredictTailAsync(IReadOnlyList<PurchaseHistoryPoint> train, int tailLength,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            if (train is null || train.Count < MinimumTrainObservations)
            {
                throw new InvalidOperationException(
                    "Ошибка при построении прогноза для бэктеста: " +
                    $"недостаточно исторических данных. Observations: {train?.Count ?? 0}. " +
                    $"Required: {MinimumTrainObservations}.");
            }

            if (tailLength < 1)
            {
                throw new InvalidOperationException(
                    "Ошибка при построении прогноза: " +
                    $"число прогнозируемых месяцев должно быть не меньше 1. Months: {tailLength}.");
            }

            double[] series = HoltWintersAlgorithmHelper.PrepareSeries(train, cancellationToken);

            HoltWintersState state = HoltWintersAlgorithmHelper.Fit(series, _options, cancellationToken);

            IReadOnlyList<int> result = HoltWintersAlgorithmHelper.Forecast(state, _options, series.Length,
                tailLength);

            return Task.FromResult(result);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при расчете прогноза методом Хольта–Уинтерса.");

            throw;
        }
    }
}