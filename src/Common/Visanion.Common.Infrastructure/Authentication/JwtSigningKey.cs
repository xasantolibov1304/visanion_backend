namespace Visanion.Common.Infrastructure.Authentication;

using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;

public sealed class JwtSigningKey
{
    private JwtSigningKey(ECDsaSecurityKey key)
    {
        Key = key;
        Credentials = new SigningCredentials(key, SecurityAlgorithms.EcdsaSha256);
    }

    public SecurityKey Key { get; }

    public SigningCredentials Credentials { get; }

    public static JwtSigningKey FromPem(string pem)
    {
        var ecdsa = ECDsa.Create();
        try
        {
            ecdsa.ImportFromPem(pem);
        }
        catch (ArgumentException exception)
        {
            ecdsa.Dispose();
            throw new InvalidOperationException("Authentication:SigningKey is not a valid PEM encoded EC private key", exception);
        }

        if (ecdsa.KeySize != 256)
        {
            ecdsa.Dispose();
            throw new InvalidOperationException("Authentication:SigningKey must be a P-256 key");
        }

        var key = new ECDsaSecurityKey(ecdsa);
        key.KeyId = Base64UrlEncoder.Encode(key.ComputeJwkThumbprint());

        return new JwtSigningKey(key);
    }
}
