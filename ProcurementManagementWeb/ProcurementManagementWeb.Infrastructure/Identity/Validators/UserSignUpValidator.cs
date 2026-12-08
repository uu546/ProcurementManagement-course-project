using FluentValidation;
using ProcurementManagementWeb.Infrastructure.Identity.Dto.Input;

namespace ProcurementManagementWeb.Infrastructure.Identity.Validators;

/// <summary>
/// Класс валидатора регистрации пользователя.
/// </summary>
public class UserSignUpValidator : AbstractValidator<UserSignUpInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public UserSignUpValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Имя обязательно.")
            .MaximumLength(100).WithMessage("Имя не длиннее 100 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна.")
            .MaximumLength(100).WithMessage("Фамилия не длиннее 100 символов.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат Email.");

        RuleFor(x => x.DepartmentId)
           .GreaterThan(0).WithMessage("Отдел обязателен.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль обязателен.")
            .MinimumLength(1).WithMessage("Пароль должен содержать не менее 8 символов.");

        RuleFor(x => x)
               .Must(x => x.Password == x.PasswordConfirm)
               .WithMessage("Пароль и подтверждение пароля не совпадают.");
    }
}