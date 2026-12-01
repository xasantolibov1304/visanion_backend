namespace Visanion.Modules.Users.Infrastructure.Identity;

using Visanion.Common.Application.Clock;

internal sealed class KeycloakServiceAccount(KeycloakTokenEndpoint tokenEndpoint, IDateTimeProvider dateTimeProvider)
    : IDisposable
{
    private static readonly TimeSpan RenewalMargin = TimeSpan.FromSeconds(30);

    private readonly SemaphoreSlim _lock = new(1, 1);
    private string? _accessToken;
    private DateTime _expiresOnUtc;

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (IsValid())
        {
            return _accessToken!;
        }

        await _lock.WaitAsync(cancellationToken);
        try
        {
            if (!IsValid())
            {
                await RenewAsync(cancellationToken);
            }

            return _accessToken!;
        }
        finally
        {
            _lock.Release();
        }
    }

    public void Dispose() => _lock.Dispose();

    private bool IsValid() => _accessToken is not null && dateTimeProvider.UtcNow < _expiresOnUtc;

    private async Task RenewAsync(CancellationToken cancellationToken)
    {
        using var response = await tokenEndpoint.ClientCredentialsAsync(cancellationToken);
        response.EnsureSuccessStatusCode();

        var token = await KeycloakHttp.ReadAsync<KeycloakTokenResponse>(response, cancellationToken);

        _accessToken = token.AccessToken;
        _expiresOnUtc = dateTimeProvider.UtcNow.AddSeconds(token.ExpiresIn) - RenewalMargin;
    }
}
