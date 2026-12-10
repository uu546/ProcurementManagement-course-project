using ProcurementManagementWeb.Application.Dto.Input.Department;
using ProcurementManagementWeb.Application.Dto.Output;

namespace ProcurementManagementWeb.Application.Interfaces.Services;

/// <summary>
/// Интерфейс сервиса отделов.
/// </summary>
public interface IDepartmentService
{
    /// <summary>
    /// Метод получает список отделов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список отделов.</returns>
    Task<IReadOnlyList<DepartmentOutput>> GetDepartmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает отдел по Id.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные отдела.</returns>
    Task<DepartmentOutput> GetDepartmentByIdAsync(int departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает отдел.
    /// </summary>
    /// <param name="input">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns></returns>
    Task CreateDepartmentAsync(CreateDepartmentInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод обновляет отдел.
    /// </summary>
    /// <param name="input">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateDepartmentAsync(UpdateDepartmentInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод удаляет отдел.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
}