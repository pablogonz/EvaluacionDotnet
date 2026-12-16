using FluentValidation.TestHelper;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Models;
using UserApi.Repositories;
using UserApi.Tests.Helpers;
using UserApi.Validators;

namespace UserApi.Tests.Validators;

public class CreateUserRequestValidatorTests
{
    private readonly AppDbContext _context;
    private readonly CreateUserRequestValidator _validator;

    public CreateUserRequestValidatorTests()
    {
        _context = TestHelpers.CreateDbContext();
        _validator = new CreateUserRequestValidator(TestHelpers.ValidationOptions(), new UserRepository(_context));
    }

    [Fact]
    public async Task ValidRequest_HasNoErrors()
    {
        var result = await _validator.TestValidateAsync(TestHelpers.ValidCreateUserRequest());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task EmptyName_HasError(string name)
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Name = name;

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(r => r.Name);
    }

    [Theory]
    [InlineData("correo-invalido")]
    [InlineData("juan@")]
    [InlineData("@dominio.com")]
    [InlineData("juan@dominio")]
    public async Task InvalidEmail_HasError(string email)
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Email = email;

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(r => r.Email)
            .WithErrorMessage("El correo no tiene un formato válido.");
    }

    [Theory]
    [InlineData("Corta1!a")]
    [InlineData("sinmayusculas1!")]
    [InlineData("SINMINUSCULAS1!")]
    [InlineData("SinSimbolos123")]
    public async Task WeakPassword_HasError(string password)
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Password = password;

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(r => r.Password);
    }

    [Fact]
    public async Task AlreadyRegisteredEmail_HasError()
    {
        _context.Users.Add(new User
        {
            Id = Guid.NewGuid(),
            Name = "Usuario Existente",
            Email = "juan@rodriguez.org",
            PasswordHash = "hash"
        });
        await _context.SaveChangesAsync();

        var request = TestHelpers.ValidCreateUserRequest();
        request.Email = "JUAN@rodriguez.org";

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(r => r.Email)
            .WithErrorMessage("El correo ya está registrado.");
    }

    [Fact]
    public async Task NullPhone_HasError()
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Phones = new List<PhoneRequest> { null! };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor("Phones[0]")
            .WithErrorMessage("El teléfono no puede ser nulo.");
    }

    [Theory]
    [InlineData("12ab567", "1", "57", "Phones[0].Number")]
    [InlineData("1234567", "", "57", "Phones[0].CityCode")]
    [InlineData("1234567", "1", "", "Phones[0].CountryCode")]
    public async Task InvalidPhone_HasError(string number, string cityCode, string countryCode, string expectedProperty)
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Phones = new List<PhoneRequest>
        {
            new() { Number = number, CityCode = cityCode, CountryCode = countryCode }
        };

        var result = await _validator.TestValidateAsync(request);

        result.ShouldHaveValidationErrorFor(expectedProperty);
    }

    [Fact]
    public async Task RequestWithoutPhones_IsValid()
    {
        var request = TestHelpers.ValidCreateUserRequest();
        request.Phones = null;

        var result = await _validator.TestValidateAsync(request);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
