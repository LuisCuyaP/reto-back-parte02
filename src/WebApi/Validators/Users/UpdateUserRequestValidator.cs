using FluentValidation;
using WebApi.DTOs.Users;

namespace WebApi.Validators.Users;

public class UpdateUserRequestValidator: AbstractValidator<UpdateUserRequest>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no debe superar 100 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MaximumLength(100).WithMessage("El apellido no debe superar 100 caracteres.");

        RuleFor(x => x.BirthDate)
            .Must(d => d is null || d <= DateTime.UtcNow.Date)
            .WithMessage("La fecha de nacimiento no puede ser futura.");

        When(x => !string.IsNullOrWhiteSpace(x.Role), () =>
        {
            RuleFor(x => x.Role!)
                .Must(r => r is "Admin" or "User")
                .WithMessage("El rol debe ser 'Admin' o 'User'.");
        });        
    }
}