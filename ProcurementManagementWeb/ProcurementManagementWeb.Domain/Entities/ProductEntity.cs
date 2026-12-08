namespace ProcurementManagementWeb.Domain.Entities;

/// <summary>
/// Класс товара сопоставляется с таблицей catalog.Products.
/// </summary>
public class ProductEntity
{
    /// <summary>
    /// PK.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер товара. Неизменяемый, по нему связывается история закупок для ML.
    /// </summary>
    public string Code { get; set; } = null!;

    /// <summary>
    /// Наименование товара.
    /// </summary>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Текущая цена товара.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Относительный URL изображения товара. Null, если изображения нет.
    /// </summary>
    public string? ImageUrl { get; set; }
}