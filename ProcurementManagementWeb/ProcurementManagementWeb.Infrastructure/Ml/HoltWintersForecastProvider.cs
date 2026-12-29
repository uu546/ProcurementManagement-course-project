using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Models.Ml;

namespace ProcurementManagementWeb.Infrastructure.Ml;

/// <summary>
/// Класс реализует прогноз методом Хольта-Уинтерса (аддитивная сезонность).
/// </summary>
public sealed class HoltWintersForecastProvider : IForecastProvider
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
    public Task<IReadOnlyList<double>> PredictAsync(IReadOnlyList<PurchaseHistoryPoint> points, int horizon,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            if (horizon < 1)
            {
                throw new InvalidOperationException("Ошибка при построении прогноза: " +
                                                    $"горизонт должен быть не меньше 1-го месяца. Horizon: {horizon}.");
            }

            double[] series = PrepareSeries(points, cancellationToken);

            HoltWintersState state = Fit(series, cancellationToken);

            IReadOnlyList<double> result = Forecast(state, series.Length, horizon);

            return Task.FromResult(result);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при расчете прогноза методом Хольта–Уинтерса.");

            throw;
        }
    }

    /// <summary>
    /// Метод валидирует ряд, упорядочивает его и проверяет непрерывность месяцев.
    /// </summary>
    /// <param name="points">Точки ряда.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Значения ряда по возрастанию времени.</returns>
    private double[] PrepareSeries(IReadOnlyList<PurchaseHistoryPoint> points, CancellationToken cancellationToken)
    {
        if (points is null || points.Count < MinimumObservations)
        {
            throw new InvalidOperationException(
                "Ошибка при построении прогноза: " +
                $"недостаточно исторических данных. Observations: {points?.Count ?? 0}. " +
                $"Required: {MinimumObservations}.");
        }

        List<PurchaseHistoryPoint> ordered = points
            .OrderBy(p => p.Year)
            .ThenBy(p => p.Month)
            .ToList();

        for (int i = 0; i < ordered.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            PurchaseHistoryPoint point = ordered[i];

            if (point.Month is < 1 or > 12 || point.Quantity < 0)
            {
                throw new InvalidOperationException("Ошибка при построении прогноза: " +
                                                    $"некорректная точка ряда. Year: {point.Year}. " +
                                                    $"Month: {point.Month}. Quantity: {point.Quantity}.");
            }

            if (i is 0) continue;

            int previous = ordered[i - 1].Year * 12 + ordered[i - 1].Month - 1;
            int current = point.Year * 12 + point.Month - 1;

            if (current != previous + 1)
            {
                throw new InvalidOperationException("Ошибка при построении прогноза: " +
                                                    $"ряд должен быть непрерывным по месяцам. " +
                                                    $"Разрыв между {ordered[i - 1].Year}-{ordered[i - 1].Month:D2} " +
                                                    $"и {point.Year}-{point.Month:D2}.");
            }
        }

        double[] result = ordered.Select(p => (double)p.Quantity).ToArray();

        return result;
    }

    /// <summary>
    /// Метод обучает модель: инициализация уровня, тренда и сезонных индексов, затем рекурсии сглаживания.
    /// </summary>
    /// <param name="series">Значения ряда.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Состояние обученной модели.</returns>
    private HoltWintersState Fit(double[] series, CancellationToken cancellationToken)
    {
        int seasonLength = _options.SeasonLength;
        int fullSeasons = series.Length / seasonLength;

        // Уровень: среднее первого сезона.
        double level = series.Take(seasonLength).Average();

        // Тренд: средняя помесячная разность между первым и вторым сезоном.
        double trend = 0;

        for (int i = 0; i < seasonLength; i++)
        {
            trend += (series[seasonLength + i] - series[i]) / seasonLength;
        }

        trend /= seasonLength;

        // Сезонные индексы: средние отклонения от среднего сезона по всем полным сезонам.
        double[] seasonal = new double[seasonLength];

        for (int season = 0; season < fullSeasons; season++)
        {
            double seasonMean = series.Skip(season * seasonLength).Take(seasonLength).Average();

            for (int i = 0; i < seasonLength; i++)
            {
                seasonal[i] += series[season * seasonLength + i] - seasonMean;
            }
        }

        for (int i = 0; i < seasonLength; i++)
        {
            seasonal[i] /= fullSeasons;
        }

        // Нормировка: сумма сезонных индексов аддитивной модели равна нулю.
        double shift = seasonal.Average();

        for (int i = 0; i < seasonLength; i++)
        {
            seasonal[i] -= shift;
        }

        double alpha = _options.Alpha;
        double beta = _options.Beta;
        double gamma = _options.Gamma;

        for (int t = 0; t < series.Length; t++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int phase = t % seasonLength;
            double previousLevel = level;
            double previousSeasonal = seasonal[phase];

            level = alpha * (series[t] - previousSeasonal) + (1 - alpha) * (level + trend);
            trend = beta * (level - previousLevel) + (1 - beta) * trend;
            seasonal[phase] = gamma * (series[t] - level) + (1 - gamma) * previousSeasonal;
        }

        HoltWintersState result = new HoltWintersState
        {
            Level = level,
            Trend = trend,
            Seasonal = seasonal,
        };

        return result;
    }

    /// <summary>
    /// Метод строит прогноз на заданный горизонт по обученному состоянию.
    /// </summary>
    /// <param name="state">Состояние модели.</param>
    /// <param name="seriesLength">Число наблюдений ряда.</param>
    /// <param name="horizon">Горизонт прогноза в месяцах.</param>
    /// <returns>Неотрицательные прогнозные значения.</returns>
    private double[] Forecast(HoltWintersState state, int seriesLength, int horizon)
    {
        int seasonLength = _options.SeasonLength;
        double[] result = new double[horizon];

        for (int h = 1; h <= horizon; h++)
        {
            int phase = (seriesLength + h - 1) % seasonLength;
            double value = state.Level + h * state.Trend + state.Seasonal[phase];

            // Количество закупок не может быть отрицательным.
            result[h - 1] = Math.Max(0, value);
        }

        return result;
    }

    /// <summary>
    /// Состояние обученной модели Хольта–Уинтерса.
    /// </summary>
    /// <param name="Level">Уровень ряда.</param>
    /// <param name="Trend">Тренд за месяц.</param>
    /// <param name="Seasonal">Сезонные индексы по фазам периода.</param>
    private sealed class HoltWintersState
    {
        public double Level { get; set; }
        public double Trend { get; set; }
        public double[] Seasonal { get; set; }
    }
}