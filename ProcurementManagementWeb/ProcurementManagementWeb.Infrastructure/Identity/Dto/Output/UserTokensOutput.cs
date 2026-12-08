namespace ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;

/// <summary>
/// Класс выходной модели результата аутентификации.
/// </summary>
public class UserTokensOutput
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