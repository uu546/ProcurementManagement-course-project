using ProcurementManagementWeb.Domain.Enums;

namespace ProcurementManagementWeb.Domain.Entities;

/// <summary>
/// Класс заявки на закупку сопоставляется с таблицей procurement.PurchaseRequests.
/// </summary>
public class PurchaseRequestEntity
{
    /// <summary>
    /// PK.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// FK на отдел создателя заявки. Определяет маршрут согласования.
    /// </summary>
    public int CreatorDepartmentId { get; set; }

    /// <summary>
    /// FK на пользователя-создателя (AspNetUsers).
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// ФИО пользователя-создателя.
    /// </summary>
    public string CreatorFullName { get; set; } = null!;

    /// <summary>
    /// Статус согласования заявки.
    /// </summary>
    public PurchaseRequestStatusEnum Status { get; set; }

    /// <summary>
    /// Дата и время создания заявки.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// FK на менеджера, принявшего решение. Null, пока заявка не рассмотрена.
    /// </summary>
    public int? DecidedBy { get; set; }

    /// <summary>
    /// ФИО менеджера, принявшего решение.
    /// </summary>
    public string? DecidedFullName { get; set; }

    /// <summary>
    /// Дата и время решения по заявке.
    /// </summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>
    /// Комментарий менеджера при отклонении. Null при согласовании.
    /// </summary>
    public string? DecisionComment { get; set; }

    /// <summary>
    /// Навигационное свойство на отдел.
    /// </summary>
    public DepartmentEntity? DepartmentEntity { get; set; }
    
    /// <summary>
    /// Список товаров входящие в заявку.
    /// </summary>
    public List<PurchaseRequestItemEntity> PurchaseRequestItemEntities { get; set; } = [];
}