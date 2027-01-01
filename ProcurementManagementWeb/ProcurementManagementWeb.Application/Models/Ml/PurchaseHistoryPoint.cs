namespace ProcurementManagementWeb.Application.Models.Ml;

/// <summary>
/// Точка истории закупок за месяц.
/// </summary>
/// <param name="Year">Год.</param>
/// <param name="Month">Месяц (1–12).</param>
/// <param name="Quantity">Количество закупок.</param>
public sealed class PurchaseHistoryPoint
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Quantity { get; set; }
}