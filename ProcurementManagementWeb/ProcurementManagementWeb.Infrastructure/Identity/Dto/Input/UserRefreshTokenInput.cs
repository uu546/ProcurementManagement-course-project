namespace ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

/// <summary>
/// Класс входной модели обновления пары токенов пользователя.
/// </summary>
public class UserRefreshTokenInput
{
    /// <summary>
    /// Токен доступа пользователя.
    /// </summary>
    public required string AccessToken { get; set; }

    /// <summary>
    /// Токен обновления пользователя.
    /// </summary>
    public required string RefreshToken { get; set; }
}