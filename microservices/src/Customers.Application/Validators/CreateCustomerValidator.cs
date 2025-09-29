using Customers.Application.Commands;
using FluentValidation;

namespace Customers.Application.Validators
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
    {
        public CreateCustomerValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es requerido.")
                .Length(2, 100).WithMessage("El nombre debe tener entre 2 y 100 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es requerido.")
                .EmailAddress().WithMessage("El formato del email no es válido.")
                .MaximumLength(255).WithMessage("El email no puede exceder los 255 caracteres.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("La dirección es requerida.")
                .Length(5, 500).WithMessage("La dirección debe tener entre 5 y 500 caracteres.");
        }
    }
}