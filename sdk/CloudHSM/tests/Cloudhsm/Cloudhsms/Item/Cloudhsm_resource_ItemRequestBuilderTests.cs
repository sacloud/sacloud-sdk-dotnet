using Microsoft.Kiota.Abstractions.Serialization;
using System.Text.Json;
using System.Text.RegularExpressions;
using NSubstitute.ExceptionExtensions;
using Microsoft.Kiota.Abstractions;
using NSubstitute;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item.Clients;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item.Peers;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Cloudhsms.Item;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Sacloud.Sdk.CloudHSM.Models;
using Sacloud.Sdk.Shared.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Cloudhsms.Item;

/// <summary>
/// Cloudhsm_resource_ItemRequestBuilderのテスト
/// </summary>
public class Cloudhsm_resource_ItemRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<Cloudhsm_resource_ItemRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new()
    {
        ["baseurl"] = "https://api.example.com",
        ["cloudhsm_resource_id"] = "hsm-1"
    };

    public Cloudhsm_resource_ItemRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new Microsoft.Kiota.Serialization.Json.JsonSerializationWriterFactory());
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLogger = Substitute.For<ILogger<Cloudhsm_resource_ItemRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<Cloudhsm_resource_ItemRequestBuilder>().Returns(_mockLogger);
    }

    public static IEnumerable<object[]> InvalidBodies => new object[][]
    {
        new object[] { "null", "リクエストボディ" },
        new object[] { "model", "CloudHSM" },
        new object[] { "name-null", "CloudHSM.Name" },
        new object[] { "name-empty", "CloudHSM.Name" },
        new object[] { "name-whitespace", "CloudHSM.Name" },
        new object[] { "name-long", "CloudHSM.Name" },
        new object[] { "address-null", "CloudHSM.IPv4NetworkAddress" },
        new object[] { "address-empty", "CloudHSM.IPv4NetworkAddress" },
        new object[] { "address-whitespace", "CloudHSM.IPv4NetworkAddress" },
        new object[] { "prefix", "CloudHSM.IPv4PrefixLength" },
        new object[] { "tag-null", "CloudHSM.Tags" },
        new object[] { "tag-empty", "CloudHSM.Tags" }
    };

    [Fact]
    public async Task GetAsync_ReturnsDeclaredResponseAndLogsSuccess()
    {
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var response = new WrappedCloudHSM { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSM { Name = "updated" }, IsOk = true };
        WrappedCloudHSM? parsed = null;
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                parsed = call.ArgAt<ParsableFactory<WrappedCloudHSM>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCloudHSM?>(response);
            });

        Assert.Same(response, await builder.GetAsync());

        Assert.IsType<WrappedCloudHSM>(parsed);
        Assert.Contains("CloudHSM", parsed!.GetFieldDeserializers().Keys);
        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.GET
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/cloudhsms/hsm-1"
                && request.Headers["Accept"].Contains("application/json")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(mapping => mapping.Count == 1 && mapping["XXX"] == ApiError.CreateFromDiscriminatorValue),
            Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM詳細の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM詳細の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
    }

    [Fact]
    public async Task DeleteAsync_OnSuccess_SendsNoContentRequestAndLogsStartAndCompletion()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        using var cancellation = new CancellationTokenSource();

        await builder.DeleteAsync(config => config.Headers.Add("X-Test", "delete"), cancellation.Token);

        await adapter.Received(1).SendNoContentAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.DELETE
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/cloudhsms/hsm-1"
                && request.Headers["X-Test"].Contains("delete")
                && !request.Headers.ContainsKey("Accept")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(mapping => mapping.Count == 1 && mapping["XXX"] == ApiError.CreateFromDiscriminatorValue), cancellation.Token);
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの削除を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの削除が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 204\]$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        var pattern = @"^CloudHSM詳細取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\]$";
        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, pattern)), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PutAsync_WithApiError_ThrowsApiException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMRequest
        {
            CloudHSM = new CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };
        var exception = new ApiError { ResponseStatusCode = 403 };
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PutAsync(body)));

        var pattern = @"^CloudHSM更新のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\]$";
        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, pattern)), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeleteAsync_WithApiError_ThrowsApiException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        adapter.SendNoContentAsync(Arg.Any<RequestInformation>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.DeleteAsync()));

        var pattern = @"^CloudHSM削除のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\]$";
        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, pattern)), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSM詳細の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PutAsync_WithOtherError_ThrowsException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMRequest
        {
            CloudHSM = new CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };
        var exception = new InvalidOperationException("test failure");
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PutAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの更新中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeleteAsync_WithOtherError_ThrowsException()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        adapter.SendNoContentAsync(Arg.Any<RequestInformation>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.DeleteAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの削除中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Error));
        Assert.Single(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetAsync_WithInvalidPath_LogsWarningWithoutSending(string? value)
    {
        if (value == "missing")
            _pathParameters.Remove("cloudhsm_resource_id");
        else
            _pathParameters["cloudhsm_resource_id"] = value!;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task PutAsync_WithInvalidPath_LogsWarningWithoutSending(string? value)
    {
        if (value == "missing")
            _pathParameters.Remove("cloudhsm_resource_id");
        else
            _pathParameters["cloudhsm_resource_id"] = value!;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMRequest
        {
            CloudHSM = new CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body));

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task DeleteAsync_WithInvalidPath_LogsWarningWithoutSending(string? value)
    {
        if (value == "missing")
            _pathParameters.Remove("cloudhsm_resource_id");
        else
            _pathParameters["cloudhsm_resource_id"] = value!;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.DeleteAsync());

        Assert.Equal("リソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(InvalidBodies))]
    public async Task PutAsync_WithInvalidBody_LogsWarningWithoutSending(string bodyCase, string displayName)
    {
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMRequest
        {
            CloudHSM = new CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 }
        };
        switch (bodyCase)
        {
            case "null": body = null; break;
            case "model": body.CloudHSM = null; break;
            case "name-null": body.CloudHSM.Name = null; break;
            case "name-empty": body.CloudHSM.Name = ""; break;
            case "name-whitespace": body.CloudHSM.Name = " "; break;
            case "name-long": body.CloudHSM.Name = new string('a', 256); break;
            case "address-null": body.CloudHSM.IPv4NetworkAddress = null; break;
            case "address-empty": body.CloudHSM.IPv4NetworkAddress = ""; break;
            case "address-whitespace": body.CloudHSM.IPv4NetworkAddress = " "; break;
            case "prefix": body.CloudHSM.IPv4PrefixLength = null; break;
            case "tag-null": body.CloudHSM.Tags = new List<string> { null! }; break;
            case "tag-empty": body.CloudHSM.Tags = new List<string> { "" }; break;
            default: throw new ArgumentOutOfRangeException(nameof(bodyCase));
        }

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body!));

        Assert.Contains(displayName, exception.Message);
        Assert.Contains(_mockLogger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log"
            && Equals(call.GetArguments()[0], LogLevel.Warning)
            && call.GetArguments()[2]!.ToString()!.Contains(displayName, StringComparison.Ordinal));
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PutRequest_UsesDedicatedBodyAndDeclaredJsonKey()
    {
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMRequest { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSMRequest { Name = "updated" } });
        Assert.Equal(Method.PUT, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms/hsm-1", request.URI.AbsoluteUri);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        Assert.NotNull(request.Content);
        using var stream = request.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        Assert.Single(json.RootElement.EnumerateObject());
        var hsm = json.RootElement.GetProperty("CloudHSM");
        Assert.Equal("updated", hsm.GetProperty("Name").GetString());
        Assert.False(hsm.TryGetProperty("ID", out _));
        Assert.False(hsm.TryGetProperty("CreatedAt", out _));
        Assert.False(hsm.TryGetProperty("Availability", out _));
    }

    [Fact]
    public async Task PutAsync_ReturnsDeclaredResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMRequest { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 } };
        var response = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSM { CloudHSM = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSM { Name = "updated" }, IsOk = true };
        RequestInformation? sent = null;
        WrappedCloudHSM? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                sent = call.ArgAt<RequestInformation>(0);
                parsed = call.ArgAt<ParsableFactory<WrappedCloudHSM>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCloudHSM?>(response);
            });

        Assert.Same(response, await builder.PutAsync(body));

        Assert.IsType<WrappedCloudHSM>(parsed);
        Assert.Contains("CloudHSM", parsed!.GetFieldDeserializers().Keys);
        Assert.NotNull(sent);
        Assert.Equal(Method.PUT, sent.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/cloudhsms/hsm-1", sent.URI.AbsoluteUri);
        Assert.Contains("application/json", sent.Headers["Accept"]);
        Assert.Contains("application/json", sent.Headers["Content-Type"]);
        Assert.NotNull(sent.Content);
        using var stream = sent.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        var hsm = json.RootElement.GetProperty("CloudHSM");
        Assert.Equal("name", hsm.GetProperty("Name").GetString());
        Assert.False(hsm.TryGetProperty("ID", out _));
        Assert.False(hsm.TryGetProperty("CreatedAt", out _));
        await adapter.Received(1).SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSM>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(mapping => mapping.Count == 1 && mapping["XXX"] == ApiError.CreateFromDiscriminatorValue), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの更新を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMの更新が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
    }

    [Fact]
    public void Constructor_WithPathParametersAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Cloudhsm_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Cloudhsm_resource_ItemRequestBuilder("https://api.example.com/cloudhsm/cloudhsms/hsm-1", _mockRequestAdapter, null!));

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

        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cloudhsm/cloudhsms/test-cloudhsm-resource-id";

        var builder = new Cloudhsm_resource_ItemRequestBuilder(rawUrl, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// Clientsプロパティが正しくClientsRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Clients_ReturnsClientsRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var result = builder.Clients;

        Assert.NotNull(result);
        Assert.IsType<ClientsRequestBuilder>(result);
        _mockLoggerFactory.Received(1).CreateLogger(typeof(ClientsRequestBuilder).FullName!);
    }

    /// <summary>
    /// Peersプロパティが正しくPeersRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Peers_ReturnsPeersRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var result = builder.Peers;

        Assert.NotNull(result);
        Assert.IsType<PeersRequestBuilder>(result);
        _mockLoggerFactory.Received(1).CreateLogger(typeof(PeersRequestBuilder).FullName!);
    }

    /// <summary>
    /// ToDeleteRequestInformationがDELETEメソッドで正しいRequestInformationを作成することを確認
    /// </summary>
    [Fact]
    public void ToDeleteRequestInformation_CreatesRequestInformationWithDeleteMethod()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToDeleteRequestInformation();

        Assert.NotNull(requestInfo);
        Assert.Equal(Method.DELETE, requestInfo.HttpMethod);
    }

    /// <summary>
    /// ToDeleteRequestInformationがAcceptヘッダーを設定しないことを確認
    /// </summary>
    [Fact]
    public void ToDeleteRequestInformation_DoesNotSetAcceptHeader()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToDeleteRequestInformation();

        Assert.False(requestInfo.Headers.ContainsKey("Accept"));
    }

    /// <summary>
    /// ToDeleteRequestInformationが正しいPathParametersを設定することを確認
    /// </summary>
    [Fact]
    public void ToDeleteRequestInformation_SetsPathParameters()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToDeleteRequestInformation();

        Assert.True(requestInfo.PathParameters.ContainsKey("cloudhsm_resource_id"));
        Assert.Equal("test-cloudhsm-resource-id", requestInfo.PathParameters["cloudhsm_resource_id"]);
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
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.True(requestInfo.PathParameters.ContainsKey("cloudhsm_resource_id"));
        Assert.Equal("test-cloudhsm-resource-id", requestInfo.PathParameters["cloudhsm_resource_id"]);
    }

    /// <summary>
    /// ToPutRequestInformationがPUTメソッドで正しいRequestInformationを作成することを確認
    /// </summary>
    [Fact]
    public void ToPutRequestInformation_CreatesRequestInformationWithPutMethod()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMRequest());

        Assert.NotNull(requestInfo);
        Assert.Equal(Method.PUT, requestInfo.HttpMethod);
    }

    /// <summary>
    /// ToPutRequestInformationが正しいAcceptヘッダーを設定することを確認
    /// </summary>
    [Fact]
    public void ToPutRequestInformation_SetsAcceptHeader()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMRequest());

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// ToPutRequestInformationが正しいPathParametersを設定することを確認
    /// </summary>
    [Fact]
    public void ToPutRequestInformation_SetsPathParameters()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "cloudhsm_resource_id", "test-cloudhsm-resource-id" },
        };
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMRequest());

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
        var builder = new Cloudhsm_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        var newUrl = "https://newapi.example.com/cloudhsm/cloudhsms/new-cloudhsm-resource-id";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<Cloudhsm_resource_ItemRequestBuilder>(newBuilder);
    }
}
