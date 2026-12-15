using Sacloud.Sdk.Shared.Configuration;
using Sacloud.Sdk.Shared.Profiles;
using System.Reflection;
using System.Text.Json;

namespace Sacloud.Sdk.Shared.Tests.Configuration;

/// <summary>
/// SDK設定解決のテストです。
/// </summary>
public class SdkConfigurationResolverTests
{
    /// <summary>
    /// 現在のプロファイルから設定を読み込めることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesCurrentProfile()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var store = new ProfileStore(directory);
            WriteProfile(directory, "production", "profile-token", "profile-secret", "https://example.com/api/");
            File.WriteAllText(Path.Combine(directory, "current"), "production");

            var result = new SdkConfigurationResolver().Resolve(
                profileStore: store);

            Assert.Equal("production", result.ProfileName);
            Assert.Equal("profile-token", result.AccessToken);
            Assert.Equal("https://example.com/api", result.Endpoints["iam"]);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// プロファイル未指定時にdefaultプロファイルを選択することを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesDefaultProfileWhenNoProfileIsSelected()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var profileDirectory = Path.Combine(directory, "default");
            Directory.CreateDirectory(profileDirectory);
            File.WriteAllText(
                Path.Combine(profileDirectory, "config.yaml"),
                "version: 1\n" +
                "credentials:\n" +
                "  access_token: default-token\n" +
                "  access_token_secret: default-secret\n");

            var result = new SdkConfigurationResolver().Resolve(
                profileStore: new ProfileStore(directory));

            Assert.Equal("default", result.ProfileName);
            Assert.Equal("default-token", result.AccessToken);
            Assert.Equal("default-secret", result.AccessTokenSecret);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// YAML形式のプロファイルから認証情報とendpointを解決できることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesYamlProfile()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var profileDirectory = Path.Combine(directory, "production");
            var privateKeyPath = Path.Combine(directory, "missing.txt");
            Directory.CreateDirectory(profileDirectory);
            File.WriteAllText(
                Path.Combine(profileDirectory, "config.yaml"),
                "version: 1\n" +
                "credentials:\n" +
                "  access_token: yaml-token\n" +
                "  access_token_secret: yaml-secret\n" +
                "  service_principal_id: yaml-principal\n" +
                "  service_principal_key_kid: yaml-key-id\n" +
                "  private_key: yaml-private-key\n" +
                $"  private_key_path: {JsonSerializer.Serialize(privateKeyPath)}\n" +
                "endpoints:\n" +
                "  iam: https://example.com/api/\n");

            var store = new ProfileStore(directory);
            File.WriteAllText(Path.Combine(directory, "current"), "production");

            var result = new SdkConfigurationResolver().Resolve(
                profileStore: store);

            Assert.Equal("yaml-token", result.AccessToken);
            Assert.Equal("yaml-secret", result.AccessTokenSecret);
            Assert.Equal("yaml-principal", result.ServicePrincipalID);
            Assert.Equal("yaml-key-id", result.ServicePrincipalKeyKID);
            Assert.Equal("yaml-private-key", result.PrivateKey);
            Assert.Equal(privateKeyPath, result.PrivateKeyPEMPath);
            Assert.Equal("https://example.com/api", result.Endpoints["iam"]);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// プロファイルが存在しない場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenNoProfileExists()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            var exception = Assert.Throws<FileNotFoundException>(() =>
                new SdkConfigurationResolver().Resolve(
                    profileStore: new ProfileStore(directory)));

            Assert.Equal(Path.Combine(directory, "default", "config.yaml"), exception.FileName);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// currentファイルが未指定でdefaultプロファイルに設定ファイルがない場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenDefaultProfileHasNoConfigurationFile()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            Directory.CreateDirectory(Path.Combine(directory, "default"));

            var exception = Assert.Throws<FileNotFoundException>(() =>
                new SdkConfigurationResolver().Resolve(
                    profileStore: new ProfileStore(directory)));

            Assert.Equal(Path.Combine(directory, "default", "config.yaml"), exception.FileName);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// currentファイルで指定したプロファイルに設定ファイルがない場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenCurrentProfileHasNoConfigurationFile()
    {
        var directory = CreateTemporaryDirectory();
        try
        {
            WriteProfile(directory, "default", "default-token", "default-secret", "https://example.com/api");
            File.WriteAllText(Path.Combine(directory, "current"), "production");

            var exception = Assert.Throws<FileNotFoundException>(() =>
                new SdkConfigurationResolver().Resolve(
                    profileStore: new ProfileStore(directory)));

            Assert.Equal(Path.Combine(directory, "production", "config.yaml"), exception.FileName);
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }

    /// <summary>
    /// プロファイルのEndpoints値が文字列以外の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_RejectsNonStringProfileEndpoint()
    {
        var profileJson = "{\"Endpoints\":{\"IAM\":123}}";
        var profile = new Profile(
            "production",
            JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(profileJson),
            "unused");
        var method = typeof(SdkConfigurationResolver).GetMethod("GetProfileEndpoints", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);

        var exception = Assert.Throws<TargetInvocationException>(() =>
            method!.Invoke(null, new object[] { profile }));

        var innerException = Assert.IsType<InvalidDataException>(exception.InnerException);
        Assert.Equal("Endpointsの値は文字列で指定してください。: IAM", innerException.Message);
    }

    /// <summary>
    /// エンドポイント元データがnullの場合に設定を変更せず終了することを確認します。
    /// </summary>
    [Fact]
    public void AddEndpoints_LeavesTargetUnchangedWhenSourceIsNull()
    {
        var target = new Dictionary<string, string>
        {
            ["existing"] = "https://example.com"
        };
        var method = typeof(SdkConfigurationResolver).GetMethod("AddEndpoints", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.NotNull(method);

        method!.Invoke(null, new object?[] { target, null });

        Assert.Equal(new Dictionary<string, string>
        {
            ["existing"] = "https://example.com"
        }, target);
    }

    /// <summary>
    /// テスト用のプロファイルを作成します。
    /// </summary>
    /// <param name="directory">プロファイルディレクトリ</param>
    /// <param name="name">プロファイル名</param>
    /// <param name="accessToken">アクセストークン</param>
    /// <param name="accessTokenSecret">アクセストークンシークレット</param>
    /// <param name="endpoint">IAMのendpoint</param>
    /// <returns>作成したプロファイル</returns>
    private static void WriteProfile(
        string directory,
        string name,
        string accessToken,
        string accessTokenSecret,
        string endpoint)
    {
        var profileDirectory = Path.Combine(directory, name);
        Directory.CreateDirectory(profileDirectory);
        File.WriteAllText(
            Path.Combine(profileDirectory, "config.yaml"),
            "version: 1\n" +
            "credentials:\n" +
            $"  access_token: {accessToken}\n" +
            $"  access_token_secret: {accessTokenSecret}\n" +
            "endpoints:\n" +
            $"  iam: {endpoint}\n");
    }

    /// <summary>
    /// テスト用の一時ディレクトリを作成します。
    /// </summary>
    /// <returns>作成した一時ディレクトリのパス</returns>
    private static string CreateTemporaryDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"sacloud-configuration-{Path.GetRandomFileName()}");
        Directory.CreateDirectory(directory);
        return directory;
    }
}