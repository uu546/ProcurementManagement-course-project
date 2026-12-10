using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.Product;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Класс валидатора обновления товара.
/// </summary>
public class UpdateProductValidator : AbstractValidator<UpdateProductInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public UpdateProductValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("Id товара обязателен.");

        RuleFor(x => x.Name)
          .NotEmpty().WithMessage("Название товара обязательно.")
          .MaximumLength(200).WithMessage("Название товара не длиннее 200 символов.");

        RuleFor(x => x.Price)
               .GreaterThan(0).WithMessage("Цена товара должна быть больше нуля.");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500).WithMessage("URL изображения не длиннее 500 символов.")
             .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }
}
