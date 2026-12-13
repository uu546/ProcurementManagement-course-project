namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Результат бэктеста SSA по всем рядам истории.
/// </summary>
public class BacktestOutput
{
    /// <summary>
    /// Использованное окно SSA.
    /// </summary>
    public int WindowSize { get; set; }

    /// <summary>
    /// Использованная длина буфера ряда.
    /// </summary>
    public int SeriesLength { get; set; }

    /// <summary>
    /// Число точек holdout.
    /// </summary>
    public int Holdout { get; set; }

    /// <summary>
    /// Число оценённых рядов.
    /// </summary>
    public int EvaluatedSeries { get; set; }

    /// <summary>
    /// Число пропущенных рядов (короче, чем holdout + seriesLength).
    /// </summary>
    public int SkippedSeries { get; set; }

    /// <summary>
    /// Агрегатный MAE по всем точкам всех рядов.
    /// </summary>
    public double AggregateMae { get; set; }

    /// <summary>
    /// Агрегатный RMSE.
    /// </summary>
    public double AggregateRmse { get; set; }

    /// <summary>
    /// Агрегатный MAPE (проценты).
    /// </summary>
    public double AggregateMapePercent { get; set; }

    /// <summary>
    /// Метрики по рядам.
    /// </summary>
    public IReadOnlyList<BacktestSeriesOutput> Series { get; set; } = [];
}
