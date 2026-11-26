namespace Visanion.Common.Tests.Fakes;

using System.Security.Cryptography;

public static class TestSigningKeys
{
    public static string CreatePem()
    {
        using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);

        return key.ExportPkcs8PrivateKeyPem();
    }
}
