namespace Visanion.Common.Tests.Infrastructure.Authentication;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Common.Tests.Fakes;

public class AuthorizationPolicyTests
{
    private readonly IAuthorizationService _authorization = CreateAuthorizationService();

    [Theory]
    [InlineData(Roles.User, Policies.User, true)]
    [InlineData(Roles.Admin, Policies.User, true)]
    [InlineData(Roles.Admin, Policies.Admin, true)]
    [InlineData(Roles.User, Policies.Admin, false)]
    public async Task Policy_ChecksTheRole(string role, string policy, bool expected)
    {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Role, role)], "Bearer"));

        var result = await _authorization.AuthorizeAsync(principal, policy);

        Assert.Equal(expected, result.Succeeded);
    }

    [Fact]
    public async Task UserPolicy_WhenSignedOut_Fails()
    {
        var result = await _authorization.AuthorizeAsync(new ClaimsPrincipal(new ClaimsIdentity()), Policies.User);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public void AddAuthenticationAndAuthorization_WhenSigningKeyIsMissing_Throws()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Issuer"] = "visanion",
                ["Authentication:Audience"] = "visanion"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() =>
            new ServiceCollection().AddAuthenticationAndAuthorization(configuration));
    }

    private static IAuthorizationService CreateAuthorizationService()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Issuer"] = "visanion",
                ["Authentication:Audience"] = "visanion",
                ["Authentication:SigningKey"] = TestSigningKeys.CreatePem()
            })
            .Build();

        return new ServiceCollection()
            .AddLogging()
            .AddAuthenticationAndAuthorization(configuration)
            .BuildServiceProvider()
            .GetRequiredService<IAuthorizationService>();
    }
}
