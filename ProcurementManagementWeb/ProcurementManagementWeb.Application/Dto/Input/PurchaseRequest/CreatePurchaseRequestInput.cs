namespace ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;

/// <summary>
/// Класс входной модели создания заявки на закупку.
/// </summary>
public class CreatePurchaseRequestInput
{
    /// <summary>
    /// Позиции заявки.
    /// </summary>
    public List<CreatePurchaseRequestItemInput> Items { get; set; } = [];
}
