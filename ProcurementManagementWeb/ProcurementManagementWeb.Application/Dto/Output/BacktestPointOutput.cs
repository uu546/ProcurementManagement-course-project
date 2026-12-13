namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Точка бэктеста: факт против прогноза.
/// </summary>
public class BacktestPointOutput
{
    /// <summary>
    /// Год.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Месяц.
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// Фактическое количество.
    /// </summary>
    public int Actual { get; set; }

    /// <summary>
    /// Прогнозное количество (float, округление до 2 знаков).
    /// </summary>
    public float Predicted { get; set; }

    /// <summary>
    /// Абсолютная ошибка.
    /// </summary>
    public float AbsoluteError { get; set; }
}
