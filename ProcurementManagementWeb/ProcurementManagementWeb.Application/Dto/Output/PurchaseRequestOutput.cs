namespace ProcurementManagementWeb.Application.Dto.Output;

/// <summary>
/// Класс выходной модели заявки на закупку.
/// </summary>
public class PurchaseRequestOutput
{
    /// <summary>
    /// Id заявки.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Id отдела создателя.
    /// </summary>
    public int CreatorDepartmentId { get; set; }

    /// <summary>
    /// Наименование отдела создателя.
    /// </summary>
    public required string DepartmentName { get; set; }

    /// <summary>
    /// Id пользователя-создателя.
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// ФИО пользователя-создателя.
    /// </summary>
    public required string CreatorFullName { get; set; }

    /// <summary>
    /// Статус согласования
    /// </summary>
    public required string Status { get; set; }

    /// <summary>
    /// Дата и время создания (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Id менеджера, принявшего решение.
    /// </summary>
    public int? DecidedBy { get; set; }

    //TODO: Адаптировать
    /// <summary>
    /// ФИО менеджера.
    /// </summary>
    //public string? DecideFullName { get; set; }

    /// <summary>
    /// Дата и время решения (UTC).
    /// </summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>
    /// Комментарий менеджера при отклонении.
    /// </summary>
    public string? DecisionComment { get; set; }

    /// <summary>
    /// Позиции заявки.
    /// </summary>
    public IReadOnlyList<PurchaseRequestItemOutput> Items { get; set; } = [];

    /// <summary>
    /// Итоговая сумма заявки.
    /// </summary>
    public decimal TotalAmount { get; set; }
}
