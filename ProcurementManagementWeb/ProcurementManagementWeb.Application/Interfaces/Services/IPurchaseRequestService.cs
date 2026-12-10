using ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;
using ProcurementManagementWeb.Application.Dto.Output;
using ProcurementManagementWeb.Domain.Enums;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса заявок на закупку.
/// </summary>
public interface IPurchaseRequestService
{
    /// <summary>
    /// Метод получает список заявок своего отдела.
    /// </summary>
    /// <param name="statusEnum">Статус для фильтрации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список заявок.</returns>
    Task<IReadOnlyList<PurchaseRequestOutput>> GetPurchaseRequestsByDepartmentAsync(
        PurchaseRequestStatusEnum? statusEnum = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает заявку по Id.
    /// </summary>
    /// <param name="purchaseRequestId">Id заявки.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные заявки.</returns>
    Task<PurchaseRequestOutput> GetPurchaseRequestByIdAsync(int purchaseRequestId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает заявку (для сотрудников).
    /// </summary>
    /// <param name="input">Входная модель.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task CreatePurchaseRequestByEmployeeAsync(CreatePurchaseRequestInput input,
        CancellationToken cancellationToken = default);
}
