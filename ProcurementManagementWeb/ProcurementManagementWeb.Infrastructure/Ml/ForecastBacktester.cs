using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс реализует бэктест SSA: обучение на train-ряде и прогноз holdout-хвоста.
/// </summary>
public class ForecastBacktester : IForecastBacktester
{
    private readonly SsaOptions _options;
    private readonly ILogger<ForecastBacktester> _logger;
    private readonly MLContext _ml = new(seed: 42);

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="options">Параметры SSA.</param>
    /// <param name="logger">Логгер.</param>
    public ForecastBacktester(IOptions<SsaOptions> options, ILogger<ForecastBacktester> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public int DefaultWindowSize => _options.WindowSize;

    /// <inheritdoc />
    public int DefaultSeriesLength => _options.SeriesLength;

    /// <inheritdoc />
    public async Task<IReadOnlyList<float>> PredictHoldoutAsync(IReadOnlyList<PurchaseHistoryPoint> train,
        int windowSize, int seriesLength, int holdout, CancellationToken cancellationToken = default)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (train.Count < seriesLength)
            {
                throw new InvalidOperationException("Ошибка при бэктесте: " +
                    $"обучающая часть короче SeriesLength. Train: {train.Count}. SeriesLength: {seriesLength}.");
            }

            List<SsaObservation> data = train
                .Select(p => new SsaObservation { Quantity = p.Quantity })
                .ToList();

            IDataView training = _ml.Data.LoadFromEnumerable(data);

            SsaForecastingEstimator pipeline = _ml.Forecasting.ForecastBySsa(
                outputColumnName: nameof(SsaPrediction.Forecast),
                inputColumnName: nameof(SsaObservation.Quantity),
                windowSize: windowSize,
                seriesLength: seriesLength,
                trainSize: data.Count,
                horizon: holdout);

            ITransformer model = pipeline.Fit(training);

            TimeSeriesPredictionEngine<SsaObservation, SsaPrediction> engine =
                model.CreateTimeSeriesEngine<SsaObservation, SsaPrediction>(_ml);

            SsaPrediction prediction = engine.Predict();

            IReadOnlyList<float> result = prediction.Forecast.Take(holdout).ToList();

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }
}
