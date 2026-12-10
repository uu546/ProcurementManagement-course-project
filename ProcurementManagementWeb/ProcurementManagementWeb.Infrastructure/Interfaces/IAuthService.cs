using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;

namespace ProcurementManagementWeb.Infrastructure.Interfaces;

/// <summary>
/// Интерфейс сервиса аутентификации пользователей.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Метод регистрирует сотрудника.
    /// </summary>
    /// <param name="input">Данные регистрации.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Данные сотрудника.</returns>
    Task<UserSignUpOutput> SignUpAsync(UserSignUpInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод аутентифицирует сотрудника.
    /// </summary>
    /// <param name="input">Данные входа.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Пара токенов.</returns>
    Task<UserTokensOutput> SignInAsync(UserSignInInput input, CancellationToken cancellationToken = default);

    /// <summary>
    /// Метод отзывает refresh-токен сотрудника.
    /// </summary>
    /// <param name="userId">Id сотрудника.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task LogoutAsync(int userId, CancellationToken cancellationToken = default);
}
