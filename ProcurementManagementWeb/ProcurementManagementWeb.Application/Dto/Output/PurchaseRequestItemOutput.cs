namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Класс выходной модели позиции заявки.
/// </summary>
public class PurchaseRequestItemOutput
{
    /// <summary>
    /// Id позиции.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Id товара.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Код товара.
    /// </summary>
    public required string ProductCode { get; set; }

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public required string ProductName { get; set; }

    /// <summary>
    /// Количество товара.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Цена единицы товара на момент создания заявки.
    /// </summary>
    public decimal ProductUnitPrice { get; set; }

    /// <summary>
    /// Сумма позиций.
    /// </summary>
    public decimal TotalPrice { get; set; }
}