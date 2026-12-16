using FluentValidation;
using UserApi.DTOs;

namespace UserApi.Validators;

public sealed class CreatePostRequestValidator : AbstractValidator<CreatePostRequest>
{
    public CreatePostRequestValidator()
    {
        RuleFor(request => request.UserId)
            .GreaterThan(0).WithMessage("El userId debe ser mayor que cero.");

        RuleFor(request => request.Title)
            .NotEmpty().WithMessage("El título es obligatorio.")
            .MaximumLength(200).WithMessage("El título no puede superar los 200 caracteres.");

        RuleFor(request => request.Body)
            .NotEmpty().WithMessage("El contenido (body) es obligatorio.");
    }
}
