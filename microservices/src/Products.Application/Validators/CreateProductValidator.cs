using Products.Application.Commands;
using FluentValidation;

namespace Products.Application.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del producto es requerido.")
                .Length(2, 200).WithMessage("El nombre debe tener entre 2 y 200 caracteres.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("La descripción es requerida.")
                .Length(10, 1000).WithMessage("La descripción debe tener entre 10 y 1000 caracteres.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio debe ser mayor que 0.")
                .LessThan(1000000).WithMessage("El precio debe ser menor que 1,000,000.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("La cantidad en stock no puede ser negativa.")
                .LessThan(100000).WithMessage("La cantidad en stock debe ser menor que 100,000.");
        }
    }
}