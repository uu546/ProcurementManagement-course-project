using ProcurementManagementWeb.Application.Models.Ml;
using ProcurementManagementWeb.Infrastructure.Ml;

namespace ProcurementManagementWeb.Infrastructure.Helpers;

/// <summary>
/// Класс помощник работы алгоритма Хольта-Уинтерса.
/// </summary>
public static class HoltWintersAlgorithmHelper
{
    /// <summary>
    /// Метод валидирует ряд, упорядочивает его и проверяет непрерывность месяцев.
    /// </summary>
    /// <param name="points">Точки ряда.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Значения ряда по возрастанию времени.</returns>
    public static double[] PrepareSeries(IReadOnlyList<PurchaseHistoryPoint> points,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(points);

        if (!points.Any())
        {
            throw new InvalidOperationException("Ошибка при построении прогноза: ряд не содержит наблюдений.");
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
    public static HoltWintersState Fit(double[] series, HoltWintersOptions options,
        CancellationToken cancellationToken)
    {
        int seasonLength = options.SeasonLength;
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

        double alpha = options.Alpha;
        double beta = options.Beta;
        double gamma = options.Gamma;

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
    public static int[] Forecast(HoltWintersState state, HoltWintersOptions options, int seriesLength,
        int horizon = 1)
    {
        int seasonLength = options.SeasonLength;
        int[] result = new int[horizon];

        for (int h = 1; h <= horizon; h++)
        {
            int phase = (seriesLength + h - 1) % seasonLength;
            int value = (int)Math.Round(state.Level + h * state.Trend + state.Seasonal[phase],
                MidpointRounding.AwayFromZero);

            result[h - 1] = Math.Max(0, value);
        }

        return result;
    }
}