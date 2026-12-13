namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Метрики бэктеста одного ряда.
/// </summary>
public class BacktestSeriesOutput
{
    /// <summary>
    /// Код отдела.
    /// </summary>
    public string DepartmentCode { get; set; } = null!;

    /// <summary>
    /// Код товара.
    /// </summary>
    public string ProductCode { get; set; } = null!;

    /// <summary>
    /// Число обучающих точек.
    /// </summary>
    public int TrainObservations { get; set; }

    /// <summary>
    /// Средняя абсолютная ошибка.
    /// </summary>
    public double Mae { get; set; }

    /// <summary>
    /// Корень из средней квадратичной ошибки.
    /// </summary>
    public double Rmse { get; set; }

    /// <summary>
    /// Средняя абсолютная процентная ошибка (точки с Actual = 0 исключаются).
    /// </summary>
    public double MapePercent { get; set; }

    /// <summary>
    /// Точки факт/прогноз.
    /// </summary>
    public IReadOnlyList<BacktestPointOutput> Points { get; set; } = [];
}
