namespace ProcurementManagementWeb.Application.Models.Ml;

/// <summary>
/// Временной ряд истории закупок пары отдел–товар.
/// </summary>
/// <param name="DepartmentCode">Код отдела.</param>
/// <param name="ProductCode">Код товара.</param>
/// <param name="Points">Точки ряда, упорядоченные по году и месяцу.</param>
public sealed record PurchaseHistorySeries(
    string DepartmentCode,
    string ProductCode,
    IReadOnlyList<PurchaseHistoryPoint> Points);
