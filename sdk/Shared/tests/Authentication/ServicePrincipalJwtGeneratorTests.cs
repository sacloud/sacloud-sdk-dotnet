using Microsoft.IdentityModel.Tokens;
using Sacloud.Sdk.Shared.Authentication;
using Sacloud.Sdk.Shared.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// サービスプリンシパルJWT生成のテストです。
/// </summary>
public class ServicePrincipalJwtGeneratorTests
{
    private const string TokenEndpoint = "https://secure.sakura.ad.jp/cloud/api/iam/1.0/service-principals/oauth2/token";

    /// <summary>
    /// サービスプリンシパル設定からJWTを生成できることを確認します。
    /// </summary>
    [Fact]
    public void Generate_CreatesExpectedHeaderAndClaims()
    {
        using var rsa = RSA.Create(2048);
        var issuedAt = new DateTimeOffset(2026, 9, 7, 0, 0, 0, TimeSpan.Zero);
        var configuration = CreateConfiguration(ToPem(rsa));

        var jwt = ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint, issuedAt);
        var parsed = new JwtSecurityTokenHandler().ReadJwtToken(jwt);

        Assert.Equal("RS256", parsed.Header["alg"]);
        Assert.Equal("key-id", parsed.Header["kid"]);
        Assert.Equal("principal-id", parsed.Issuer);
        Assert.Equal(TokenEndpoint, parsed.Audiences.Single());
        Assert.Equal(issuedAt.ToUnixTimeSeconds(), long.Parse(parsed.Claims.Single(claim => claim.Type == "iat").Value));
        Assert.Equal(issuedAt.AddSeconds(-60).ToUnixTimeSeconds(), new DateTimeOffset(parsed.ValidFrom).ToUnixTimeSeconds());
        Assert.Equal(issuedAt.AddMinutes(5).ToUnixTimeSeconds(), new DateTimeOffset(parsed.ValidTo).ToUnixTimeSeconds());
    }

    /// <summary>
    /// 生成したJWTを対応する公開鍵で検証できることを確認します。
    /// </summary>
    [Fact]
    public void Generate_CreatesVerifiableSignature()
    {
        using var rsa = RSA.Create(2048);
        var configuration = CreateConfiguration(ToPem(rsa));
        var jwt = ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint);
        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new RsaSecurityKey(rsa),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = false
        };

        new JwtSecurityTokenHandler().ValidateToken(jwt, validationParameters, out _);
        var subjectClaim = new JwtSecurityTokenHandler().ReadJwtToken(jwt).Claims.Single(claim => claim.Type == "sub");

        Assert.Equal("principal-id", subjectClaim.Value);
    }

    /// <summary>
    /// 秘密鍵ファイルからJWTを生成できることを確認します。
    /// </summary>
    [Fact]
    public void Generate_ReadsPrivateKeyFromFile()
    {
        using var rsa = RSA.Create(2048);
        var directory = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"sacloud-jwt-{Path.GetRandomFileName()}"));
        var keyPath = Path.Combine(directory.FullName, "sample.txt");
        File.WriteAllText(keyPath, ToPem(rsa));

        try
        {
            var configuration = new SdkConfiguration(
                "profile",
                null,
                null,
                "principal-id",
                "key-id",
                keyPath,
                null,
                new Dictionary<string, string>());

            Assert.NotEmpty(ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint));
        }
        finally
        {
            directory.Delete(true);
        }
    }

    /// <summary>
    /// ホームディレクトリ表記の秘密鍵パスからJWTを生成できることを確認します。
    /// </summary>
    [Fact]
    public void Generate_ReadsPrivateKeyFromHomeDirectoryPath()
    {
        using var rsa = RSA.Create(2048);
        var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var directory = Directory.CreateDirectory(Path.Combine(homeDirectory, $"sacloud-jwt-{Path.GetRandomFileName()}"));
        var keyPath = Path.Combine(directory.FullName, "sample.txt");
        File.WriteAllText(keyPath, ToPem(rsa));

        try
        {
            var configuration = new SdkConfiguration(
                "profile",
                null,
                null,
                "principal-id",
                "key-id",
                $"~{Path.AltDirectorySeparatorChar}{Path.GetFileName(directory.FullName)}{Path.DirectorySeparatorChar}sample.txt",
                null,
                new Dictionary<string, string>());

            Assert.NotEmpty(ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint));
        }
        finally
        {
            directory.Delete(true);
        }
    }

    /// <summary>
    /// nullの設定を拒否することを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsNullConfiguration()
    {
        Assert.Throws<ArgumentNullException>(() => ServicePrincipalJwtGenerator.Generate(null!, TokenEndpoint));
    }

    /// <summary>
    /// nullのトークンエンドポイントを拒否することを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsNullTokenEndpoint()
    {
        var configuration = CreateConfiguration("unused");

        var exception = Assert.Throws<ArgumentNullException>(() =>
            ServicePrincipalJwtGenerator.Generate(configuration, null!));

        Assert.Equal("tokenEndpoint", exception.ParamName);
    }

    /// <summary>
    /// トークンエンドポイントが空白の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsBlankTokenEndpoint()
    {
        using var rsa = RSA.Create(2048);
        var configuration = CreateConfiguration(ToPem(rsa));

        var exception = Assert.Throws<ArgumentException>(() => ServicePrincipalJwtGenerator.Generate(configuration, "   "));

        Assert.Equal("tokenEndpoint", exception.ParamName);
    }

    /// <summary>
    /// HTTPS以外の絶対URIをトークンエンドポイントとして拒否することを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsHttpTokenEndpoint()
    {
        using var rsa = RSA.Create(2048);
        var configuration = CreateConfiguration(ToPem(rsa));

        var exception = Assert.Throws<ArgumentException>(() =>
            ServicePrincipalJwtGenerator.Generate(configuration, "http://example.com/token"));

        Assert.Equal("tokenEndpoint", exception.ParamName);
    }

    /// <summary>
    /// 秘密鍵情報が不足している場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsMissingPrivateKeyConfiguration()
    {
        var configuration = new SdkConfiguration(
            "profile",
            null,
            null,
            "principal-id",
            "key-id",
            null,
            null,
            new Dictionary<string, string>());

        var exception = Assert.Throws<InvalidOperationException>(() => ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint));

        Assert.Equal("PrivateKeyまたはPrivateKeyPEMPathが必要です。", exception.Message);
    }

    /// <summary>
    /// サービスプリンシパル設定が不足している場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsIncompleteConfiguration()
    {
        var configuration = new SdkConfiguration(
            "profile",
            null,
            null,
            "principal-id",
            null,
            null,
            null,
            new Dictionary<string, string>());

        Assert.Throws<InvalidOperationException>(() => ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint));
    }

    /// <summary>
    /// 秘密鍵を含まないPEMを指定した場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Generate_RejectsPemWithoutPrivateKey()
    {
        using var rsa = RSA.Create(2048);
        var base64 = Convert.ToBase64String(rsa.ExportSubjectPublicKeyInfo());
        var publicKeyPem = $"-----BEGIN PUBLIC KEY-----\n{base64}\n-----END PUBLIC KEY-----";
        var configuration = CreateConfiguration(publicKeyPem);

        var exception = Assert.Throws<InvalidDataException>(() => ServicePrincipalJwtGenerator.Generate(configuration, TokenEndpoint));

        Assert.Equal("指定されたPEMには、対応する形式のRSA秘密鍵が含まれていません。", exception.Message);
    }

    /// <summary>
    /// テスト用のサービスプリンシパル設定を作成します。
    /// </summary>
    private static SdkConfiguration CreateConfiguration(string privateKey)
    {
        return new SdkConfiguration(
            "profile",
            null,
            null,
            "principal-id",
            "key-id",
            null,
            privateKey,
            new Dictionary<string, string>());
    }

    /// <summary>
    /// RSA秘密鍵をテスト用のPEM文字列へ変換します。
    /// </summary>
    private static string ToPem(RSA rsa)
    {
        var base64 = Convert.ToBase64String(rsa.ExportPkcs8PrivateKey());
        return $"-----BEGIN PRIVATE KEY-----\n{base64}\n-----END PRIVATE KEY-----";
    }
}
