using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using NSubstitute;
using Sacloud.Sdk.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using NSubstitute.ExceptionExtensions;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item.Documents;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Licenses.Item.Documents;

/// <summary>
/// DocumentsRequestBuilderのテスト
/// </summary>
public class DocumentsRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<DocumentsRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new()
    {
        ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1"
    };

    public DocumentsRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockLogger = Substitute.For<ILogger<DocumentsRequestBuilder>>();
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLoggerFactory.CreateLogger<DocumentsRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task GetAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new DocumentsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(),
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
        var parameters = new Dictionary<string, object> { ["baseurl"] = "https://api.example.com" };
        var builder = new LicensesRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory)["license-1"].Documents;
        var request = builder.ToGetRequestInformation(c => { if (includeQuery) { c.QueryParameters.Count = 2; c.QueryParameters.From = 3; } });
        Assert.Equal(Method.GET, request.HttpMethod);
        Assert.Equal("/cloudhsm/licenses/license-1/documents", request.URI.AbsolutePath);
        if (includeQuery)
        {
            Assert.Contains("Count=2", request.URI.Query);
            Assert.Contains("From=3", request.URI.Query);
        }
        else
            Assert.Equal(string.Empty, request.URI.Query);
    }

    [Fact]
    public async Task GetAsync_ReturnsDeclaredDocumentList()
    {
        var adapter = _mockRequestAdapter;
        var builder = new DocumentsRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var response = new PaginatedCloudHSMDocumentList { Count = 1, From = 0, Total = 1, IsOk = true, CloudHSMDocuments = new() { new CloudHSMDocument { ID = "document-1", Name = "document" } } };
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var parsed = call.ArgAt<ParsableFactory<PaginatedCloudHSMDocumentList>>(1)(Substitute.For<IParseNode>());
                Assert.IsType<PaginatedCloudHSMDocumentList>(parsed);
                Assert.Contains("CloudHSMDocuments", parsed.GetFieldDeserializers().Keys);
                return Task.FromResult<PaginatedCloudHSMDocumentList?>(response);
            });

        Assert.Same(response, await builder.GetAsync());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await adapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(r => r.HttpMethod == Method.GET
                && r.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses/license-1/documents"
                && r.Headers["Accept"].Contains("application/json") && (r.Content == null || r.Content == Stream.Null)),
            Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(), Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメント一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメント一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")),
            null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var builder = new DocumentsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!,
                @"^CloudHSMドキュメント一覧取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var builder = new DocumentsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメント一覧の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetAsync_WithInvalidResourceId_ThrowsValidationException(string? value)
    {
        var parameters = new Dictionary<string, object>(_pathParameters) { ["license_resource_id"] = value! };
        var builder = new DocumentsRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithRawUrl_ValidatesMissingPathBeforeSending()
    {
        var builder = new DocumentsRequestBuilder("https://custom.example.com/path", _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithUrl_ValidatesMissingPathBeforeSending()
    {
        var builder = new DocumentsRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory).WithUrl("https://custom.example.com/path");

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }
}
