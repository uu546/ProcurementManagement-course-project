using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Infrastructure.Data;

namespace ProcurementManagementWeb.Infrastructure.Repositories;

/// <summary>
/// Класс реализует методы репозитория отделов.
/// </summary>
public class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="db">Контекст БД.</param>
    public DepartmentRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<DepartmentEntity>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default)
    {
        List<DepartmentEntity> result = await _db.Departments
            .AsNoTracking()
            .OrderBy(e => e.Name)
            .ToListAsync(cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<DepartmentEntity?> GetDepartmentByIdAsync(int departmentId,
        CancellationToken cancellationToken = default)
    {
        DepartmentEntity? result = await _db.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == departmentId, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<DepartmentEntity?> GetDepartmentByCodeAsync(string code,
        CancellationToken cancellationToken = default)
    {
        DepartmentEntity? result = await _db.Departments
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Code == code, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<bool> CheckDepartmentExistsByCodeAsync(string code,
        CancellationToken cancellationToken = default)
    {
        bool result = await _db.Departments
            .AsNoTracking()
            .AnyAsync(d => d.Code == code, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task CreateDepartmentAsync(DepartmentEntity entity, CancellationToken cancellationToken = default)
    {
        await _db.Departments.AddAsync(entity, cancellationToken);

        await _db.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateDepartmentAsync(DepartmentEntity entity, CancellationToken cancellationToken = default)
    {
        int affected = await _db.Departments
            .Where(d => d.Id == entity.Id)
              .ExecuteUpdateAsync(set => set
              .SetProperty(p => p.Name, entity.Name),
              cancellationToken);

        if (affected <= 0)
        {
            throw new KeyNotFoundException($"Ошибка при обновлении отдела: " +
                                           $"отдел не найден. DepartmentId: {entity.Id}.");
        }
    }

    /// <inheritdoc />
    public async Task DeleteDepartmentAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        int deletedDepartment = await _db.Departments
           .Where(p => p.Id == departmentId)
           .ExecuteDeleteAsync(cancellationToken);

        if (deletedDepartment <= 0)
        {
            throw new KeyNotFoundException($"Ошибка при удалении отдела: " +
                                           $"отдел не найден. DepartmentId: {departmentId}.");
        }
    }
}