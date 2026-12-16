using FluentValidation;
using Microsoft.EntityFrameworkCore;
using UserApi.Data;
using UserApi.Repositories;
using UserApi.Services;
using UserApi.Tests.Helpers;
using UserApi.Validators;

namespace UserApi.Tests.Services;

public class UserServiceTests
{
    private readonly AppDbContext _context;
    private readonly UserService _userService;
    private readonly BCryptPasswordHasher _passwordHasher = new();

    public UserServiceTests()
    {
        _context = TestHelpers.CreateDbContext();
        var repository = new UserRepository(_context);
        var validator = new CreateUserRequestValidator(TestHelpers.ValidationOptions(), repository);

        _userService = new UserService(
            repository,
            _passwordHasher,
            new JwtTokenService(TestHelpers.JwtOptions()),
            validator);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsIdNameEmailAndToken()
    {
        var response = await _userService.CreateAsync(TestHelpers.ValidCreateUserRequest());

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("Juan Rodriguez", response.Name);
        Assert.Equal("juan@rodriguez.org", response.Email);
        Assert.False(string.IsNullOrWhiteSpace(response.Token));
    }

    [Fact]
    public async Task CreateAsync_StoresHashedPasswordTokenAndPhones()
    {
        var response = await _userService.CreateAsync(TestHelpers.ValidCreateUserRequest());

        var storedUser = await _context.Users
            .Include(user => user.Phones)
            .SingleAsync(user => user.Id == response.Id);

        Assert.NotEqual(TestHelpers.ValidPassword, storedUser.PasswordHash);
        Assert.True(_passwordHasher.Verify(TestHelpers.ValidPassword, storedUser.PasswordHash));
        Assert.Equal(response.Token, storedUser.Token);
        Assert.Single(storedUser.Phones);
    }

    [Fact]
    public async Task CreateAsync_DuplicatedEmail_ThrowsValidationException()
    {
        await _userService.CreateAsync(TestHelpers.ValidCreateUserRequest());

        await Assert.ThrowsAsync<ValidationException>(
            () => _userService.CreateAsync(TestHelpers.ValidCreateUserRequest()));
    }
}
