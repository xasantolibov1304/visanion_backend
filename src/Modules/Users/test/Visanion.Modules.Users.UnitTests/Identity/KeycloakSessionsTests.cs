namespace Visanion.Modules.Users.UnitTests.Identity;

using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Infrastructure.Identity;

public class KeycloakSessionsTests
{
    [Theory]
    [InlineData("Account is not fully set up", "Account.EmailNotVerified")]
    [InlineData("Invalid user credentials", "Account.InvalidCredentials")]
    [InlineData("Account disabled", "Account.LockedOut")]
    public async Task SignInAsync_MapsKeycloakRefusalsToAccountErrors(string description, string expectedCode)
    {
        var sessions = Sessions(HttpStatusCode.BadRequest, $$"""{"error":"invalid_grant","error_description":"{{description}}"}""");

        var result = await sessions.SignInAsync("aziz@example.com", "long-password", default);

        Assert.Equal(expectedCode, result.Error.Code);
    }

    [Fact]
    public async Task SignInAsync_WhenKeycloakFails_ReportsIdentityUnavailable()
    {
        var sessions = Sessions(HttpStatusCode.BadGateway, string.Empty);

        var result = await sessions.SignInAsync("aziz@example.com", "long-password", default);

        Assert.Equal(AccountErrors.IdentityUnavailable, result.Error);
    }

    private static KeycloakSessions Sessions(HttpStatusCode status, string body)
    {
        var options = Options.Create(new KeycloakOptions
        {
            BaseUrl = "http://keycloak.test/",
            Realm = "visanion",
            ClientId = "visanion-api",
            ClientSecret = "secret"
        });

        var endpoint = new KeycloakTokenEndpoint(new StubHttpClientFactory(new StubHandler(status, body)), options);

        return new KeycloakSessions(endpoint, new FakeClock(), NullLogger<KeycloakSessions>.Instance);
    }

    private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) =>
            new(handler, disposeHandler: false) { BaseAddress = new Uri("http://keycloak.test/") };
    }

    private sealed class StubHandler(HttpStatusCode status, string body) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
    }
}
