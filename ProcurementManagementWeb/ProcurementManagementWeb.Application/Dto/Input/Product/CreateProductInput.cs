namespace ProcurementManagementWeb.Application.Dto.Input.Product;

/// <summary>
/// Класс входной модели создания товара.
/// </summary>
public class CreateProductInput
{
    /// <summary>
    /// Номер товара. Неизменяемый, по нему связывается история закупок для ML.
    /// </summary>
    public required string Code { get; set; }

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