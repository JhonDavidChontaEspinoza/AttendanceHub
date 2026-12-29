using FluentValidation;

namespace AuthCheck.Application.UseCases.Role.Update;

public class UpdateRoleValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleValidator()
    {
        RuleFor(x => x.NewKeyName)
            .NotEmpty().WithMessage("El nuevo nombre clave del rol es requerido.")
            .MinimumLength(3).WithMessage("El nombre clave del rol debe tener al menos 3 caracteres.");
    }
}
