namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Выходная модель прогноза потребностей в закупках.
/// </summary>
public class ForecastOutput
{
    /// <summary>
    /// Код отдела (из claims текущего пользователя).
    /// </summary>
    public string DepartmentCode { get; set; } = null!;

    /// <summary>
    /// Наименование отдела.
    /// </summary>
    public string DepartmentName { get; set; } = null!;

    /// <summary>
    /// Id товара.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Код товара.
    /// </summary>
    public string ProductCode { get; set; } = null!;

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string ProductName { get; set; } = null!;

    /// <summary>
    /// Текущая цена товара из каталога.
    /// </summary>
    public decimal CurrentPrice { get; set; }

    /// <summary>
    /// Год прогнозного месяца.
    /// </summary>
    public int ForecastYear { get; set; }

    /// <summary>
    /// Прогнозный месяц (1–12).
    /// </summary>
    public int ForecastMonth { get; set; }

    /// <summary>
    /// Прогнозное количество закупок (округлённое).
    /// </summary>
    public int ForecastQuantity { get; set; }

    /// <summary>
    /// Ориентировочная стоимость = прогнозное количество * текущая цена.
    /// </summary>
    public decimal EstimatedCost { get; set; }

    /// <summary>
    /// История закупок по месяцам.
    /// </summary>
    public IReadOnlyList<ForecastHistoryPointOutput> History { get; set; } = [];
}
