using BC = BCrypt.Net.BCrypt;

namespace UserApi.Services;

public sealed class BCryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 11;

    public string Hash(string password) => BC.HashPassword(password, WorkFactor);

    public bool Verify(string password, string passwordHash) => BC.Verify(password, passwordHash);
}
