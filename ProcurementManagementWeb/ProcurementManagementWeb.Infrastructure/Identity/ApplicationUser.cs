using Microsoft.AspNetCore.Identity;
using ProcurementManagementWeb.Domain.Entities;

namespace ProcurementManagementWeb.Infrastructure.Identity;

/// <summary>
/// Класс пользователя системы сопоставляется с таблицей identity.AspNetUsers.
/// </summary>
public class ApplicationUser : IdentityUser<int>
{
    /// <summary>
    /// Имя пользователя.
    /// </summary>
    public string FirstName { get; set; } = null!;

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public string LastName { get; set; } = null!;

    /// <summary>
    /// FK на отдел пользователя.
    /// </summary>
    public int DepartmentId { get; set; }

    /// <summary>
    /// Токен обновления, для получения нового AccessToken.
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Время жизни токена обновления.
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; set; }

    /// <summary>
    /// Навигационное свойство на отдел.
    /// </summary>
    public DepartmentEntity? DepartmentEntity { get; set; }
}