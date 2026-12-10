using FluentValidation;
using ProcurementManagementWeb.Application.Dto.Input.Product;

namespace ProcurementManagementWeb.Application.Validators;

/// <summary>
/// Класс валидатора создания товара.
/// </summary>
public class CreateProductValidator : AbstractValidator<CreateProductInput>
{
    /// <summary>
    /// Конструктор.
    /// </summary>
    public CreateProductValidator()
    {
        RuleFor(x => x.Code)
          .NotEmpty().WithMessage("Код товара обязателен.")
          .Length(2, 20).WithMessage("Код товара должен содержать от 2 до 20 символов.");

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