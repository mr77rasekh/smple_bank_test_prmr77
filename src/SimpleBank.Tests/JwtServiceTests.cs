using Microsoft.Extensions.Configuration;
using SimpleBank.Api.Services;
using Xunit;

namespace SimpleBank.Tests;

public class JwtServiceTests
{
    [Fact]
    public void GenerateToken_ReturnsNonEmptyToken()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "SimpleBankTestSecretKeyAtLeast32CharactersLong!",
                ["Jwt:ExpiresHours"] = "24"
            })
            .Build();
        var jwt = new JwtService(config);

        var token = jwt.GenerateToken(1, "alice");

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void GenerateToken_WithDefaultKey_ReturnsNonEmptyToken()
    {
        var config = new ConfigurationBuilder().Build();
        var jwt = new JwtService(config);

        var token = jwt.GenerateToken(99, "bob");

        Assert.False(string.IsNullOrWhiteSpace(token));
    }
}
