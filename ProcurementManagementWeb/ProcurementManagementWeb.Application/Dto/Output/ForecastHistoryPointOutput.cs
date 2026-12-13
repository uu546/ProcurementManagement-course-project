namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Выходная модель точки истории закупок.
/// </summary>
public class ForecastHistoryPointOutput
{
    /// <summary>
    /// Год.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Месяц (1–12).
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// Количество закупок.
    /// </summary>
    public int Quantity { get; set; }
}
