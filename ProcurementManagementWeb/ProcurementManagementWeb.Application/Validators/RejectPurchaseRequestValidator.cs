using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.Approval;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Класс валидатора входной модели отклонения заявки.
/// </summary>
public class RejectPurchaseRequestValidator : AbstractValidator<RejectPurchaseRequestInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public RejectPurchaseRequestValidator()
    {
        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Комментарий при отклонении обязателен.")
            .MaximumLength(500).WithMessage("Комментарий при отклонении не длиннее 500 символов.");
    }
}