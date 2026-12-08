using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Domain.Enums;

namespace ProcurementManagementWeb.Application.Interfaces.Repositories;

/// <summary>
/// Интерфейс репозитория заявок на закупку.
/// </summary>
public interface IPurchaseRequestRepository
{
    /// <summary>
    /// Метод получает заявки отдела c связанными позициями.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="statusEnum">Статус заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список заявок на закупку.</returns>
    Task<IReadOnlyList<PurchaseRequestEntity>> GetPurchaseRequestsAsync(int departmentId,
        PurchaseRequestStatusEnum? statusEnum = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает заявку по Id с связанными позициями.
    /// </summary>
    /// <param name="requestId">Id заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные заявки.</returns>
    Task<PurchaseRequestEntity?> GetPurchaseRequestByIdAsync(int requestId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает заявку.
    /// </summary>
    /// <param name="request">Данные заявки.</param>
    /// <param name="items">Позиции, связанные с заявкой.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CreatePurchaseRequestAsync(PurchaseRequestEntity request, IEnumerable<PurchaseRequestItemEntity> items,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод принимает решение по заявке.
    /// </summary>
    /// <param name="requestId">Id заявки.</param>
    /// <param name="managerId">Id менеджера, принимающего решение.</param>
    /// <param name="decisionStatus">Статус решения: Approved или Rejected.</param>
    /// <param name="decisionComment">Комментарий при отклонении.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task DecidePurchaseRequestAsync(int requestId, int managerId, PurchaseRequestStatusEnum decisionStatus,
        string? decisionComment, CancellationToken cancellationToken = default);
}