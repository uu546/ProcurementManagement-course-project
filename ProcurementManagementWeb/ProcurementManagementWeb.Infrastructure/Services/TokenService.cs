using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ProcurementManagementWeb.Infrastructure.Helpers;
using ProcurementManagementWeb.Infrastructure.Identity;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Output;
using ProcurementManagementWeb.Infrastructure.Interfaces;
using System.Security.Claims;

namespace ProcurementManagementWeb.Infrastructure.Services;

/// <summary>
/// Класс реализует методы сервиса токенов пользователей.
/// </summary>
public class TokenService : ITokenService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TokenService> _logger;
    private readonly IValidator<UserRefreshTokenInput> _refreshValidator;

    /// <summary>
    /// Конструктор.
    /// </summary>
    /// <param name="userManager">Менеджер пользователей.</param>
    /// <param name="configuration">Конфигурация.</param>
    /// <param name="logger">Логгер.</param>
    /// <param name="refreshValidator">Валидатор данных обновления токенов.</param>
    public TokenService(UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger<TokenService> logger,
        IValidator<UserRefreshTokenInput> refreshValidator)
    {
        _userManager = userManager;
        _configuration = configuration;
        _logger = logger;
        _refreshValidator = refreshValidator;
    }

    /// <inheritdoc />
    public async Task<UserTokensOutput> RefreshTokenAsync(UserRefreshTokenInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        ValidationResult validationResult = await _refreshValidator.ValidateAsync(input, cancellationToken);

        if (!validationResult.IsValid)
        {
            throw new InvalidOperationException("Ошибка при обновлении токена: " +
                string.Join(" ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        try
        {
            ClaimsPrincipal claimsPrincipal = _configuration.GetPrincipalFromExpiredToken(input.AccessToken);

            string? email = claimsPrincipal.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrWhiteSpace(email))
              
            {
                throw new InvalidOperationException("Ошибка при обновлении токена: " +
                                                     "ошибка получения email адреса.");
            }


            ApplicationUser? user = await _userManager.Users
                .Include(d => d.DepartmentEntity)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user is null
                || user.RefreshToken != input.RefreshToken
                || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Ошибка при обновлении токена: " +
                                                    "refresh-токен недействителен или истёк.");
            }

            IList<string> userRoles = await _userManager.GetRolesAsync(user);

            string newAccessToken = _configuration.GenerateAccessToken(user, userRoles);
            string newRefreshToken = _configuration.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(
                _configuration.GetSection("Jwt:RefreshTokenValidityInMinutes").Get<int>());

            IdentityResult updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                throw new InvalidOperationException("Ошибка при обновлении токена: " +
                                                    $"не удалось сохранить refresh-токен. UserId: {user.Id}.");
            }

            UserTokensOutput result = new UserTokensOutput
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };

            return result;
        }

        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            throw;
        }
    }
}
