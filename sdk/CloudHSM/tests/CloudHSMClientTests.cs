using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Kiota.Abstractions;
using NSubstitute;
using Sacloud.Sdk.CloudHSM;

namespace Sacloud.Sdk.CloudHSM.Tests;

/// <summary>
/// CloudHSMClientのテスト
/// </summary>
public class CloudHSMClientTests
{

    /// <summary>
    /// コンストラクタがIRequestAdapterを受け取って正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithValidRequestAdapter_InitializesSuccessfully()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";

        var client = new CloudHSMClient(requestAdapter);

        Assert.NotNull(client);
    }

    /// <summary>
    /// コンストラクタがBaseUrlを設定することを確認
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Constructor_SetsDefaultBaseUrl_WhenBaseUrlIsEmpty(string? initialBaseUrl)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = initialBaseUrl!;

        var client = new TestCloudHSMClient(requestAdapter);

        AssertEndpoint(client, requestAdapter, "https://secure.sakura.ad.jp/cloud/zone/is1a/api/cloud/1.1");
    }

    /// <summary>
    /// コンストラクタが既存のBaseUrlを保持することを確認
    /// </summary>
    [Fact]
    public void Constructor_PreservesExistingBaseUrl_WhenBaseUrlIsNotEmpty()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        var customBaseUrl = "https://custom.api.example.com";
        requestAdapter.BaseUrl = customBaseUrl;

        var client = new TestCloudHSMClient(requestAdapter);

        AssertEndpoint(client, requestAdapter, customBaseUrl);
    }

    /// <summary>
    /// Cloudhsmプロパティが正しくCloudhsmRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Cloudhsm_ReturnsCloudhsmRequestBuilder()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";

        var client = new CloudHSMClient(requestAdapter);

        var builder = client.Cloudhsm;

        Assert.NotNull(builder);
        Assert.IsType<global::Sacloud.Sdk.CloudHSM.Cloudhsm.CloudhsmRequestBuilder>(builder);
    }

    /// <summary>
    /// Cloudhsmプロパティが毎回新しいインスタンスを返すことを確認
    /// </summary>
    [Fact]
    public void Cloudhsm_ReturnsNewInstance_OnEachAccess()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";

        var client = new CloudHSMClient(requestAdapter);

        var builder1 = client.Cloudhsm;
        var builder2 = client.Cloudhsm;

        Assert.NotSame(builder1, builder2);
    }

    /// <summary>
    /// コンストラクタがloggerFactory未指定でも正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithNullLoggerFactory_InitializesSuccessfully()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";

        var client = new CloudHSMClient(requestAdapter, null);

        Assert.NotNull(client);
        Assert.NotNull(client.Cloudhsm);
    }

    /// <summary>
    /// コンストラクタが明示的なloggerFactoryを受け取って正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithExplicitLoggerFactory_InitializesSuccessfully()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";

        var client = new CloudHSMClient(requestAdapter, NullLoggerFactory.Instance);

        Assert.NotNull(client);
        Assert.NotNull(client.Cloudhsm);
    }

    /// <summary>
    /// クライアントに指定したLoggerFactoryがCloudhsmRequestBuilderで使用されることを確認
    /// </summary>
    [Fact]
    public void Cloudhsm_PropagatesLoggerFactory()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";
        var loggerFactory = Substitute.For<ILoggerFactory>();
        loggerFactory.CreateLogger(Arg.Any<string>()).Returns(Substitute.For<ILogger>());
        var client = new CloudHSMClient(requestAdapter, loggerFactory);

        _ = client.Cloudhsm;

        loggerFactory.Received(1).CreateLogger(typeof(global::Sacloud.Sdk.CloudHSM.Cloudhsm.CloudhsmRequestBuilder).FullName!);
        loggerFactory.Received(1).CreateLogger(Arg.Any<string>());
    }

    /// <summary>
    /// 各ゾーンのBaseUrl、パスパラメーター、構築URIが一致することを確認
    /// </summary>
    [Theory]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1a, "https://secure.sakura.ad.jp/cloud/zone/is1a/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1b, "https://secure.sakura.ad.jp/cloud/zone/is1b/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1c, "https://secure.sakura.ad.jp/cloud/zone/is1c/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1a, "https://secure.sakura.ad.jp/cloud/zone/tk1a/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1b, "https://secure.sakura.ad.jp/cloud/zone/tk1b/api/cloud/1.1")]
    public void Constructor_WithZone_SetsBaseUrlPathParametersAndRequestUri(CloudHSMClient.SakuraCloudZone zone, string expectedUrl)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = string.Empty;

        var client = new TestCloudHSMClient(requestAdapter, zone);

        AssertEndpoint(client, requestAdapter, expectedUrl);
    }

    /// <summary>
    /// 各ゾーンの明示指定が設定済みのBaseUrlを上書きすることを確認
    /// </summary>
    [Theory]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1a, "https://secure.sakura.ad.jp/cloud/zone/is1a/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1b, "https://secure.sakura.ad.jp/cloud/zone/is1b/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1c, "https://secure.sakura.ad.jp/cloud/zone/is1c/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1a, "https://secure.sakura.ad.jp/cloud/zone/tk1a/api/cloud/1.1")]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1b, "https://secure.sakura.ad.jp/cloud/zone/tk1b/api/cloud/1.1")]
    public void Constructor_WithZone_OverridesExistingBaseUrl(CloudHSMClient.SakuraCloudZone zone, string expectedUrl)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://custom.api.example.com";

        var client = new TestCloudHSMClient(requestAdapter, zone);

        AssertEndpoint(client, requestAdapter, expectedUrl);
    }

    /// <summary>
    /// 未定義ゾーンはアダプターやロガーを使用する前に例外となることを確認
    /// </summary>
    [Theory]
    [InlineData(-1)]
    [InlineData(999)]
    [InlineData(int.MaxValue)]
    public void Constructor_WithUnsupportedZone_ThrowsBeforeUsingAdapter(int zone)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        const string customBaseUrl = "https://custom.api.example.com";
        requestAdapter.BaseUrl = customBaseUrl;
        requestAdapter.ClearReceivedCalls();
        var loggerFactory = Substitute.For<ILoggerFactory>();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CloudHSMClient(requestAdapter, (CloudHSMClient.SakuraCloudZone)zone, loggerFactory));

        Assert.Equal("zone", exception.ParamName);
        Assert.Equal((CloudHSMClient.SakuraCloudZone)zone, exception.ActualValue);
        Assert.Empty(requestAdapter.ReceivedCalls());
        Assert.Empty(loggerFactory.ReceivedCalls());
        Assert.Equal(customBaseUrl, requestAdapter.BaseUrl);
    }

    /// <summary>
    /// nullアダプターはゾーンの解決やロガーの使用より前に例外となることを確認
    /// </summary>
    [Theory]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1a)]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1b)]
    [InlineData(CloudHSMClient.SakuraCloudZone.Is1c)]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1a)]
    [InlineData(CloudHSMClient.SakuraCloudZone.Tk1b)]
    [InlineData((CloudHSMClient.SakuraCloudZone)999)]
    public void Constructor_WithZoneNullRequestAdapter_ThrowsArgumentNullException(CloudHSMClient.SakuraCloudZone zone)
    {
        var loggerFactory = Substitute.For<ILoggerFactory>();

        var exception = Assert.Throws<ArgumentNullException>(() => new CloudHSMClient(null!, zone, loggerFactory));

        Assert.Equal("requestAdapter", exception.ParamName);
        Assert.Empty(loggerFactory.ReceivedCalls());
    }

    /// <summary>
    /// ゾーン指定時もロガーの省略と明示的なnullが利用できることを確認
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Constructor_WithZoneAndNullLoggerFactory_InitializesSuccessfully(bool explicitNull)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();

        var client = explicitNull
            ? new CloudHSMClient(requestAdapter, CloudHSMClient.SakuraCloudZone.Is1c, null)
            : new CloudHSMClient(requestAdapter, CloudHSMClient.SakuraCloudZone.Is1c);

        Assert.Equal(
            new Uri("https://secure.sakura.ad.jp/cloud/zone/is1c/api/cloud/1.1/cloudhsm/cloudhsms"),
            client.Cloudhsm.Cloudhsms.ToGetRequestInformation().URI);
    }

    /// <summary>
    /// ゾーン指定時も同じLoggerFactoryが子のRequestBuilderに引き渡されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithZone_PropagatesLoggerFactory()
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        var loggerFactory = Substitute.For<ILoggerFactory>();
        loggerFactory.CreateLogger(Arg.Any<string>()).Returns(Substitute.For<ILogger>());
        var client = new CloudHSMClient(requestAdapter, CloudHSMClient.SakuraCloudZone.Is1c, loggerFactory);

        _ = client.Cloudhsm.Cloudhsms.ToGetRequestInformation();

        loggerFactory.Received(1).CreateLogger(typeof(global::Sacloud.Sdk.CloudHSM.Cloudhsm.CloudhsmRequestBuilder).FullName!);
        loggerFactory.Received(1).CreateLogger(typeof(global::Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.CloudhsmsRequestBuilder).FullName!);
        loggerFactory.Received(2).CreateLogger(Arg.Any<string>());
    }

    /// <summary>
    /// 実際の生成コードが構築するURIとクライアントの設定を確認
    /// </summary>
    private static void AssertEndpoint(TestCloudHSMClient client, IRequestAdapter requestAdapter, string expectedUrl)
    {
        Assert.Equal(expectedUrl, requestAdapter.BaseUrl);
        Assert.True(client.ExposedPathParameters.TryGetValue("baseurl", out var baseUrl));
        Assert.Equal(expectedUrl, baseUrl);
        Assert.Equal(new Uri($"{expectedUrl}/cloudhsm/cloudhsms"), client.Cloudhsm.Cloudhsms.ToGetRequestInformation().URI);
    }

    private sealed class TestCloudHSMClient : CloudHSMClient
    {
        /// <summary>
        /// 既存のコンストラクターで初期化
        /// </summary>
        public TestCloudHSMClient(IRequestAdapter requestAdapter)
            : base(requestAdapter)
        {
        }

        /// <summary>
        /// ゾーン指定コンストラクターで初期化
        /// </summary>
        public TestCloudHSMClient(IRequestAdapter requestAdapter, SakuraCloudZone zone)
            : base(requestAdapter, zone)
        {
        }

        public IDictionary<string, object> ExposedPathParameters => PathParameters;
    }
}
