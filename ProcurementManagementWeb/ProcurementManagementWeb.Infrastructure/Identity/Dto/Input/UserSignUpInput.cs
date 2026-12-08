namespace ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

/// <summary>
/// Класс входной модели регистрации пользователя.
/// </summary>
public class UserSignUpInput
{
    /// <summary>
    /// Имя пользователя.
    /// </summary>
    public required string FirstName { get; set; }

    /// <summary>
    /// Фамилия пользователя.
    /// </summary>
    public required string LastName { get; set; }

    /// <summary>
    /// Email пользователя.
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// Id отдела.
    /// </summary>
    public int DepartmentId { get; set; }

    /// <summary>
    /// Пароль пользователя.
    /// </summary>
    public required string Password { get; set; }

    /// <summary>
    /// Подтверждение пароля.
    /// </summary>
    public required string PasswordConfirm { get; set; }
}