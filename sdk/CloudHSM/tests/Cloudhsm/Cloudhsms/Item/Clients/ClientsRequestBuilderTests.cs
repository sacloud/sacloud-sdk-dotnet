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
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item.Clients.Item;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item.Clients;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Cloudhsms.Item.Clients;

/// <summary>
/// ClientsRequestBuilderのテスト
/// </summary>
public class ClientsRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<ClientsRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new()
    {
        ["baseurl"] = "https://api.example.com",
        ["cloudhsm_resource_id"] = "hsm-1"
    };

    public ClientsRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new Microsoft.Kiota.Serialization.Json.JsonSerializationWriterFactory());
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLogger = Substitute.For<ILogger<ClientsRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<ClientsRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task GetAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new ClientsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMClientList>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアント一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアント一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task PostAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new ClientsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMClientRequest
        {
            Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" }
        };

        await builder.PostAsync(body);
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMClient>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアントの作成を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアントの作成が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 201\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMClientList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアント一覧取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\]$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMClientList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアント一覧の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithApiError_ThrowsApiException()
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMClientRequest
        {
            Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" }
        };
        var exception = new ApiError { ResponseStatusCode = 403 };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMClient>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアント作成のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\]$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithOtherError_ThrowsException()
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMClientRequest
        {
            Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" }
        };
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMClient>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PostAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMクライアントの作成中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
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
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToGetRequestInformation(c => { if (includeQuery) { c.QueryParameters.Count = 2; c.QueryParameters.From = 3; } });
        Assert.Equal(Method.GET, request.HttpMethod);
        Assert.Equal("/cloudhsm/cloudhsms/hsm-1/clients", request.URI.AbsolutePath);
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
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClientRequest { Client = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMClientRequest { Name = "new", Certificate = "certificate" } });
        Assert.Equal(Method.POST, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients", request.URI.AbsoluteUri);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        Assert.NotNull(request.Content);
        using var stream = request.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        Assert.Single(json.RootElement.EnumerateObject());
        var client = json.RootElement.GetProperty("Client");
        Assert.Equal("new", client.GetProperty("Name").GetString());
        Assert.Equal("certificate", client.GetProperty("Certificate").GetString());
        Assert.False(client.TryGetProperty("ID", out _));
        Assert.False(client.TryGetProperty("CreatedAt", out _));
        Assert.False(client.TryGetProperty("Availability", out _));
    }

    [Fact]
    public async Task GetAsync_ReturnsDeclaredPaginatedResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new ClientsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var response = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList { IsOk = true };
        PaginatedCloudHSMClientList? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMClientList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                parsed = call.ArgAt<ParsableFactory<PaginatedCloudHSMClientList>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<PaginatedCloudHSMClientList?>(response);
            });

        Assert.Same(response, await builder.GetAsync());

        Assert.IsType<PaginatedCloudHSMClientList>(parsed);
        Assert.Contains("Clients", parsed!.GetFieldDeserializers().Keys);
        await adapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.GET
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients"
                && request.Headers["Accept"].Contains("application/json")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<ParsableFactory<PaginatedCloudHSMClientList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostAsync_ReturnsDeclaredCreationResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new ClientsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClientRequest { Client = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" } };
        var response = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClient { Client = new global::Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMClient { Name = "created" }, IsOk = true };
        RequestInformation? sent = null;
        WrappedCreateCloudHSMClient? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMClient>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                sent = call.ArgAt<RequestInformation>(0);
                parsed = call.ArgAt<ParsableFactory<WrappedCreateCloudHSMClient>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCreateCloudHSMClient?>(response);
            });

        Assert.Same(response, await builder.PostAsync(body));

        Assert.IsType<WrappedCreateCloudHSMClient>(parsed);
        Assert.Contains("Client", parsed!.GetFieldDeserializers().Keys);
        Assert.NotNull(sent);
        Assert.Equal(Method.POST, sent.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients", sent.URI.AbsoluteUri);
        Assert.Contains("application/json", sent.Headers["Accept"]);
        Assert.Contains("application/json", sent.Headers["Content-Type"]);
        Assert.NotNull(sent.Content);
        using var stream = sent.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        var client = json.RootElement.GetProperty("Client");
        Assert.Equal("name", client.GetProperty("Name").GetString());
        Assert.Equal("certificate", client.GetProperty("Certificate").GetString());
        Assert.False(client.TryGetProperty("ID", out _));
        Assert.False(client.TryGetProperty("CreatedAt", out _));
        await adapter.Received(1).SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCreateCloudHSMClient>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetAsync_WithInvalidResourceId_ThrowsValidationException(string? id)
    {
        _pathParameters["cloudhsm_resource_id"] = id!;
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task PostAsync_WithInvalidResourceId_ThrowsValidationException(string? id)
    {
        _pathParameters["cloudhsm_resource_id"] = id!;
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCreateCloudHSMClientRequest
        {
            Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body));

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PostAsync_WithMissingBodyOrClient_ThrowsValidationException(bool nullBody)
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = nullBody ? null : new WrappedCreateCloudHSMClientRequest();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body!));

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        if (!nullBody)
            Assert.Contains("Client", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithRawUrl_ValidatesMissingPath()
    {
        var builder = new ClientsRequestBuilder("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients", _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithUrl_PropagatesLoggerFactoryAndValidatesMissingPath()
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients");

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task PostAsync_WithRawUrl_ValidatesPathBeforeBody(int bodyCase)
    {
        var builder = new ClientsRequestBuilder("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients", _mockRequestAdapter, _mockLoggerFactory);
        var body = bodyCase switch
        {
            0 => null,
            1 => new WrappedCreateCloudHSMClientRequest(),
            2 => new WrappedCreateCloudHSMClientRequest { Client = new CreateCloudHSMClientRequest() },
            _ => new WrappedCreateCloudHSMClientRequest { Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" } }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body!));

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task PostAsync_WithUrl_PropagatesLoggerFactoryAndValidatesPathBeforeBody(int bodyCase)
    {
        var builder = new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients");
        var body = bodyCase switch
        {
            0 => null,
            1 => new WrappedCreateCloudHSMClientRequest(),
            2 => new WrappedCreateCloudHSMClientRequest { Client = new CreateCloudHSMClientRequest() },
            _ => new WrappedCreateCloudHSMClientRequest { Client = new CreateCloudHSMClientRequest { Name = "name", Certificate = "certificate" } }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body!));

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public void Constructor_WithPathParametersAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new ClientsRequestBuilder(_pathParameters, _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new ClientsRequestBuilder("https://api.example.com/cloudhsm/cloudhsms/hsm-1/clients", _mockRequestAdapter, null!));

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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };

        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cloudhsm/cloudhsms/test-cloudhsm-resource-id/clients";

        var builder = new ClientsRequestBuilder(rawUrl, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// インデクサーが正しいClientsItemRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Indexer_ReturnsClientsItemRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var itemBuilder = builder["test-id"];

        Assert.NotNull(itemBuilder);
        Assert.IsType<ClientsItemRequestBuilder>(itemBuilder);
        _mockLoggerFactory.Received(1).CreateLogger(typeof(ClientsItemRequestBuilder).FullName!);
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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var itemBuilder1 = builder["test-id"];
        var itemBuilder2 = builder["test-id"];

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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// ToGetRequestInformationが正しいPathParametersを設定することを確認
    /// </summary>
    [Fact]
    public void ToGetRequestInformation_SetsPathParameters()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.True(requestInfo.PathParameters.ContainsKey("cloudhsm_resource_id"));
        Assert.Equal("test-cloudhsm-resource-id", requestInfo.PathParameters["cloudhsm_resource_id"]);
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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClientRequest());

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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClientRequest());

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// ToPostRequestInformationが正しいPathParametersを設定することを確認
    /// </summary>
    [Fact]
    public void ToPostRequestInformation_SetsPathParameters()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPostRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMClientRequest());

        Assert.True(requestInfo.PathParameters.ContainsKey("cloudhsm_resource_id"));
        Assert.Equal("test-cloudhsm-resource-id", requestInfo.PathParameters["cloudhsm_resource_id"]);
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
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new ClientsRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        var newUrl = "https://newapi.example.com/cloudhsm/cloudhsms/new-cloudhsm-resource-id/clients";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<ClientsRequestBuilder>(newBuilder);
    }
}
