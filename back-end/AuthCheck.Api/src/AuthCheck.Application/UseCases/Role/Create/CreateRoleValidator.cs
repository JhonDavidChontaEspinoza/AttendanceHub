using FluentValidation;

namespace AuthCheck.Application.UseCases.Role.Create;

public class CreateRoleValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.KeyName)
            .NotEmpty().WithMessage("El nombre clave del rol es requerido.")
            .MinimumLength(3).WithMessage("El nombre clave del rol debe tener al menos 3 caracteres.");
    }
}
