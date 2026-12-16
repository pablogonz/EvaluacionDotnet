using FluentValidation;
using UserApi.DTOs;
using UserApi.Extensions;
using UserApi.Models;
using UserApi.Repositories;

namespace UserApi.Services;

public sealed class UserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IValidator<CreateUserRequest> validator) : IUserService
{
    public async Task<UserResponse> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.NormalizeEmail(),
            PasswordHash = passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            Phones = (request.Phones ?? new List<PhoneRequest>())
                .Select(phone => new Phone
                {
                    Id = Guid.NewGuid(),
                    Number = phone.Number,
                    CityCode = phone.CityCode,
                    CountryCode = phone.CountryCode
                })
                .ToList()
        };

        user.Token = jwtTokenService.GenerateToken(user);

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return new UserResponse(user.Id, user.Name, user.Email, user.Token);
    }
}
