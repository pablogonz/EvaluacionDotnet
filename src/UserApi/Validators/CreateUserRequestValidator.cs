using FluentValidation;
using Microsoft.Extensions.Options;
using UserApi.DTOs;
using UserApi.Repositories;
using UserApi.Settings;

namespace UserApi.Validators;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    private const string DigitsOnlyPattern = @"^\d+$";

    public CreateUserRequestValidator(IOptions<ValidationSettings> options, IUserRepository userRepository)
    {
        var rules = options.Value;

        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(request => request.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("El correo es obligatorio.")
            .MaximumLength(150).WithMessage("El correo no puede superar los 150 caracteres.")
            .Matches(rules.EmailRegex).WithMessage("El correo no tiene un formato válido.")
            .MustAsync(async (email, cancellationToken) =>
                !await userRepository.EmailExistsAsync(email, cancellationToken))
            .WithMessage("El correo ya está registrado.");

        RuleFor(request => request.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .Matches(rules.PasswordRegex)
            .WithMessage("La contraseña debe tener más de 8 caracteres e incluir mayúsculas, minúsculas y símbolos.");

        RuleForEach(request => request.Phones)
            .NotNull().WithMessage("El teléfono no puede ser nulo.")
            .ChildRules(phone =>
            {
                phone.RuleFor(p => p.Number)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage("El número de teléfono es obligatorio.")
                    .Length(4, 20).WithMessage("El número de teléfono debe tener entre 4 y 20 dígitos.")
                    .Matches(DigitsOnlyPattern).WithMessage("El número de teléfono solo debe contener dígitos.");

                phone.RuleFor(p => p.CityCode)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage("El código de ciudad (citycode) es obligatorio.")
                    .MaximumLength(5).WithMessage("El código de ciudad no puede superar los 5 dígitos.")
                    .Matches(DigitsOnlyPattern).WithMessage("El código de ciudad solo debe contener dígitos.");

                phone.RuleFor(p => p.CountryCode)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage("El código de país (contrycode) es obligatorio.")
                    .MaximumLength(5).WithMessage("El código de país no puede superar los 5 dígitos.")
                    .Matches(DigitsOnlyPattern).WithMessage("El código de país solo debe contener dígitos.");
            });
    }
}
