using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.Department;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Класс валидатора обновления подразделения.
/// </summary>
public class UpdateDepartmentValidator : AbstractValidator<UpdateDepartmentInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public UpdateDepartmentValidator()
    {
        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("Id отдела обязателен.");

        RuleFor(x => x.Name)
          .NotEmpty().WithMessage("Название отдела обязательно.")
          .MaximumLength(200).WithMessage("Название подразделения не длиннее 200 символов.");
    }
}