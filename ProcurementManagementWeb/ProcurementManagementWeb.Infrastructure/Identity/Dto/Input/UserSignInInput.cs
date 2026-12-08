namespace ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

/// <summary>
/// Класс входной модели прохождения аутентификации пользователя.
/// </summary>
public class UserSignInInput
{
    /// <summary>
    /// Логин пользователя.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Пароль пользователя.
    /// </summary>
    public required string Password { get; set; }
}
