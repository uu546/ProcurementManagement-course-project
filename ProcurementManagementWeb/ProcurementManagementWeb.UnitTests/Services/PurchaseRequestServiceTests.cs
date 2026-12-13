using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Services;
using ProcurementManagementWeb.Application.Validators;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.Domain.Enums;
using ProcurementManagementWeb.Domain.Interfaces;
using ProcurementManagementWeb.UnitTests.Helpers;

namespace ProcurementManagementWeb.UnitTests.Services;

/// <summary>
/// Unit-тесты сервиса заявок на закупку.
/// </summary>
public class PurchaseRequestServiceTests
{
    private readonly Mock<IPurchaseRequestRepository> _requestRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<IApprovalRoutingPolicy> _routingPolicy = new();
    private readonly PurchaseRequestService _service;

    /// <summary>
    /// Конструктор: собирает сервис с моками и настоящим валидатором/маппером.
    /// </summary>
    public PurchaseRequestServiceTests()
    {
        _service = new PurchaseRequestService(
            purchaseRequestRepository: _requestRepository.Object,
            productRepository: _productRepository.Object,
            routingPolicy: _routingPolicy.Object,
            currentUser: TestMocks.Employee().Object,
            mapper: TestMocks.Mapper(),
            createValidator: new CreatePurchaseRequestValidator(),
            logger: NullLogger<PurchaseRequestService>.Instance);
    }

    /// <summary>
    /// Создание заявки с null-входом бросает ArgumentNullException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenInputNull_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            _service.CreatePurchaseRequestByEmployeeAsync(null!));
    }

    /// <summary>
    /// Создание заявки менеджером бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenUserNotEmployee_ThrowsUnauthorizedAccess()
    {
        PurchaseRequestService service = new(
            purchaseRequestRepository: _requestRepository.Object,
            productRepository: _productRepository.Object,
            routingPolicy: _routingPolicy.Object,
            currentUser: TestMocks.Manager().Object,
            mapper: TestMocks.Mapper(),
            createValidator: new CreatePurchaseRequestValidator(),
            logger: NullLogger<PurchaseRequestService>.Instance);

        CreatePurchaseRequestInput input = new()
        {
            Items = [new() { ProductId = 1, Quantity = 1, ProductUnitPrice = 100m }]
        };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.CreatePurchaseRequestByEmployeeAsync(input));
    }

    /// <summary>
    /// Создание заявки без позиций бросает InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenItemsEmpty_ThrowsInvalidOperation()
    {
        CreatePurchaseRequestInput input = new() { Items = [] };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreatePurchaseRequestByEmployeeAsync(input));
    }

    /// <summary>
    /// Создание заявки в отделе без менеджера бросает InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenNoApprovers_ThrowsInvalidOperation()
    {
        _routingPolicy
            .Setup(p => p.HasApproversAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        CreatePurchaseRequestInput input = new()
        {
            Items = [new() { ProductId = 1, Quantity = 1, ProductUnitPrice = 100m }]
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreatePurchaseRequestByEmployeeAsync(input));
    }

    /// <summary>
    /// Создание заявки с несуществующим товаром бросает KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenProductMissing_ThrowsKeyNotFound()
    {
        _routingPolicy
            .Setup(p => p.HasApproversAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _productRepository
            .Setup(r => r.GetProductByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductEntity>());

        CreatePurchaseRequestInput input = new()
        {
            Items = [new() { ProductId = 99, Quantity = 1, ProductUnitPrice = 100m }]
        };

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.CreatePurchaseRequestByEmployeeAsync(input));
    }

    /// <summary>
    /// Создание заявки с устаревшей ценой бросает InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenPriceChanged_ThrowsInvalidOperation()
    {
        _routingPolicy
            .Setup(p => p.HasApproversAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _productRepository
            .Setup(r => r.GetProductByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductEntity> { new() { Id = 1, Code = "X", Name = "X", Price = 200m } });

        CreatePurchaseRequestInput input = new()
        {
            Items = [new() { ProductId = 1, Quantity = 1, ProductUnitPrice = 100m }]
        };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CreatePurchaseRequestByEmployeeAsync(input));
    }

    /// <summary>
    /// Успешное создание: статус PendingApproval, отдел и создатель из claims, цена-снапшот из входа.
    /// </summary>
    [Fact]
    public async Task CreatePurchaseRequestByEmployeeAsync_WhenValid_CreatesPendingRequestWithSnapshot()
    {
        _routingPolicy
            .Setup(p => p.HasApproversAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        _productRepository
            .Setup(r => r.GetProductByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<ProductEntity> { new() { Id = 1, Code = "X", Name = "X", Price = 100m } });

        PurchaseRequestEntity? capturedRequest = null;
        List<PurchaseRequestItemEntity>? capturedItems = null;

        _requestRepository
            .Setup(r => r.CreatePurchaseRequestAsync(It.IsAny<PurchaseRequestEntity>(),
                It.IsAny<IEnumerable<PurchaseRequestItemEntity>>(), It.IsAny<CancellationToken>()))
            .Callback<PurchaseRequestEntity, IEnumerable<PurchaseRequestItemEntity>, CancellationToken>(
                (request, items, _) =>
                {
                    capturedRequest = request;
                    capturedItems = items.ToList();
                })
            .Returns(Task.CompletedTask);

        CreatePurchaseRequestInput input = new()
        {
            Items = [new() { ProductId = 1, Quantity = 2, ProductUnitPrice = 100m }]
        };

        await _service.CreatePurchaseRequestByEmployeeAsync(input);

        Assert.NotNull(capturedRequest);
        Assert.Equal(PurchaseRequestStatusEnum.PendingApproval, capturedRequest!.Status);
        Assert.Equal(1, capturedRequest.CreatorDepartmentId);
        Assert.Equal(7, capturedRequest.CreatedBy);
        Assert.NotNull(capturedItems);
        Assert.Equal(100m, capturedItems![0].ProductUnitPrice);
        Assert.Equal(2, capturedItems[0].Quantity);
    }

    /// <summary>
    /// Получение несуществующей заявки бросает KeyNotFoundException.
    /// </summary>
    [Fact]
    public async Task GetPurchaseRequestByIdAsync_WhenNotFound_ThrowsKeyNotFound()
    {
        _requestRepository
            .Setup(r => r.GetPurchaseRequestByIdAsync(42, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PurchaseRequestEntity?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.GetPurchaseRequestByIdAsync(42));
    }

    /// <summary>
    /// Получение заявки чужого отдела бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task GetPurchaseRequestByIdAsync_WhenOtherDepartment_ThrowsUnauthorizedAccess()
    {
        _requestRepository
            .Setup(r => r.GetPurchaseRequestByIdAsync(42, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PurchaseRequestEntity { Id = 42, CreatorDepartmentId = 2 });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            _service.GetPurchaseRequestByIdAsync(42));
    }

    /// <summary>
    /// Список заявок запрашивается по отделу из claims.
    /// </summary>
    [Fact]
    public async Task GetPurchaseRequestsByDepartmentAsync_UsesDepartmentFromClaims()
    {
        _requestRepository
            .Setup(r => r.GetPurchaseRequestsByDepartmentAsync(1, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<PurchaseRequestEntity>());

        IReadOnlyList<Application.Dto.Output.PurchaseRequestOutput> result =
            await _service.GetPurchaseRequestsByDepartmentAsync();

        Assert.Empty(result);
        _requestRepository.Verify(r => r.GetPurchaseRequestsByDepartmentAsync(
            1, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}