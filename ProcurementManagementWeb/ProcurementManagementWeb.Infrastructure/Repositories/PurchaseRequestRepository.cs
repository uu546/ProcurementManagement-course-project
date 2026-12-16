using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Domain.Enums;
using ProcurementManagementWeb.Infrastructure.Data;
using System.Data;

namespace ProcurementManagementWeb.Infrastructure.Repositories;

/// <summary>
/// Класс реализует методы репозитория заявок на закупку.
/// </summary>
public class PurchaseRequestRepository : IPurchaseRequestRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="db">Контекст БД.</param>
    public PurchaseRequestRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PurchaseRequestEntity>> GetPurchaseRequestsByDepartmentAsync(int departmentId,
        PurchaseRequestStatusEnum? statusEnum = null, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseRequestEntity> query = _db.PurchaseRequests
            .AsNoTracking()
            .Where(e => e.CreatorDepartmentId == departmentId)
             .Include(p => p.PurchaseRequestItemEntities)
                .ThenInclude(p => p.ProductEntity)
            .Include(p => p.DepartmentEntity);

        if (statusEnum.HasValue)
        {
            query = query.Where(e => e.Status == statusEnum.Value);
        }

        List<PurchaseRequestEntity> result = await query
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequestEntity?> GetPurchaseRequestByIdAsync(int requestId,
        CancellationToken cancellationToken = default)
    {
        PurchaseRequestEntity? result = await _db.PurchaseRequests
            .AsNoTracking()
            .Include(p => p.PurchaseRequestItemEntities)
                .ThenInclude(p => p.ProductEntity)
            .Include(p => p.DepartmentEntity)
            .FirstOrDefaultAsync(r => r.Id == requestId, cancellationToken);

        return result;
    }

    /// <inheritdoc />
    public async Task<int> GetDepartmentIdByPurchaseRequestAsync(int requestId,
        CancellationToken cancellationToken = default)
    {
        PurchaseRequestEntity? entity = await _db.PurchaseRequests
            .AsNoTracking()
           .FirstOrDefaultAsync(p => p.Id == requestId, cancellationToken);

        if (entity is null)
        {
            throw new KeyNotFoundException("Ошибка при получении заявки на закупку: " +
                                           $"заявка не найдена. PurchaseRequestId: {requestId}.");
        }

        int result = entity.CreatorDepartmentId;

        return result;
    }

    /// <inheritdoc />
    public async Task CreatePurchaseRequestAsync(PurchaseRequestEntity request,
    IEnumerable<PurchaseRequestItemEntity> items, CancellationToken cancellationToken = default)
    {
        await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(
            IsolationLevel.ReadCommitted, cancellationToken);

        try
        {
            await _db.PurchaseRequests.AddAsync(request, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);

            List<PurchaseRequestItemEntity> requestItems = items.ToList();

            foreach (PurchaseRequestItemEntity item in requestItems)
            {
                item.PurchaseRequestId = request.Id;
            }

            await _db.PurchaseRequestItems.AddRangeAsync(requestItems, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        catch
        {
            await transaction.RollbackAsync(cancellationToken);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task DecidePurchaseRequestAsync(int requestId, int managerId, string managerFullName,
        PurchaseRequestStatusEnum decisionStatus, string? decisionComment,
        CancellationToken cancellationToken = default)
    {
        if (decisionStatus is not (PurchaseRequestStatusEnum.Approved or PurchaseRequestStatusEnum.Rejected))
        {
            throw new InvalidOperationException("Решением может быть только Approved или Rejected.");
        }

        await using IDbContextTransaction transaction = await _db.Database.BeginTransactionAsync(
           IsolationLevel.RepeatableRead, cancellationToken);

        try
        {
            PurchaseRequestEntity? result = await _db.PurchaseRequests
                .FirstOrDefaultAsync(e => e.Id == requestId, cancellationToken);

            if (result is null)
            {
                throw new KeyNotFoundException("Ошибка при получении заявки на закупку: " +
                                               $"заявка не найдена. PurchaseRequestId: {requestId}.");
            }

            if (result.Status != PurchaseRequestStatusEnum.PendingApproval)
            {
                throw new InvalidOperationException("Заявка уже рассмотрена: повторное решение невозможно.");
            }

            result.Status = decisionStatus;
            result.DecidedBy = managerId;
            result.DecidedFullName = managerFullName;
            result.DecidedAt = DateTime.UtcNow;
            result.DecisionComment = decisionStatus == PurchaseRequestStatusEnum.Rejected
                ? decisionComment
                : null;

            await _db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        catch
        {
            await transaction.RollbackAsync(cancellationToken);

            throw;
        }
    }
}