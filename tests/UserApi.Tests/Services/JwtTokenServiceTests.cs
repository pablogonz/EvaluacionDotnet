using Microsoft.IdentityModel.JsonWebTokens;
using UserApi.Models;
using UserApi.Services;
using UserApi.Tests.Helpers;

namespace UserApi.Tests.Services;

public class JwtTokenServiceTests
{
    [Fact]
    public void GenerateToken_ContainsUserIdIssuerAndAudience()
    {
        var user = new User { Id = Guid.NewGuid(), Name = "Ana", Email = "ana@correo.com" };
        var tokenService = new JwtTokenService(TestHelpers.JwtOptions());

        var token = tokenService.GenerateToken(user);
        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(token);

        Assert.Equal(user.Id.ToString(), jwt.Subject);
        Assert.Equal("UserApi.Tests", jwt.Issuer);
        Assert.Contains("UserApi.Tests.Clients", jwt.Audiences);
        Assert.True(jwt.ValidTo > DateTime.UtcNow);
    }
}
