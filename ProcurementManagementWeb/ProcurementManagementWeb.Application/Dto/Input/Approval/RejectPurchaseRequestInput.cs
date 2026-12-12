namespace ProcurementManagementWeb.Application.Dto.Input.Approval;

/// <summary>
/// Входная модель отклонения заявки.
/// </summary>
public class RejectPurchaseRequestInput
{
    /// <summary>
    /// Комментарий менеджера.
    /// </summary>
    public required string Comment { get; set; }
}
