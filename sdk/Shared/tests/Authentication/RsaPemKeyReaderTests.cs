using Org.BouncyCastle.Crypto.Parameters;
using Sacloud.Sdk.Shared.Authentication;
using System.Security.Cryptography;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// PEM形式のRSA秘密鍵読み込みを検証します。
/// </summary>
public class RsaPemKeyReaderTests
{
    /// <summary>
    /// PKCS#8形式のRSA秘密鍵を読み込めることを確認します。
    /// </summary>
    [Fact]
    public void ReadPrivateKey_ReadsPkcs8PrivateKey()
    {
        using var rsa = RSA.Create(2048);
        var privateKey = RsaPemKeyReader.ReadPrivateKey(ToPem(
            rsa.ExportPkcs8PrivateKey(),
            "PRIVATE KEY"));

        AssertMatches(privateKey, rsa.ExportParameters(false));
    }

    /// <summary>
    /// PKCS#1形式のRSA秘密鍵を読み込めることを確認します。
    /// </summary>
    [Fact]
    public void ReadPrivateKey_ReadsPkcs1PrivateKey()
    {
        using var rsa = RSA.Create(2048);
        var privateKey = RsaPemKeyReader.ReadPrivateKey(ToPem(
            rsa.ExportRSAPrivateKey(),
            "RSA PRIVATE KEY"));

        AssertMatches(privateKey, rsa.ExportParameters(false));
    }

    /// <summary>
    /// RSA公開鍵を秘密鍵として読み込めないことを確認します。
    /// </summary>
    [Fact]
    public void ReadPrivateKey_RejectsPublicKey()
    {
        using var rsa = RSA.Create(2048);
        var pem = ToPem(rsa.ExportSubjectPublicKeyInfo(), "PUBLIC KEY");

        var exception = Assert.Throws<InvalidDataException>(() =>
            RsaPemKeyReader.ReadPrivateKey(pem));

        Assert.Equal("指定されたPEMには、対応する形式のRSA秘密鍵が含まれていません。", exception.Message);
    }

    private static void AssertMatches(
        RsaPrivateCrtKeyParameters privateKey,
        RSAParameters publicKey)
    {
        Assert.Equal(publicKey.Modulus, privateKey.Modulus.ToByteArrayUnsigned());
        Assert.Equal(publicKey.Exponent, privateKey.PublicExponent.ToByteArrayUnsigned());
    }

    private static string ToPem(byte[] key, string label)
    {
        var base64 = Convert.ToBase64String(key);
        return $"-----BEGIN {label}-----\n{base64}\n-----END {label}-----";
    }
}
