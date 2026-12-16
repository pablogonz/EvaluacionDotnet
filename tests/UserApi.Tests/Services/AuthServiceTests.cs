using Microsoft.EntityFrameworkCore;
using UserApi.Data;
using UserApi.DTOs;
using UserApi.Exceptions;
using UserApi.Repositories;
using UserApi.Services;
using UserApi.Tests.Helpers;
using UserApi.Validators;

namespace UserApi.Tests.Services;

public class AuthServiceTests
{
    private readonly AppDbContext _context;
    private readonly UserService _userService;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _context = TestHelpers.CreateDbContext();
        var repository = new UserRepository(_context);
        var passwordHasher = new BCryptPasswordHasher();
        var tokenService = new JwtTokenService(TestHelpers.JwtOptions());

        _userService = new UserService(
            repository,
            passwordHasher,
            tokenService,
            new CreateUserRequestValidator(TestHelpers.ValidationOptions(), repository));

        _authService = new AuthService(
            repository,
            passwordHasher,
            tokenService,
            new LoginRequestValidator(TestHelpers.ValidationOptions()));
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsTokenAndPersistsIt()
    {
        var createdUser = await _userService.CreateAsync(TestHelpers.ValidCreateUserRequest());

        var response = await _authService.LoginAsync(new LoginRequest
        {
            Email = "juan@rodriguez.org",
            Password = TestHelpers.ValidPassword
        });

        var storedUser = await _context.Users.SingleAsync(user => user.Id == createdUser.Id);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
        Assert.Equal(response.Token, storedUser.Token);
        Assert.NotNull(storedUser.LastLoginAt);
    }

    [Fact]
    public async Task LoginAsync_WrongPassword_ThrowsInvalidCredentials()
    {
        await _userService.CreateAsync(TestHelpers.ValidCreateUserRequest());

        await Assert.ThrowsAsync<InvalidCredentialsException>(() => _authService.LoginAsync(new LoginRequest
        {
            Email = "juan@rodriguez.org",
            Password = "Incorrecta123!"
        }));
    }

    [Fact]
    public async Task LoginAsync_UnknownEmail_ThrowsInvalidCredentials()
    {
        await Assert.ThrowsAsync<InvalidCredentialsException>(() => _authService.LoginAsync(new LoginRequest
        {
            Email = "noexiste@correo.com",
            Password = TestHelpers.ValidPassword
        }));
    }
}
