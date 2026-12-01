namespace Visanion.Modules.Users.Infrastructure.Identity;

using Microsoft.Extensions.Options;

internal sealed class KeycloakTokenEndpoint(IHttpClientFactory httpClientFactory, IOptions<KeycloakOptions> options)
{
    private const string GrantTypeField = "grant_type";
    private const string ClientIdField = "client_id";
    private const string ClientSecretField = "client_secret";
    private const string UsernameField = "username";
    private const string PasswordField = "password";
    private const string RefreshTokenField = "refresh_token";
    private const string ScopeField = "scope";
    private const string OpenIdScope = "openid";

    private const string PasswordGrant = "password";
    private const string RefreshTokenGrant = "refresh_token";
    private const string ClientCredentialsGrant = "client_credentials";

    public Task<HttpResponseMessage> PasswordAsync(string username, string password, CancellationToken cancellationToken) =>
        PostAsync(
            TokenPath,
            [
                new(GrantTypeField, PasswordGrant),
                new(UsernameField, username),
                new(PasswordField, password),
                new(ScopeField, OpenIdScope)
            ],
            cancellationToken);

    public Task<HttpResponseMessage> RefreshAsync(string refreshToken, CancellationToken cancellationToken) =>
        PostAsync(
            TokenPath,
            [new(GrantTypeField, RefreshTokenGrant), new(RefreshTokenField, refreshToken)],
            cancellationToken);

    public Task<HttpResponseMessage> ClientCredentialsAsync(CancellationToken cancellationToken) =>
        PostAsync(TokenPath, [new(GrantTypeField, ClientCredentialsGrant)], cancellationToken);

    public Task<HttpResponseMessage> LogoutAsync(string refreshToken, CancellationToken cancellationToken) =>
        PostAsync(LogoutPath, [new(RefreshTokenField, refreshToken)], cancellationToken);

    private string TokenPath => $"realms/{Uri.EscapeDataString(options.Value.Realm)}/protocol/openid-connect/token";

    private string LogoutPath => $"realms/{Uri.EscapeDataString(options.Value.Realm)}/protocol/openid-connect/logout";

    private async Task<HttpResponseMessage> PostAsync(
        string path,
        IEnumerable<KeyValuePair<string, string>> fields,
        CancellationToken cancellationToken)
    {
        var client = options.Value;

        using var content = new FormUrlEncodedContent(
        [
            new(ClientIdField, client.ClientId),
            new(ClientSecretField, client.ClientSecret),
            .. fields
        ]);

        return await httpClientFactory.CreateClient(KeycloakHttp.ClientName).PostAsync(path, content, cancellationToken);
    }
}
