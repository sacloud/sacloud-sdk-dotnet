using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Sacloud.Sdk.Shared.Authentication;
using System.Net;
using System.Text;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// リクエストアダプターファクトリのテストです。
/// </summary>
[Collection("Profile environment")]
public class SacloudRequestAdapterFactoryTests
{
    /// <summary>
    /// currentまたはdefaultのプロファイルからアダプターを生成できることを確認します。
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \n")]
    [InlineData("production")]
    public async Task Create_UsesSelectedProfile(string? current)
    {
        await WithProfileDirectory(directory =>
        {
            var profileName = string.IsNullOrWhiteSpace(current) ? "default" : current;
            WriteProfile(directory, profileName);
            if (current is not null)
            {
                File.WriteAllText(Path.Combine(directory, "current"), current);
            }

            using var adapter = SacloudRequestAdapterFactory.Create(
                "apprun_shared", NullLoggerFactory.Instance);

            Assert.Equal("https://api.example.com/apprun", adapter.BaseUrl);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// ファイル読み込みより先に不正なサービス名を拒否することを確認します。
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_RejectsInvalidServiceNameBeforeLoadingProfile(string? serviceName)
    {
        await WithProfileDirectory(_ =>
        {
            var exception = Assert.Throws<ArgumentException>(() =>
                SacloudRequestAdapterFactory.Create(serviceName!));

            Assert.Equal("serviceName", exception.ParamName);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// 設定ファイルが見つからない場合の例外をスローすることを確認します。
    /// </summary>
    [Theory]
    [InlineData(null, "default")]
    [InlineData("production", "production")]
    public async Task Create_WithoutConfigurationFile_ThrowsFileNotFoundException(
        string? current,
        string expectedProfile)
    {
        await WithProfileDirectory(directory =>
        {
            if (current is not null)
            {
                WriteProfile(directory, "default");
                File.WriteAllText(Path.Combine(directory, "current"), current);
            }

            var exception = Assert.Throws<FileNotFoundException>(() =>
                SacloudRequestAdapterFactory.Create("apprun_shared"));

            Assert.Equal(Path.Combine(directory, expectedProfile, "config.yaml"), exception.FileName);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// 設定検証の例外をスローすることを確認します。
    /// </summary>
    [Theory]
    [InlineData("credentials:\n  access_token: test-token\n")]
    [InlineData("endpoints:\n  apprun_shared: invalid-url\n")]
    public async Task Create_WithInvalidConfiguration_ThrowsInvalidDataException(string yaml)
    {
        await WithProfileDirectory(directory =>
        {
            var profileDirectory = Path.Combine(directory, "default");
            Directory.CreateDirectory(profileDirectory);
            File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "version: 1\n" + yaml);

            Assert.Throws<InvalidDataException>(() =>
                SacloudRequestAdapterFactory.Create("apprun_shared"));
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// サービスendpointがない場合の例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public async Task Create_WithoutServiceEndpoint_ThrowsInvalidOperationException()
    {
        await WithProfileDirectory(directory =>
        {
            var profileDirectory = Path.Combine(directory, "default");
            Directory.CreateDirectory(profileDirectory);
            File.WriteAllText(Path.Combine(profileDirectory, "config.yaml"), "version: 1\n");

            var exception = Assert.Throws<InvalidOperationException>(() =>
                SacloudRequestAdapterFactory.Create("apprun_shared"));

            Assert.Contains("apprun_shared", exception.Message);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// 独自HTTPクライアントを通して、プロファイルに対応する認証で送信できることを確認します。
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Create_WithHttpClient_SendsRequestWithProfileAuthentication(bool hasApiKey)
    {
        await WithProfileDirectory(async directory =>
        {
            WriteProfile(directory, "default", hasApiKey
                ? "  access_token: test-token\n  access_token_secret: test-secret\n"
                : "");
            using var handler = new RecordingHandler();
            using var httpClient = new HttpClient(handler);
            using var adapter = SacloudRequestAdapterFactory.Create(
                "apprun_shared", httpClient: httpClient);
            var request = new RequestInformation
            {
                HttpMethod = Method.GET,
                URI = new Uri(adapter.BaseUrl + "/applications")
            };

            await adapter.SendNoContentAsync(request);

            Assert.Equal(new Uri("https://api.example.com/apprun/applications"), handler.RequestUri);
            var expectedAuthorization = hasApiKey
                ? "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("test-token:test-secret"))
                : null;
            Assert.Equal(expectedAuthorization, handler.Authorization);
        });
    }

    /// <summary>
    /// サービスプリンシパル設定にIAM endpointがなくてもアダプターを生成できることを確認します。
    /// </summary>
    [Fact]
    public async Task Create_WithServicePrincipalWithoutIamEndpoint_SetsBaseUrl()
    {
        await WithProfileDirectory(directory =>
        {
            WriteProfile(directory, "default",
                "  service_principal_id: principal-id\n" +
                "  service_principal_key_kid: key-id\n" +
                "  private_key: inline-key\n");

            using var adapter = SacloudRequestAdapterFactory.Create("apprun_shared");

            Assert.Equal("https://api.example.com/apprun", adapter.BaseUrl);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// 呼び出しごとにプロファイルを読み直すことを確認します。
    /// </summary>
    [Fact]
    public async Task Create_ReloadsProfileOnEachCall()
    {
        await WithProfileDirectory(directory =>
        {
            WriteProfile(directory, "default");
            using var first = SacloudRequestAdapterFactory.Create("apprun_shared");
            File.WriteAllText(
                Path.Combine(directory, "default", "config.yaml"),
                "version: 1\nendpoints:\n  apprun_shared: https://other.example.com/api\n");

            using var second = SacloudRequestAdapterFactory.Create("apprun_shared");

            Assert.Equal("https://api.example.com/apprun", first.BaseUrl);
            Assert.Equal("https://other.example.com/api", second.BaseUrl);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// Createで生成したアダプターがProfileRequestAdapterであることを確認します。
    /// </summary>
    [Fact]
    public async Task Create_ReturnsProfileRequestAdapter()
    {
        await WithProfileDirectory(directory =>
        {
            WriteProfile(directory, "default");

            using var adapter = SacloudRequestAdapterFactory.Create("apprun_shared");

            Assert.IsType<ProfileRequestAdapter>(adapter);
            return Task.CompletedTask;
        });
    }

    /// <summary>
    /// 一時プロファイル保存先を使用し、環境変数をテスト後に復元します。
    /// </summary>
    private static async Task WithProfileDirectory(Func<string, Task> test)
    {
        var directory = Directory.CreateTempSubdirectory("sacloud-adapter-tests-");
        var originalDirectory = Environment.GetEnvironmentVariable("SAKURA_PROFILE_DIR");
        try
        {
            Environment.SetEnvironmentVariable("SAKURA_PROFILE_DIR", directory.FullName);
            await test(directory.FullName);
        }
        finally
        {
            Environment.SetEnvironmentVariable("SAKURA_PROFILE_DIR", originalDirectory);
            directory.Delete(true);
        }
    }

    /// <summary>
    /// テスト用のプロファイルを保存します。
    /// </summary>
    private static void WriteProfile(string directory, string name, string credentials = "")
    {
        var profileDirectory = Path.Combine(directory, name);
        Directory.CreateDirectory(profileDirectory);
        File.WriteAllText(
            Path.Combine(profileDirectory, "config.yaml"),
            "version: 1\n" +
            (string.IsNullOrEmpty(credentials) ? "" : "credentials:\n" + credentials) +
            "endpoints:\n" +
            "  AppRun_Shared: https://api.example.com/apprun/\n");
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public string? Authorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            Authorization = request.Headers.Authorization?.ToString();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
        }
    }

    /// <summary>
    /// プロファイル環境変数を変更するテストと他のテストの並列実行を防ぎます。
    /// </summary>
    [CollectionDefinition("Profile environment", DisableParallelization = true)]
    public sealed class ProfileEnvironmentCollection
    {
    }
}
