namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Класс выходной модели товара.
/// </summary>
public class ProductOutput
{
    /// <summary>
    /// Id товара.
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
