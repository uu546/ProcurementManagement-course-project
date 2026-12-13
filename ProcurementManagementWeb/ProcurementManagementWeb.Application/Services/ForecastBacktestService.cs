using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Класс реализует оценку качества SSA-прогноза на holdout-хвосте.
/// </summary>
public class ForecastBacktestService : IForecastBacktestService
{
    private readonly IPurchaseHistoryProvider _historyProvider;
    private readonly IForecastBacktester _backtester;
    private readonly ILogger<ForecastBacktestService> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="historyProvider">Провайдер истории.</param>
    /// <param name="backtester">Бэктестер SSA.</param>
    /// <param name="logger">Логгер.</param>
    public ForecastBacktestService(
        IPurchaseHistoryProvider historyProvider,
        IForecastBacktester backtester,
        ILogger<ForecastBacktestService> logger)
    {
        _historyProvider = historyProvider;
        _backtester = backtester;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<BacktestOutput> GetBacktestAsync(int? windowSize = null, int? seriesLength = null,
        int holdout = 3, CancellationToken cancellationToken = default)
    {
        try
        {
            int window = windowSize ?? _backtester.DefaultWindowSize;
            int length = seriesLength ?? _backtester.DefaultSeriesLength;

            if (holdout < 1)
            {
                throw new InvalidOperationException("Ошибка при бэктесте: " +
                                                    $"holdout должен быть не меньше 1. Holdout: {holdout}.");
            }

            if (length < window + 1)
            {
                throw new InvalidOperationException("Ошибка при бэктесте: " +
                    $"SeriesLength должен быть не меньше WindowSize + 1. SeriesLength: {length}. WindowSize: {window}.");
            }

            IReadOnlyList<PurchaseHistorySeries> allSeries = await _historyProvider
                .GetAllSeriesAsync(cancellationToken);

            List<BacktestSeriesOutput> seriesOutputs = [];
            List<(int Actual, float Predicted)> pool = [];
            int skipped = 0;

            foreach (PurchaseHistorySeries series in allSeries)
            {
                if (series.Points.Count < holdout + length)
                {
                    skipped++;
                    continue;
                }

                int trainCount = series.Points.Count - holdout;

                IReadOnlyList<PurchaseHistoryPoint> train = series.Points.Take(trainCount).ToList();
                IReadOnlyList<PurchaseHistoryPoint> test = series.Points.Skip(trainCount).ToList();

                IReadOnlyList<float> predictions = await _backtester
                    .PredictHoldoutAsync(train, window, length, holdout, cancellationToken);

                List<BacktestPointOutput> points = [];

                for (int i = 0; i < holdout; i++)
                {
                    int actual = test[i].Quantity;
                    float predicted = predictions[i];

                    points.Add(new BacktestPointOutput
                    {
                        Year = test[i].Year,
                        Month = test[i].Month,
                        Actual = actual,
                        Predicted = (float)Math.Round(predicted, 2),
                        AbsoluteError = (float)Math.Round(Math.Abs(actual - predicted), 2)
                    });

                    pool.Add((actual, predicted));
                }

                seriesOutputs.Add(new BacktestSeriesOutput
                {
                    DepartmentCode = series.DepartmentCode,
                    ProductCode = series.ProductCode,
                    TrainObservations = trainCount,
                    Mae = Math.Round(points.Average(p => p.AbsoluteError), 3),
                    Rmse = Math.Round(Math.Sqrt(points.Average(p => p.AbsoluteError * p.AbsoluteError)), 3),
                    MapePercent = Math.Round(Mape(points.Select(p => (p.Actual, p.Predicted))), 3),
                    Points = points
                });
            }

            if (pool.Count == 0)
            {
                throw new InvalidOperationException("Ошибка при бэктесте: " +
                    $"нет рядов достаточной длины. SeriesLength: {length}. Holdout: {holdout}.");
            }

            BacktestOutput result = new()
            {
                WindowSize = window,
                SeriesLength = length,
                Holdout = holdout,
                EvaluatedSeries = seriesOutputs.Count,
                SkippedSeries = skipped,
                AggregateMae = Math.Round(pool.Average(p => Math.Abs(p.Actual - p.Predicted)), 3),
                AggregateRmse = Math.Round(Math.Sqrt(pool.Average(p =>
                    (p.Actual - p.Predicted) * (p.Actual - p.Predicted))), 3),
                AggregateMapePercent = Math.Round(Mape(pool), 3),
                Series = seriesOutputs
            };

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <summary>
    /// Метод считает MAPE в процентах, исключая точки с нулевым фактом.
    /// </summary>
    /// <param name="pairs">Пары факт/прогноз.</param>
    /// <returns>MAPE в процентах.</returns>
    private static double Mape(IEnumerable<(int Actual, float Predicted)> pairs)
    {
        List<double> percentages = pairs
            .Where(p => p.Actual > 0)
            .Select(p => Math.Abs((double)p.Actual - p.Predicted) / p.Actual * 100)
            .ToList();

        double result = percentages.Count == 0 ? 0 : percentages.Average();

        return result;
    }
}
