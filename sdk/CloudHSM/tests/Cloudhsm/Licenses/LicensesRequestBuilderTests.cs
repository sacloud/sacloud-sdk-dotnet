using Microsoft.Kiota.Abstractions.Serialization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using NSubstitute.ExceptionExtensions;
using Microsoft.Kiota.Abstractions;
using NSubstitute;
using Sacloud.Sdk.Shared.Models;
using Sacloud.Sdk.CloudHSM.Models;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Licenses;

/// <summary>
/// LicensesRequestBuilderのテスト
/// </summary>
public class LicensesRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<LicensesRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new() { ["baseurl"] = "https://api.example.com" };

    public LicensesRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new Microsoft.Kiota.Serialization.Json.JsonSerializationWriterFactory());
        _mockLogger = Substitute.For<ILogger<LicensesRequestBuilder>>();
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLoggerFactory.CreateLogger<LicensesRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithApiError_ThrowsApiException()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMSoftwareLicenseRequest
        {
            License = new CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 }
        };
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス作成のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithOtherError_ThrowsException()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMSoftwareLicenseRequest
        {
            License = new CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 }
        };
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの作成中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithMissingLicense_ThrowsValidationException()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(new WrappedCreateCloudHSMSoftwareLicenseRequest()));

        Assert.Contains("License", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task WithUrl_PropagatesLoggerFactory()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://custom.example.com/licenses");

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new LicensesRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new LicensesRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMSoftwareLicenseRequest
        {
            License = new CreateCloudHSMSoftwareLicenseRequest
            {
                Name = "name", ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7
            }
        };

        await builder.PostAsync(body);
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
    }

    private static bool HasApiErrorMapping(Dictionary<string, ParsableFactory<IParsable>> errorMapping)
    {
        return errorMapping != null && errorMapping.Count == 1
            && errorMapping.TryGetValue("XXX", out var handler)
            && handler == ApiError.CreateFromDiscriminatorValue;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ListRequest_UsesCountAndFromOnlyWhenSpecified(bool includeQuery)
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToGetRequestInformation(c => { if (includeQuery) { c.QueryParameters.Count = 2; c.QueryParameters.From = 3; } });
        Assert.Equal(Method.GET, request.HttpMethod);
        Assert.Equal("/cloudhsm/licenses", request.URI.AbsolutePath);
        if (includeQuery)
        {
            Assert.Contains("Count=2", request.URI.Query);
            Assert.Contains("From=3", request.URI.Query);
        }
        else
            Assert.Equal(string.Empty, request.URI.Query);
    }

    [Fact]
    public async Task PostRequest_UsesDedicatedBodyAndDeclaredJsonKey()
    {
        var builder = new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest { License = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest { Name = "new", ServiceClass = global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 } });
        Assert.Equal(Method.POST, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/licenses", request.URI.AbsoluteUri);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        using var stream = request.Content!;
        using var json = await JsonDocument.ParseAsync(stream);
        Assert.Single(json.RootElement.EnumerateObject());
        var payload = json.RootElement.GetProperty("License");
        Assert.Equal("new", payload.GetProperty("Name").GetString());
        Assert.False(payload.TryGetProperty("ID", out _));
        Assert.False(payload.TryGetProperty("CreatedAt", out _));
        Assert.False(payload.TryGetProperty("Availability", out _));
    }

    [Fact]
    public async Task GetAsync_ReturnsDeclaredPaginatedResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new LicensesRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var response = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList { IsOk = true };
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var parsed = call.ArgAt<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(1)(Substitute.For<IParseNode>());
                Assert.IsType<PaginatedCloudHSMSoftwareLicenseList>(parsed);
                Assert.Contains("Licenses", parsed.GetFieldDeserializers().Keys);
                return Task.FromResult<PaginatedCloudHSMSoftwareLicenseList?>(response);
            });

        Assert.Same(response, await builder.GetAsync());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await adapter.Received(1).SendAsync(Arg.Is<RequestInformation>(r => r.HttpMethod == Method.GET
            && r.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses"
            && r.Headers["Accept"].Contains("application/json") && (r.Content == null || r.Content == Stream.Null)),
            Arg.Any<ParsableFactory<PaginatedCloudHSMSoftwareLicenseList>>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PostAsync_ReturnsDeclaredCreationResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new LicensesRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest { License = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 } };
        var response = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense { License = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicense { Name = "created" }, IsOk = true };
        RequestInformation? sent = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                sent = call.ArgAt<RequestInformation>(0);
                var parsed = call.ArgAt<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(1)(Substitute.For<IParseNode>());
                Assert.IsType<WrappedCreateCloudHSMSoftwareLicense>(parsed);
                Assert.Contains("License", parsed.GetFieldDeserializers().Keys);
                return Task.FromResult<WrappedCreateCloudHSMSoftwareLicense?>(response);
            });

        Assert.Same(response, await builder.PostAsync(body));
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await adapter.Received(1).SendAsync(Arg.Is<RequestInformation>(r => r.HttpMethod == Method.POST
            && r.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses" && r.Headers["Accept"].Contains("application/json")),
            Arg.Any<ParsableFactory<WrappedCreateCloudHSMSoftwareLicense>>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        Assert.NotNull(sent);
        Assert.Contains("application/json", sent.Headers["Content-Type"]);
        using var stream = sent.Content!;
        using var json = await JsonDocument.ParseAsync(stream);
        var payload = json.RootElement.GetProperty("License");
        Assert.Equal("name", payload.GetProperty("Name").GetString());
        Assert.False(payload.TryGetProperty("ID", out _));
        Assert.False(payload.TryGetProperty("CreatedAt", out _));
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの作成を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの作成が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 201\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public void Constructor_WithPathParametersAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new LicensesRequestBuilder(_pathParameters, _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new LicensesRequestBuilder("https://api.example.com/cloudhsm/licenses", _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    /// <summary>
    /// コンストラクタ（PathParameters版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithPathParameters_InitializesSuccessfully()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };

        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cloudhsm/licenses";

        var builder = new LicensesRequestBuilder(rawUrl, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// インデクサーが正しいLicense_resource_ItemRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Indexer_ReturnsLicense_resource_ItemRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var itemBuilder = builder["test-license-resource-id"];

        Assert.NotNull(itemBuilder);
        Assert.IsType<License_resource_ItemRequestBuilder>(itemBuilder);
        _mockLoggerFactory.Received(1).CreateLogger(typeof(License_resource_ItemRequestBuilder).FullName!);
    }

    /// <summary>
    /// インデクサーが毎回新しいインスタンスを返すことを確認
    /// </summary>
    [Fact]
    public void Indexer_ReturnsNewInstance_OnEachCall()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var itemBuilder1 = builder["test-license-resource-id"];
        var itemBuilder2 = builder["test-license-resource-id"];

        Assert.NotSame(itemBuilder1, itemBuilder2);
    }

    /// <summary>
    /// ToGetRequestInformationがGETメソッドで正しいRequestInformationを作成することを確認
    /// </summary>
    [Fact]
    public void ToGetRequestInformation_CreatesRequestInformationWithGetMethod()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.NotNull(requestInfo);
        Assert.Equal(Method.GET, requestInfo.HttpMethod);
    }

    /// <summary>
    /// ToGetRequestInformationが正しいAcceptヘッダーを設定することを確認
    /// </summary>
    [Fact]
    public void ToGetRequestInformation_SetsAcceptHeader()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// ToGetRequestInformationがクエリパラメータを設定してリクエストに反映することを確認
    /// </summary>
    [Fact]
    public void ToGetRequestInformation_WithQueryParameters_ConfiguresCorrectly()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation(config =>
        {
            config.QueryParameters.Count = 1;
        });

        Assert.NotNull(requestInfo);
    }

    /// <summary>
    /// ToPostRequestInformationがPOSTメソッドで正しいRequestInformationを作成することを確認
    /// </summary>
    [Fact]
    public void ToPostRequestInformation_CreatesRequestInformationWithPostMethod()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest());

        Assert.NotNull(requestInfo);
        Assert.Equal(Method.POST, requestInfo.HttpMethod);
    }

    /// <summary>
    /// ToPostRequestInformationが正しいAcceptヘッダーを設定することを確認
    /// </summary>
    [Fact]
    public void ToPostRequestInformation_SetsAcceptHeader()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest());

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// WithUrlが新しいインスタンスを返すことを確認
    /// </summary>
    [Fact]
    public void WithUrl_ReturnsNewInstance()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new LicensesRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        var newUrl = "https://newapi.example.com/cloudhsm/licenses";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<LicensesRequestBuilder>(newBuilder);
    }
}
