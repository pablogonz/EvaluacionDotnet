using FluentValidation;
using Microsoft.Extensions.Options;
using UserApi.DTOs;
using UserApi.Settings;

namespace UserApi.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator(IOptions<ValidationSettings> options)
    {
        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .Matches(options.Value.EmailRegex).WithMessage("El correo no tiene un formato válido.");

        RuleFor(request => request.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
