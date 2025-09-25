using FluentValidation;
using WebApi.DTOs.Users;

namespace WebApi.Validators.Users;

public class AdminResetPasswordRequestValidator: AbstractValidator<AdminResetPasswordRequest>
{
    public AdminResetPasswordRequestValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La nueva contraseña es obligatoria.")
            .MinimumLength(6).WithMessage("La nueva contraseña debe tener al menos 6 caracteres.")
            .Matches("[A-Z]").WithMessage("La nueva contraseña debe contener al menos una mayúscula.")
            .Matches(@"\d").WithMessage("La nueva contraseña debe contener al menos un dígito.");
    }
}