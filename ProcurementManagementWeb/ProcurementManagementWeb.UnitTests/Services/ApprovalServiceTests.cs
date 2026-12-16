using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProcurementManagementWeb.Application.Dto.Input.Approval;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Services;
using ProcurementManagementWeb.Application.Validators;
using ProcurementManagementWeb.Domain.Enums;
using ProcurementManagementWeb.UnitTests.Helpers;

namespace ProcurementManagementWeb.UnitTests.Services;

/// <summary>
/// Unit-тесты сервиса согласования заявок.
/// </summary>
public class ApprovalServiceTests
{
    private readonly Mock<IPurchaseRequestRepository> _requestRepository = new();
    private readonly ApprovalService _service;

    /// <summary>
    /// Конструктор: собирает сервис с моками и настоящим валидатором.
    /// </summary>
    public ApprovalServiceTests()
    {
        _service = new ApprovalService(
            purchaseRequestRepository: _requestRepository.Object,
            currentUser: TestMocks.Manager().Object,
            rejectValidator: new RejectPurchaseRequestValidator(),
            logger: NullLogger<ApprovalService>.Instance);
    }

    /// <summary>
    /// Согласование сотрудником бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task ApprovePurchaseRequestAsync_WhenUserNotManager_ThrowsUnauthorizedAccess()
    {
        ApprovalService service = new(
            purchaseRequestRepository: _requestRepository.Object,
            currentUser: TestMocks.Employee().Object,
            rejectValidator: new RejectPurchaseRequestValidator(),
            logger: NullLogger<ApprovalService>.Instance);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.ApprovePurchaseRequestAsync(42));
    }

    /// <summary>
    /// Согласование несуществующей заявки бросает KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task ApprovePurchaseRequestAsync_WhenRequestMissing_ThrowsKeyNotFound()
    {
        _requestRepository
            .Setup(r => r.GetDepartmentIdByPurchaseRequestAsync(42, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("заявка не найдена"));

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.ApprovePurchaseRequestAsync(42));
    }

    /// <summary>
    /// Согласование заявки чужого отдела бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task ApprovePurchaseRequestAsync_WhenOtherDepartment_ThrowsUnauthorizedAccess()
    {
        _requestRepository
            .Setup(r => r.GetDepartmentIdByPurchaseRequestAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.ApprovePurchaseRequestAsync(42));
    }

    /// <summary>
    /// Успешное согласование вызывает Decide со статусом Approved и без комментария.
    /// </summary>
    [Fact]
    public async Task ApprovePurchaseRequestAsync_WhenValid_DecidesApprovedWithoutComment()
    {
        _requestRepository
            .Setup(r => r.GetDepartmentIdByPurchaseRequestAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await _service.ApprovePurchaseRequestAsync(42);

    //TODO: заменить на получение из обьекта
        _requestRepository.Verify(r => r.DecidePurchaseRequestAsync(
            42, 3, "Петров Михаил", PurchaseRequestStatusEnum.Approved, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    /// <summary>
    /// Отклонение без комментария бросает InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task RejectPurchaseRequestAsync_WhenCommentEmpty_ThrowsInvalidOperation()
    {
        RejectPurchaseRequestInput input = new() { Comment = string.Empty };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.RejectPurchaseRequestAsync(42, input));
    }

    /// <summary>
    /// Успешное отклонение вызывает Decide со статусом Rejected и обрезанным комментарием.
    /// </summary>
    [Fact]
    public async Task RejectPurchaseRequestAsync_WhenValid_DecidesRejectedWithTrimmedComment()
    {
        _requestRepository
            .Setup(r => r.GetDepartmentIdByPurchaseRequestAsync(42, It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        RejectPurchaseRequestInput input = new() { Comment = "  не согласовано  " };

        await _service.RejectPurchaseRequestAsync(42, input);

        _requestRepository.Verify(r => r.DecidePurchaseRequestAsync(
            42, 3, "Петров Михаил", PurchaseRequestStatusEnum.Rejected, "не согласовано", It.IsAny<CancellationToken>()), Times.Once);
    }
}
