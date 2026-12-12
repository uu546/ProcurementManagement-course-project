using Microsoft.EntityFrameworkCore;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Domain.Interfaces;
using ProcurementManagementWeb.Infrastructure.Data;

namespace ProcurementManagementWeb.Infrastructure.Services;

/// <summary>
/// Политика автоматической маршрутизации: согласующие — менеджеры отдела создателя заявки.
/// </summary>
public class ApprovalRoutingPolicy : IApprovalRoutingPolicy
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="db">Контекст БД.</param>
    public ApprovalRoutingPolicy(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<bool> HasApproversAsync(int departmentId, CancellationToken cancellationToken = default)
    {
        //var query =
        //    from user in _db.Users
        //    join userRole in _db.UserRoles on user.Id equals userRole.UserId
        //    join role in _db.Roles on userRole.RoleId equals role.Id
        //    where user.DepartmentId == departmentId && role.Name == AppRoles.DepartmentManager
        //    select user.Id;

        bool result = await _db.Users
            .Where(u => u.DepartmentId == departmentId)
            .AnyAsync(u => _db.UserRoles.Any(ur => ur.UserId == u.Id &&
                _db.Roles.Any(r => r.Id == ur.RoleId &&
                  r.Name == AppRoles.DepartmentManager)), cancellationToken);

        return result;
    }
}
