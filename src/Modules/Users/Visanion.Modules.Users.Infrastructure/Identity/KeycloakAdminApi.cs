namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

internal sealed class KeycloakAdminApi(
    IHttpClientFactory httpClientFactory,
    KeycloakServiceAccount serviceAccount,
    IOptions<KeycloakOptions> options)
{
    private const string BearerScheme = "Bearer";

    public async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string path,
        CancellationToken cancellationToken,
        HttpContent? content = null)
    {
        var accessToken = await serviceAccount.GetAccessTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(method, $"admin/realms/{Uri.EscapeDataString(options.Value.Realm)}/{path}");
        request.Headers.Authorization = new AuthenticationHeaderValue(BearerScheme, accessToken);
        request.Content = content;

        return await httpClientFactory.CreateClient(KeycloakHttp.ClientName).SendAsync(request, cancellationToken);
    }
}
