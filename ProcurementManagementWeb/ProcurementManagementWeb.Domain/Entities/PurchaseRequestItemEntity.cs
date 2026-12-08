namespace ProcurementManagementWeb.Domain.Entities;

/// <summary>
/// Класс позиции заявки на закупку сопоставляется с таблицей procurement.PurchaseRequestItems.
/// </summary>
public class PurchaseRequestItemEntity
{
    /// <summary>
    /// PK.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// FK на заявку.
    /// </summary>
    public int PurchaseRequestId { get; set; }

    /// <summary>
    /// FK на товар.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Количество товара в заявке.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена единицы товара на момент создания заявки.
    /// </summary>
    public decimal ProductUnitPrice { get; set; }

    /// <summary>
    /// Навигационное свойство на товар.
    /// </summary>
    public ProductEntity? ProductEntity { get; set; }

    /// <summary>
    /// Навигационное свойство на заявку.
    /// </summary>
    public PurchaseRequestEntity? PurchaseRequestEntity { get; set; }
}