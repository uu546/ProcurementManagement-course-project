using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.Department;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Валидатор создания отдела.
/// </summary>
public class CreateDepartmentValidator : AbstractValidator<CreateDepartmentInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public CreateDepartmentValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Код отдела обязателен.")
            .Length(2, 20).WithMessage("Код подразделения должен содержать от 2 до 20 символов.");
            
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Название подразделения обязательно.")
            .MaximumLength(200).WithMessage("Название подразделения не длиннее 200 символов.");
    }
}
