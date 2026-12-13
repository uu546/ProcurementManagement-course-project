namespace ProcurementManagementWeb.Application.Models.Ml;

/// <summary>
/// Точка истории закупок за месяц.
/// </summary>
/// <param name="Year">Год.</param>
/// <param name="Month">Месяц (1–12).</param>
/// <param name="Quantity">Количество закупок.</param>
public sealed record PurchaseHistoryPoint(int Year, int Month, int Quantity);
