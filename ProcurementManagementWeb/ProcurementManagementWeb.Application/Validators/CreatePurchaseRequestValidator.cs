using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.PurchaseRequest;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Валидатор входной модели создания заявки.
/// </summary>
public class CreatePurchaseRequestValidator : AbstractValidator<CreatePurchaseRequestInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public CreatePurchaseRequestValidator()
    {
        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("Заявка должна содержать хотя бы одну позицию.");
        //.Must(items => items.Count <= 50).WithMessage("Заявка не может содержать более 50 позиций.");

        RuleFor(x => x.Items)
            .Must(items => items.Select(i => i.ProductId).Distinct().Count() == items.Count)
            .WithMessage("Один товар не может встречаться в заявке более одного раза.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .GreaterThan(0).WithMessage("Id товара обязателен.");

            item.RuleFor(i => i.Quantity)
                .GreaterThan(0).WithMessage("Количество товара должно быть больше нуля.");
        });
    }
}
