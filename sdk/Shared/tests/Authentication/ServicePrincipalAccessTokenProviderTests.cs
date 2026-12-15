using Sacloud.Sdk.Shared.Authentication;
using Sacloud.Sdk.Shared.Configuration;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// サービスプリンシパルアクセストークンプロバイダーのテストです。
/// </summary>
public class ServicePrincipalAccessTokenProviderTests
{
    /// <summary>
    /// 有効なアクセストークンをプロバイダー内メモリから再利用することを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_UsesMemoryCache()
    {
        using var rsa = RSA.Create(2048);
        var handler = new TokenResponseHandler("cached-token");
        using var httpClient = new HttpClient(handler);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            httpClient,
            allowedHosts: new[] { "api.example.com" });

        var first = await provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/resources"));
        var second = await provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/resources"));

        Assert.Equal("cached-token", first);
        Assert.Equal(first, second);
        Assert.Equal(1, handler.RequestCount);
        Assert.Equal(
            "https://secure.sakura.ad.jp/cloud/api/iam/1.0/service-principals/oauth2/token",
            handler.LastRequestUri?.AbsoluteUri);
    }

    /// <summary>
    /// 同時呼び出しのトークン取得を一つにまとめることを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_SerializesConcurrentRefreshes()
    {
        using var rsa = RSA.Create(2048);
        var handler = new TokenResponseHandler("concurrent-token", TimeSpan.FromMilliseconds(50));
        using var httpClient = new HttpClient(handler);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            httpClient,
            allowedHosts: new[] { "api.example.com" });

        var tasks = new[]
        {
            provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/one")),
            provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/two")),
            provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/three"))
        };

        var tokens = await Task.WhenAll(tasks);

        Assert.All(tokens, token => Assert.Equal("concurrent-token", token));
        Assert.Equal(1, handler.RequestCount);
    }

    /// <summary>
    /// URIがnullの場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_RejectsNullUri()
    {
        using var rsa = RSA.Create(2048);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            allowedHosts: new[] { "api.example.com" });

        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() =>
            provider.GetAuthorizationTokenAsync(null!));

        Assert.Equal("uri", exception.ParamName);
    }

    /// <summary>
    /// AllowedHostsValidatorが指定ホストを判定できることを確認します。
    /// </summary>
    [Fact]
    public void AllowedHostsValidator_UsesConfiguredHosts()
    {
        using var rsa = RSA.Create(2048);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            allowedHosts: new[] { "api.example.com" });

        Assert.NotNull(provider.AllowedHostsValidator);
        Assert.True(provider.AllowedHostsValidator.IsUrlHostValid(new Uri("https://api.example.com/resources")));
        Assert.False(provider.AllowedHostsValidator.IsUrlHostValid(new Uri("https://other.example.com/resources")));
    }

    /// <summary>
    /// 許可ホスト一覧が空の場合にプロバイダーの生成を拒否することを確認します。
    /// </summary>
    [Fact]
    public void Constructor_RejectsEmptyAllowedHosts()
    {
        using var rsa = RSA.Create(2048);

        var exception = Assert.Throws<ArgumentException>(() =>
            new ServicePrincipalAccessTokenProvider(CreateConfiguration(ToPem(rsa))));

        Assert.Equal("allowedHosts", exception.ParamName);
    }

    /// <summary>
    /// 許可外ホストへのトークン提供を拒否することを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_RejectsDisallowedHost()
    {
        using var rsa = RSA.Create(2048);
        var handler = new TokenResponseHandler("cached-token");
        using var httpClient = new HttpClient(handler);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            httpClient,
            allowedHosts: new[] { "api.example.com" });

        await provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/resources"));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            provider.GetAuthorizationTokenAsync(new Uri("https://other.example.com/resources")));

        Assert.Equal(1, handler.RequestCount);
    }

    /// <summary>
    /// HTTPS以外の送信先を拒否することを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_RejectsHttpUri()
    {
        using var rsa = RSA.Create(2048);
        var handler = new TokenResponseHandler("unused-token");
        using var httpClient = new HttpClient(handler);
        using var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            httpClient,
            allowedHosts: new[] { "api.example.com" });

        await Assert.ThrowsAsync<ArgumentException>(() =>
            provider.GetAuthorizationTokenAsync(new Uri("http://api.example.com/resources")));

        Assert.Equal(0, handler.RequestCount);
    }

    /// <summary>
    /// Dispose後のトークン取得を拒否することを確認します。
    /// </summary>
    [Fact]
    public async Task GetAuthorizationTokenAsync_RejectsDisposedProvider()
    {
        using var rsa = RSA.Create(2048);
        var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            allowedHosts: new[] { "api.example.com" });
        provider.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() =>
            provider.GetAuthorizationTokenAsync(new Uri("https://api.example.com/resources")));
    }

    /// <summary>
    /// Dispose後も進行中の要求は完了し、それ以降の要求は拒否されることを確認します。
    /// </summary>
    [Fact]
    public async Task Dispose_AllowsInFlightRequestAndRejectsFutureRequests()
    {
        using var rsa = RSA.Create(2048);
        var handler = new BlockingTokenResponseHandler("in-flight-token");
        using var httpClient = new HttpClient(handler);
        var provider = new ServicePrincipalAccessTokenProvider(
            CreateConfiguration(ToPem(rsa)),
            httpClient,
            allowedHosts: new[] { "api.example.com" });
        var uri = new Uri("https://api.example.com/resources");

        var inFlightRequest = provider.GetAuthorizationTokenAsync(uri);
        await handler.RequestStarted;
        provider.Dispose();
        handler.CompleteRequest();

        Assert.Equal("in-flight-token", await inFlightRequest);
        await Assert.ThrowsAsync<ObjectDisposedException>(() => provider.GetAuthorizationTokenAsync(uri));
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

    /// <summary>
    /// トークン発行APIの応答を模擬し、リクエスト回数を記録するHTTPハンドラーです。
    /// </summary>
    private sealed class TokenResponseHandler : HttpMessageHandler
    {
        private readonly string accessToken;
        private readonly TimeSpan delay;
        private int requestCount;

        /// <summary>
        /// 固定アクセストークンを返すHTTPハンドラーを初期化します。
        /// </summary>
        public TokenResponseHandler(string accessToken, TimeSpan delay = default)
        {
            this.accessToken = accessToken;
            this.delay = delay;
        }

        /// <summary>
        /// 受信したリクエスト数を取得します。
        /// </summary>
        public int RequestCount => requestCount;

        /// <summary>
        /// 最後に受信したリクエストのURIを取得します。
        /// </summary>
        public Uri? LastRequestUri { get; private set; }

        /// <summary>
        /// 固定のトークンレスポンスを返します。
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestUri = request.RequestUri;
            Interlocked.Increment(ref requestCount);
            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, cancellationToken);
            }

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    $"{{\"access_token\":\"{accessToken}\",\"expires_in\":3600,\"token_type\":\"Bearer\"}}",
                    Encoding.UTF8,
                    "application/json")
            };
        }
    }

    private sealed class BlockingTokenResponseHandler : HttpMessageHandler
    {
        private readonly string accessToken;
        private readonly TaskCompletionSource requestStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource requestReleased = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public BlockingTokenResponseHandler(string accessToken)
        {
            this.accessToken = accessToken;
        }

        public Task RequestStarted => requestStarted.Task;

        public void CompleteRequest()
        {
            requestReleased.TrySetResult();
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            requestStarted.TrySetResult();
            await requestReleased.Task.WaitAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    $"{{\"access_token\":\"{accessToken}\",\"expires_in\":3600,\"token_type\":\"Bearer\"}}",
                    Encoding.UTF8,
                    "application/json")
            };
        }
    }
}
