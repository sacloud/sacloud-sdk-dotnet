using Sacloud.Sdk.Shared.Configuration;

namespace Sacloud.Sdk.Shared.Tests.Configuration;

/// <summary>
/// SDK設定検証のテストです。
/// </summary>
public class SdkConfigurationValidatorTests
{
    /// <summary>
    /// 認証情報がない設定を許容することを確認します。
    /// </summary>
    [Fact]
    public void Validate_AllowsConfigurationWithoutAuthentication()
    {
        var configuration = CreateConfiguration();

        SdkConfigurationValidator.Validate(configuration);
    }

    /// <summary>
    /// APIキーの片方だけを指定した設定を拒否することを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsIncompleteApiKey()
    {
        var configuration = CreateConfiguration(accessToken: "token");

        Assert.Throws<InvalidDataException>(() => SdkConfigurationValidator.Validate(configuration));
    }

    /// <summary>
    /// APIキーとサービスプリンシパルの併用を許容することを確認します。
    /// </summary>
    [Fact]
    public void Validate_AllowsMultipleAuthenticationMethods()
    {
        var configuration = CreateConfiguration(
            accessToken: "token",
            accessTokenSecret: "secret",
            servicePrincipalId: "principal",
            servicePrincipalKeyId: "key-id",
            privateKey: "key");

        SdkConfigurationValidator.Validate(configuration);
    }

    /// <summary>
    /// nullの設定を拒否することを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsNullConfiguration()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => SdkConfigurationValidator.Validate(null!));

        Assert.Equal("configuration", exception.ParamName);
    }

    /// <summary>
    /// サービスプリンシパル設定が不足している場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsIncompleteServicePrincipalSettings()
    {
        var configuration = CreateConfiguration(servicePrincipalId: "principal");

        var exception = Assert.Throws<InvalidDataException>(() => SdkConfigurationValidator.Validate(configuration));

        Assert.Equal("service_principal_idとservice_principal_key_kidの両方、およびprivate_key_pathまたはprivate_keyのどちらか一方を指定してください。", exception.Message);
    }

    /// <summary>
    /// 秘密鍵パスにディレクトリを指定した場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Validate_WithDirectoryPrivateKeyPath_RejectsDirectory()
    {
        var directoryPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(directoryPath);

        try
        {
            var configuration = CreateConfiguration(
                servicePrincipalId: "principal",
                servicePrincipalKeyId: "key-id",
                privateKeyPemPath: directoryPath);

            var exception = Assert.Throws<InvalidDataException>(() => SdkConfigurationValidator.Validate(configuration));

            Assert.Equal("秘密鍵パスにはファイルを指定してください。", exception.Message);
        }
        finally
        {
            Directory.Delete(directoryPath, true);
        }
    }

    /// <summary>
    /// 秘密鍵ファイルが存在しない設定を拒否することを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsMissingPrivateKeyFile()
    {
        var configuration = CreateConfiguration(
            servicePrincipalId: "principal",
            servicePrincipalKeyId: "key-id",
            privateKeyPemPath: Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));

        Assert.Throws<FileNotFoundException>(() => SdkConfigurationValidator.Validate(configuration));
    }

    /// <summary>
    /// 秘密鍵パスの先頭にある~をホームディレクトリへ展開することを確認します。
    /// </summary>
    [Fact]
    public void Validate_ExpandsHomeDirectoryInPrivateKeyPath()
    {
        var homeDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var fileName = Path.GetRandomFileName();
        var keyPath = Path.Combine(homeDirectory, fileName);
        File.WriteAllText(keyPath, "test");

        try
        {
            var configuration = CreateConfiguration(
                servicePrincipalId: "principal",
                servicePrincipalKeyId: "key-id",
                privateKeyPemPath: $"~{Path.AltDirectorySeparatorChar}{fileName}");

            SdkConfigurationValidator.Validate(configuration);
        }
        finally
        {
            File.Delete(keyPath);
        }
    }

    /// <summary>
    /// インライン秘密鍵がある場合は秘密鍵パスを検証しないことを確認します。
    /// </summary>
    [Fact]
    public void Validate_IgnoresPrivateKeyPathWhenInlineKeyIsProvided()
    {
        var configuration = CreateConfiguration(
            servicePrincipalId: "principal",
            servicePrincipalKeyId: "key-id",
            privateKeyPemPath: Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()),
            privateKey: "inline-key");

        SdkConfigurationValidator.Validate(configuration);
    }

    /// <summary>
    /// エンドポイントのサービス名が空白の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsBlankEndpointServiceName()
    {
        var configuration = CreateConfiguration(new Dictionary<string, string>
        {
            [" "] = "https://example.com"
        });

        var exception = Assert.Throws<InvalidDataException>(() => SdkConfigurationValidator.Validate(configuration));

        Assert.Equal("エンドポイントのサービス名を指定してください。", exception.Message);
    }

    /// <summary>
    /// HTTPとHTTPS以外のエンドポイントを拒否することを確認します。
    /// </summary>
    [Fact]
    public void Validate_RejectsNonHttpEndpoint()
    {
        var configuration = CreateConfiguration(new Dictionary<string, string>
        {
            ["iam"] = "file:///tmp/iam"
        });

        Assert.Throws<InvalidDataException>(() => SdkConfigurationValidator.Validate(configuration));
    }

    /// <summary>
    /// テスト用の設定を作成します。
    /// </summary>
    private static SdkConfiguration CreateConfiguration(
        IDictionary<string, string>? endpoints = null,
        string? accessToken = null,
        string? accessTokenSecret = null,
        string? servicePrincipalId = null,
        string? servicePrincipalKeyId = null,
        string? privateKeyPemPath = null,
        string? privateKey = null)
    {
        return new SdkConfiguration(
            "profile",
            accessToken,
            accessTokenSecret,
            servicePrincipalId,
            servicePrincipalKeyId,
            privateKeyPemPath,
            privateKey,
            endpoints ?? new Dictionary<string, string>());
    }
}