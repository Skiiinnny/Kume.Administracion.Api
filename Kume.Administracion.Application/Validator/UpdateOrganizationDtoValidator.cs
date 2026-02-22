using FluentValidation;
using Kume.Administracion.Domain.Dto;

namespace Kume.Administracion.Application.Validator;

public class UpdateOrganizationDtoValidator : AbstractValidator<UpdateOrganizationDto>
{
    public UpdateOrganizationDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("El nombre de la organización es requerido.")
            .MaximumLength(255)
            .WithMessage("El nombre no puede exceder 255 caracteres.");

        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("La dirección es requerida.")
            .MaximumLength(255)
            .WithMessage("La dirección no puede exceder 255 caracteres.");

        RuleFor(x => x.Rut)
            .NotEmpty()
            .WithMessage("El RUT es requerido.")
            .MaximumLength(255)
            .WithMessage("El RUT no puede exceder 255 caracteres.");

        RuleFor(x => x.LegalContact)
            .NotEmpty()
            .WithMessage("El contacto legal es requerido.")
            .MaximumLength(255)
            .WithMessage("El contacto legal no puede exceder 255 caracteres.");
    }
}
