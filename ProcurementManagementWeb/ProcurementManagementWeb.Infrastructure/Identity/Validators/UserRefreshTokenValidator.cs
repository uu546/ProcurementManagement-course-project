using FluentValidation;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

namespace ProcurementManagementWeb.Infrastructure.Identity.Validators;

/// <summary>
/// Класс валидатора обновления токена пользователя.
/// </summary>
public class UserRefreshTokenValidator : AbstractValidator<UserRefreshTokenInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public UserRefreshTokenValidator()
    {
        RuleFor(x => x.AccessToken).NotEmpty().WithMessage("Access-токен обязателен.");
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh-токен обязателен.");
    }
}
