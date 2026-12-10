namespace ProcurementManagementWeb.Application.Dto.Input.Product;

/// <summary>
/// Класс входной модели редактирования товара.
/// </summary>
public class UpdateProductInput
{
    /// <summary>
    /// Id товара.
    /// </summary>
    public int ProductId { get; set; }
  
    /// <summary>
    /// Наименование товара.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Текущая цена товара.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Относительный URL изображения товара. Null, если изображения нет.
    /// </summary>
    public string? ImageUrl { get; set; }
}
