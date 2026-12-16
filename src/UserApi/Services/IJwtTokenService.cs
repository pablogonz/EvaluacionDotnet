using UserApi.Models;

namespace UserApi.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}
