using FluentValidation;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

namespace ProcurementManagementWeb.Infrastructure.Identity.Validators;

/// <summary>
/// Класс валидатора аутентификации пользователя.
/// </summary>
public class UserSignInValidator : AbstractValidator<UserSignInInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public UserSignInValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("Email обязателен.");
        RuleFor(x => x.Password).NotEmpty().WithMessage("Пароль обязателен.");
    }
}