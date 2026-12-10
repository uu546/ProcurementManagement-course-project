using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;

namespace ProcurementManagementWeb.Infrastructure.Interfaces;

/// <summary>
/// Интерфейс сервиса токенов пользователей.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Метод обновляет токены сотрудника (accessToken и refreshToken).
    /// </summary>
    /// <param name="input">Входная модель.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Выходная модель.</returns>
    Task<UserTokensOutput> RefreshTokenAsync(UserRefreshTokenInput input,
        CancellationToken cancellationToken = default);
}