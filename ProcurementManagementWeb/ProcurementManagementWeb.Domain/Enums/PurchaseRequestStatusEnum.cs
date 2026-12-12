namespace ProcurementManagementWeb.Domain.Enums;

/// <summary>
/// Перечисление статусов согласования заявки на покупку.
/// </summary>
public enum PurchaseRequestStatusEnum
{
    /// <summary>
    /// Неизвестный статус.
    /// </summary>
    //Undefined = 0,

    /// <summary>
    /// Статус созданной заявки.
    /// </summary>
    PendingApproval = 1,

    /// <summary>
    /// Статус согласованной заявки.
    /// </summary>
    Approved = 2,

    /// <summary>
    /// Статус отклоненой заявки.
    /// </summary>
    Rejected = 3
}