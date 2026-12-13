using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProcurementManagementWeb.Application.Dto.Input.Department;
using ProcurementManagementWeb.Application.Interfaces.Repositories;
using ProcurementManagementWeb.Application.Services;
using ProcurementManagementWeb.Application.Validators;
using ProcurementManagementWeb.Domain.Entities;
using ProcurementManagementWeb.UnitTests.Helpers;

namespace ProcurementManagementWeb.UnitTests.Services;

/// <summary>
/// Unit-тесты сервисов каталога.
/// </summary>
public class CatalogServiceTests
{
    private readonly Mock<IDepartmentRepository> _departmentRepository = new();
    private readonly Mock<IProductRepository> _productRepository = new();

    /// <summary>
    /// Создание отдела сотрудником бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task CreateDepartmentAsync_WhenUserNotManager_ThrowsUnauthorizedAccess()
    {
        DepartmentService service = new(
            departmentRepository: _departmentRepository.Object,
            logger: NullLogger<DepartmentService>.Instance,
            currentUser: TestMocks.Employee().Object,
            mapper: TestMocks.Mapper(),
            createValidator: new CreateDepartmentValidator(),
            updateValidator: new UpdateDepartmentValidator());

        CreateDepartmentInput input = new() { Code = "NEW", Name = "Новый отдел" };

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.CreateDepartmentAsync(input));
    }

    /// <summary>
    /// Создание отдела с занятым кодом бросает InvalidOperationException.
    /// </summary>
    [Fact]
    public async Task CreateDepartmentAsync_WhenCodeExists_ThrowsInvalidOperation()
    {
        _departmentRepository
            .Setup(r => r.CheckDepartmentExistsByCodeAsync("IT", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        DepartmentService service = new(
            departmentRepository: _departmentRepository.Object,
            logger: NullLogger<DepartmentService>.Instance,
            currentUser: TestMocks.Manager().Object,
            mapper: TestMocks.Mapper(),
            createValidator: new CreateDepartmentValidator(),
            updateValidator: new UpdateDepartmentValidator());

        CreateDepartmentInput input = new() { Code = "IT", Name = "Дубль" };

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateDepartmentAsync(input));
    }

    /// <summary>
    /// Удаление товара сотрудником бросает UnauthorizedAccessException.
    /// </summary>
    [Fact]
    public async Task DeleteProductAsync_WhenUserNotManager_ThrowsUnauthorizedAccess()
    {
        ProductService service = new(
            productRepository: _productRepository.Object,
            logger: NullLogger<ProductService>.Instance,
            mapper: TestMocks.Mapper(),
            currentUser: TestMocks.Employee().Object,
            createProductValidator: new CreateProductValidator(),
            updateProductValidator: new UpdateProductValidator());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.DeleteProductAsync(1));
    }

    /// <summary>
    /// Пустой каталог отделов возвращается как пустой список, без исключения.
    /// </summary>
    [Fact]
    public async Task GetDepartmentsAsync_WhenEmpty_ReturnsEmptyList()
    {
        _departmentRepository
            .Setup(r => r.GetDepartmentsAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DepartmentEntity>());

        DepartmentService service = new(
            departmentRepository: _departmentRepository.Object,
            logger: NullLogger<DepartmentService>.Instance,
            currentUser: TestMocks.Employee().Object,
            mapper: TestMocks.Mapper(),
            createValidator: new CreateDepartmentValidator(),
            updateValidator: new UpdateDepartmentValidator());

        IReadOnlyList<Application.Dto.Output.DepartmentOutput> result =
            await service.GetDepartmentsAsync();

        Assert.Empty(result);
    }
}
