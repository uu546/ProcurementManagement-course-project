using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ProcurementManagementWeb.Application.Constants;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Application.Profiles;

namespace ProcurementManagementWeb.UnitTests.Helpers;

/// <summary>
/// Фабрики моков и маппера для unit-тестов.
/// </summary>
public static class TestMocks
{
    /// <summary>
    /// Метод создаёт мок контекста сотрудника.
    /// </summary>
    /// <param name="userId">Id пользователя.</param>
    /// <param name="departmentId">Id отдела.</param>
    /// <returns>Мок контекста.</returns>
    public static Mock<ICurrentUserContext> Employee(int userId = 7, int departmentId = 1)
    {
        Mock<ICurrentUserContext> mock = new();

        mock.SetupGet(c => c.UserId).Returns(userId);
        mock.SetupGet(c => c.DepartmentId).Returns(departmentId);
        mock.SetupGet(c => c.UserFullName).Returns("Иванов Иван");
        mock.Setup(c => c.CheckRole(AppRoles.Employee)).Returns(true);
        mock.Setup(c => c.CheckRole(AppRoles.DepartmentManager)).Returns(false);

        return mock;
    }

    /// <summary>
    /// Метод создаёт мок контекста менеджера.
    /// </summary>
    /// <param name="userId">Id пользователя.</param>
    /// <param name="departmentId">Id отдела.</param>
    /// <returns>Мок контекста.</returns>
    public static Mock<ICurrentUserContext> Manager(int userId = 3, int departmentId = 1)
    {
        Mock<ICurrentUserContext> mock = new();

        mock.SetupGet(c => c.UserId).Returns(userId);
        mock.SetupGet(c => c.DepartmentId).Returns(departmentId);
        mock.SetupGet(c => c.UserFullName).Returns("Петров Михаил");
        mock.Setup(c => c.CheckRole(AppRoles.Employee)).Returns(false);
        mock.Setup(c => c.CheckRole(AppRoles.DepartmentManager)).Returns(true);

        return mock;
    }

    /// <summary>
    /// Метод создаёт настоящий маппер с профилями приложения.
    /// </summary>
    /// <returns>Маппер.</returns>
    public static IMapper Mapper()
    {
        MapperConfiguration configuration = new(cfg =>
        {
            cfg.AddProfile<PurchaseRequestProfile>();
            cfg.AddProfile<DepartmentProfile>();
            cfg.AddProfile<ProductProfile>();
        }, NullLoggerFactory.Instance);

        IMapper result = configuration.CreateMapper();

        return result;
    }
}