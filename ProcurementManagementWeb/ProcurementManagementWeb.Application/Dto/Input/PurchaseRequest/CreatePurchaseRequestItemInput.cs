namespace ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;

/// <summary>
/// Класс входной модели позиции заявки.
/// </summary>
public class CreatePurchaseRequestItemInput
{
    /// <summary>
    /// Id товара каталога.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Количество товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена единицы товара на момент создания заявки.
    /// </summary>
    public decimal ProductUnitPrice { get; set; }
}
