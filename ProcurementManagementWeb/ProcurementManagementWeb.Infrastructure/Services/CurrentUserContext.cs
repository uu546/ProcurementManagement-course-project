using Microsoft.AspNetCore.Http;
using ProcurementManagementWeb.Application.Interfaces.Services;
using ProcurementManagementWeb.Infrastructure.Constants;
using System.Security.Claims;

namespace ProcurementManagementWeb.Infrastructure.Services;

/// <summary>
/// Класс контекста текущего авторизованного пользователя.
/// </summary>
public class CurrentUserContext : ICurrentUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="httpContextAccessor">Аксессор HttpContext.</param>
    public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    /// <inheritdoc />
    public int UserId => int.Parse(GetClaim(ClaimTypes.NameIdentifier));

    /// <inheritdoc />
    public int DepartmentId => int.Parse(GetClaim(AppClaims.DepartmentId));

    /// <inheritdoc />
    public string Email => GetClaim(ClaimTypes.Email);

    /// <inheritdoc />
    public string UserFullName => GetClaim(AppClaims.UserFullName);

    /// <inheritdoc />
    public bool CheckRole(string role)
    {
        bool result = _httpContextAccessor.HttpContext?.User.IsInRole(role) ?? false;

        return result;
    }

    /// <summary>
    /// Метод получает сведения авторизованногог пользователя.
    /// </summary>
    /// <param name="claimType">Сведения пользователя.</param>
    /// <returns>Значение сведения.</returns>
    private string GetClaim(string claimType)
    {
        string? value = _httpContextAccessor.HttpContext?.User.FindFirstValue(claimType);

        return value ?? throw new UnauthorizedAccessException("Ошибка доступа: отсутствует claim " + claimType + ".");
    }
}

