using System.Security.Claims;
using SimpleBank.Api.Services;
using Xunit;

namespace SimpleBank.Tests;

public class AuthHelperTests
{
    [Fact]
    public void GetUserId_WhenNameIdentifierClaimExists_ReturnsParsedLong()
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "42") };
        var identity = new ClaimsIdentity(claims);
        var user = new ClaimsPrincipal(identity);

        var result = user.GetUserId();

        Assert.Equal(42, result);
    }

    [Fact]
    public void GetUserId_WhenNameIdentifierMissing_ReturnsNull()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity());

        var result = user.GetUserId();

        Assert.Null(result);
    }

    [Fact]
    public void GetUserId_WhenNameIdentifierNotNumeric_ReturnsNull()
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, "abc") };
        var user = new ClaimsPrincipal(new ClaimsIdentity(claims));

        var result = user.GetUserId();

        Assert.Null(result);
    }
}
