using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Dto.Input.Approval;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Domain.Enums;

namespace ProcurementManagementWeb.Application.Services;

/// <summary>
/// Класс реализует методы сервиса согласования заявок.
/// </summary>
public class ApprovalService : IApprovalService
{
    private readonly IPurchaseRequestRepository _purchaseRequestRepository;
    private readonly ICurrentUserContext _currentUser;
    private readonly IValidator<RejectPurchaseRequestInput> _rejectValidator;
    private readonly ILogger<ApprovalService> _logger;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="purchaseRequestRepository">Репозиторий заявок.</param>
    /// <param name="currentUser">Контекст текущего пользователя.</param>
    /// <param name="mapper">Маппер.</param>
    /// <param name="rejectValidator">Валидатор отклонения.</param>
    /// <param name="logger">Логгер.</param>
    public ApprovalService(
        IPurchaseRequestRepository purchaseRequestRepository,
        ICurrentUserContext currentUser,
        IMapper mapper,
        IValidator<RejectPurchaseRequestInput> rejectValidator,
        ILogger<ApprovalService> logger)
    {
        _purchaseRequestRepository = purchaseRequestRepository;
        _currentUser = currentUser;
        _rejectValidator = rejectValidator;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task ApprovePurchaseRequestAsync(int purchaseRequestId, CancellationToken cancellationToken = default)
    {
        try
        {
            CheckManagerRole();

            int purchaseRequestDepartmentId = await _purchaseRequestRepository.GetDepartmentIdByPurchaseRequestAsync(
               purchaseRequestId, cancellationToken);

            if (purchaseRequestDepartmentId != _currentUser.DepartmentId)
            {
                throw new UnauthorizedAccessException("Ошибка доступа: " +
                        $"заявка другого отдела. PurchaseRequestId: {purchaseRequestId}.");
            }

            await _purchaseRequestRepository.DecidePurchaseRequestAsync(purchaseRequestId, _currentUser.UserId,
                PurchaseRequestStatusEnum.Approved, null, cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    /// <inheritdoc />
    public async Task RejectPurchaseRequestAsync(int purchaseRequestId, RejectPurchaseRequestInput input,
        CancellationToken cancellationToken = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(input);

            CheckManagerRole();

            ValidationResult validationResult = await _rejectValidator.ValidateAsync(input, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new InvalidOperationException("Ошибка при отклонении заявки: " +
                    string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
            }

            int purchaseRequestDepartmentId = await _purchaseRequestRepository.GetDepartmentIdByPurchaseRequestAsync(
                purchaseRequestId, cancellationToken);

            if (purchaseRequestDepartmentId != _currentUser.DepartmentId)
            {
                throw new UnauthorizedAccessException("Ошибка доступа: " +
                        $"заявка другого отдела. PurchaseRequestId: {purchaseRequestId}.");
            }

            await _purchaseRequestRepository.DecidePurchaseRequestAsync(purchaseRequestId, _currentUser.UserId,
                PurchaseRequestStatusEnum.Rejected, input.Comment.Trim(), cancellationToken);
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }

    //TODO: в отдельный сервис инкапсулировать
    /// <summary>
    /// Метод проверяет, что текущий пользователь — менеджер отдела.
    /// </summary>
    private void CheckManagerRole()
    {
        if (!_currentUser.CheckRole(AppRoles.DepartmentManager))
        {
            throw new UnauthorizedAccessException("Ошибка доступа: " +
                "согласование доступно только менеджерам отделов.");
        }
    }
}

