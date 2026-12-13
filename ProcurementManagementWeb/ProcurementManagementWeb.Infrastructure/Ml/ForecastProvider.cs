using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс реализует SSA-прогноз количества закупок на следующий месяц.
/// </summary>
public class ForecastProvider : IForecastProvider
{
    private readonly SsaOptions _options;
    private readonly ILogger<ForecastProvider> _logger;
    private readonly MLContext _ml = new(seed: 42);
    private readonly ConcurrentDictionary<string, Lazy<ITransformer>> _models = new();

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="options">Параметры SSA.</param>
    /// <param name="logger">Логгер.</param>
    public ForecastProvider(IOptions<SsaOptions> options, ILogger<ForecastProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public int MinimumObservations => _options.SeriesLength;

    /// <inheritdoc />
    public async Task<int> PredictNextMonthQuantityAsync(IReadOnlyList<PurchaseHistoryPoint> points,
        CancellationToken cancellationToken = default)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (_options.SeriesLength < _options.WindowSize + 1)
            {
                throw new InvalidOperationException("Ошибка конфигурации SSA: " +
                    $"SeriesLength должен быть не меньше WindowSize + 1. SeriesLength: {_options.SeriesLength}. " +
                    $"WindowSize: {_options.WindowSize}.");
            }

            string cacheKey = string.Join('|', points.Select(p => $"{p.Year}-{p.Month}:{p.Quantity}"));

            ITransformer model = _models.GetOrAdd(cacheKey,
                _ => new Lazy<ITransformer>(() => Train(points))).Value;

            cancellationToken.ThrowIfCancellationRequested();

            TimeSeriesPredictionEngine<SsaObservation, SsaPrediction> engine =
                model.CreateTimeSeriesEngine<SsaObservation, SsaPrediction>(_ml);

            SsaPrediction prediction = engine.Predict();

            int result = Math.Max(0, (int)Math.Round(prediction.Forecast[0], MidpointRounding.AwayFromZero));

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <summary>
    /// Метод обучает SSA-модель на ряде.
    /// </summary>
    /// <param name="points">Точки ряда.</param>
    /// <returns>Обученная модель.</returns>
    private ITransformer Train(IReadOnlyList<PurchaseHistoryPoint> points)
    {
        List<SsaObservation> data = points
            .Select(p => new SsaObservation { Quantity = p.Quantity })
            .ToList();

        IDataView training = _ml.Data.LoadFromEnumerable(data);

        SsaForecastingEstimator pipeline = _ml.Forecasting.ForecastBySsa(
            outputColumnName: nameof(SsaPrediction.Forecast),
            inputColumnName: nameof(SsaObservation.Quantity),
            windowSize: _options.WindowSize,
            seriesLength: _options.SeriesLength,
            trainSize: data.Count,
            horizon: _options.Horizon);

        ITransformer result = pipeline.Fit(training);

        return result;
    }
}
