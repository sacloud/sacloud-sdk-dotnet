using Microsoft.Kiota.Abstractions.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using NSubstitute.ExceptionExtensions;
using Microsoft.Kiota.Abstractions;
using NSubstitute;
using Sacloud.Sdk.Shared.Models;
using Sacloud.Sdk.CloudHSM.Models;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Cloudhsms;

/// <summary>
/// CloudhsmsRequestBuilderのテスト
/// </summary>
public class CloudhsmsRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<CloudhsmsRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new()
    {
        ["baseurl"] = "https://api.example.com"
    };

    public CloudhsmsRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new Microsoft.Kiota.Serialization.Json.JsonSerializationWriterFactory());
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLogger = Substitute.For<ILogger<CloudhsmsRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<CloudhsmsRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task GetAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new CloudhsmsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PostAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new CloudhsmsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMRequest
        {
            CloudHSM = new CreateCloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };

        await builder.PostAsync(body);
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSM>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの作成を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの作成が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 201\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithApiError_ThrowsApiException()
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMRequest
        {
            CloudHSM = new CreateCloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM作成のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithOtherError_ThrowsException()
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMRequest
        {
            CloudHSM = new CreateCloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの作成中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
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
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToGetRequestInformation(c => { if (includeQuery) { c.QueryParameters.Count = 2; c.QueryParameters.From = 3; } });
        Assert.Equal(Method.GET, request.HttpMethod);
        Assert.Equal("/cloudhsm/cloudhsms", request.URI.AbsolutePath);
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
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest { Name = "new", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 } });
        Assert.Equal(Method.POST, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms", request.URI.AbsoluteUri);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        Assert.NotNull(request.Content);
        using var stream = request.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        Assert.Single(json.RootElement.EnumerateObject());
        var hsm = json.RootElement.GetProperty("CloudHSM");
        Assert.Equal("new", hsm.GetProperty("Name").GetString());
        Assert.Equal("192.0.2.0", hsm.GetProperty("IPv4NetworkAddress").GetString());
        Assert.Equal(24, hsm.GetProperty("IPv4PrefixLength").GetInt32());
        Assert.False(hsm.TryGetProperty("ID", out _));
        Assert.False(hsm.TryGetProperty("CreatedAt", out _));
        Assert.False(hsm.TryGetProperty("Availability", out _));
    }

    [Fact]
    public async Task GetAsync_ReturnsDeclaredPaginatedResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new CloudhsmsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var response = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMList { IsOk = true };
        PaginatedCloudHSMList? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                parsed = call.ArgAt<ParsableFactory<PaginatedCloudHSMList>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<PaginatedCloudHSMList?>(response);
            });

        Assert.Same(response, await builder.GetAsync());

        Assert.IsType<PaginatedCloudHSMList>(parsed);
        Assert.Contains("CloudHSMs", parsed!.GetFieldDeserializers().Keys);
        await adapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.GET
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/cloudhsms"
                && request.Headers["Accept"].Contains("application/json")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostAsync_ReturnsDeclaredCreationResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new CloudhsmsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 } };
        var response = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSM { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSM { Name = "created" }, IsOk = true };
        RequestInformation? sent = null;
        WrappedCreateCloudHSM? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                sent = call.ArgAt<RequestInformation>(0);
                parsed = call.ArgAt<ParsableFactory<WrappedCreateCloudHSM>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCreateCloudHSM?>(response);
            });

        Assert.Same(response, await builder.PostAsync(body));

        Assert.IsType<WrappedCreateCloudHSM>(parsed);
        Assert.Contains("CloudHSM", parsed!.GetFieldDeserializers().Keys);
        Assert.NotNull(sent);
        Assert.Equal(Method.POST, sent.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms", sent.URI.AbsoluteUri);
        Assert.Contains("application/json", sent.Headers["Accept"]);
        Assert.Contains("application/json", sent.Headers["Content-Type"]);
        Assert.NotNull(sent.Content);
        using var stream = sent.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        var hsm = json.RootElement.GetProperty("CloudHSM");
        Assert.Equal("name", hsm.GetProperty("Name").GetString());
        Assert.False(hsm.TryGetProperty("ID", out _));
        Assert.False(hsm.TryGetProperty("CreatedAt", out _));
        await adapter.Received(1).SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PostAsync_WithMissingBodyOrCloudHSM_ThrowsValidationException(bool nullBody)
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = nullBody ? null : new WrappedCreateCloudHSMRequest();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body!));

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        if (!nullBody)
            Assert.Contains("CloudHSM", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task WithUrl_PropagatesAdapterAndLoggerFactory()
    {
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://custom.example.com/cloudhsms");

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.URI.AbsoluteUri == "https://custom.example.com/cloudhsms"),
            Arg.Any<ParsableFactory<PaginatedCloudHSMList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task Indexer_PropagatesAdapterAndLoggerFactory()
    {
        var logger = Substitute.For<ILogger<Cloudhsm_resource_ItemRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<Cloudhsm_resource_ItemRequestBuilder>().Returns(logger);
        var builder = new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        await builder["hsm-1"].DeleteAsync();
        Assert.Equal(2, logger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await _mockRequestAdapter.Received(1).SendNoContentAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.DELETE
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/cloudhsms/hsm-1"),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        logger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの削除を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        logger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの削除が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 204\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public void Constructor_WithPathParametersAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new CloudhsmsRequestBuilder(_pathParameters, _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new CloudhsmsRequestBuilder("https://api.example.com/cloudhsm/cloudhsms", _mockRequestAdapter, null!));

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

        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cloudhsm/cloudhsms";

        var builder = new CloudhsmsRequestBuilder(rawUrl, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// インデクサーが正しいCloudhsm_resource_ItemRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Indexer_ReturnsCloudhsm_resource_ItemRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
        };
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var itemBuilder = builder["test-cloudhsm-resource-id"];

        Assert.NotNull(itemBuilder);
        Assert.IsType<Cloudhsm_resource_ItemRequestBuilder>(itemBuilder);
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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var itemBuilder1 = builder["test-cloudhsm-resource-id"];
        var itemBuilder2 = builder["test-cloudhsm-resource-id"];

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest());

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest());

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
        var builder = new CloudhsmsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        var newUrl = "https://newapi.example.com/cloudhsm/cloudhsms";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<CloudhsmsRequestBuilder>(newBuilder);
    }
}
