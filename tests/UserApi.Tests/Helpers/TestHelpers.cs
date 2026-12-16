using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Settings;

namespace UserApi.Tests.Helpers;

internal static class TestHelpers
{
    public const string ValidPassword = "Hunter2024!";

    public static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    public static IOptions<ValidationSettings> ValidationOptions() => Options.Create(new ValidationSettings
    {
        EmailRegex = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        PasswordRegex = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[^a-zA-Z0-9\s]).{9,}$"
    });

    public static IOptions<JwtSettings> JwtOptions() => Options.Create(new JwtSettings
    {
        Key = "Clave_De_Pruebas_Unitarias_Con_Mas_De_32_Caracteres!",
        Issuer = "UserApi.Tests",
        Audience = "UserApi.Tests.Clients",
        ExpirationMinutes = 30
    });

    public static CreateUserRequest ValidCreateUserRequest() => new()
    {
        Name = "Juan Rodriguez",
        Email = "juan@rodriguez.org",
        Password = ValidPassword,
        Phones = new List<PhoneRequest>
        {
            new() { Number = "1234567", CityCode = "1", CountryCode = "57" }
        }
    };
}
