namespace ProcurementManagementWeb.Domain.Interfaces;

/// <summary>
/// Интерфейс политики автоматической маршрутизации.
/// </summary>
public interface IApprovalRoutingPolicy
{
    /// <summary>
    /// Метод проверяет есть ли в отделе менджер.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Признак наличия менеджера.</returns>
    Task<bool> HasApproversAsync(int departmentId, CancellationToken cancellationToken = default);
}