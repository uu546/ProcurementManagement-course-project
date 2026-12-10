using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Application.Interfaces.Repositories;

/// <summary>
/// Интерфейс репозитория отделов.
/// </summary>
public interface IDepartmentRepository
{
    /// <summary>
    /// Метод получает список отделов.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Список отделов.</returns>
    Task<IReadOnlyList<DepartmentEntity>> GetDepartmentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает отдел по Id.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные отдела.</returns>
    Task<DepartmentEntity?> GetDepartmentByIdAsync(int departmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод получает отдел по коду.
    /// </summary>
    /// <param name="code">Код отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные отдела.</returns>
    Task<DepartmentEntity?> GetDepartmentByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод проверяет существование отдела по коду отдела..
    /// </summary>
    /// <param name="code">Код отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Признак проверки.</returns>
    Task<bool> CheckDepartmentExistsByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод создает отдел.
    /// </summary>
    /// <param name="entity">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns></returns>
    Task CreateDepartmentAsync(DepartmentEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод обновляет отдел.
    /// </summary>
    /// <param name="entity">Данные отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task UpdateDepartmentAsync(DepartmentEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод удаляет отдел.
    /// </summary>
    /// <param name="departmentId">Id отдела.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
}