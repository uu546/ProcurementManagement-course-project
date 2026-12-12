using ProcurementManagementWeb.Application.Dto.Input.Approval;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса согласования заявок.
/// </summary>
public interface IApprovalService
{
    /// <summary>
    /// Метод согласовывает заявку на покупку.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task ApprovePurchaseRequestAsync(int purchaseRequestId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод отклоняет заявку с обязательным комментарием.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="input">Данные отклонения.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task RejectPurchaseRequestAsync(int purchaseRequestId, RejectPurchaseRequestInput input,
        CancellationToken cancellationToken = default);
}
