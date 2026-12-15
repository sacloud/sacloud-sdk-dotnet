using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using NSubstitute.ExceptionExtensions;
using NSubstitute;
using Sacloud.Sdk.Shared.Models;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item.Documents.Item.Download;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Licenses.Item.Documents.Item.Download;

/// <summary>
/// DownloadRequestBuilderのテスト
/// </summary>
public class DownloadRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<DownloadRequestBuilder> _mockLogger;

    public DownloadRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockLogger = Substitute.For<ILogger<DownloadRequestBuilder>>();
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLoggerFactory.CreateLogger<DownloadRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task PostAsync_WithApiError_ThrowsApiException()
    {
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = "document-1"
        };
        var builder = new DownloadRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PostAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!,
                @"^CloudHSMドキュメントダウンロードURL取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PostAsync_WithOtherError_ThrowsException()
    {
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = "document-1"
        };
        var builder = new DownloadRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PostAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!,
                @"^CloudHSMドキュメントのダウンロードURL取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task PostAsync_WithInvalidResourceId_ThrowsValidationException(string? value)
    {
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = value!, ["id"] = "document-1"
        };
        var builder = new DownloadRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync());

        Assert.Contains("リソースID", exception.Message);
        _mockLogger.Received(1).LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task PostAsync_WithInvalidDocumentId_ThrowsValidationException(string? value)
    {
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = value!
        };
        var builder = new DownloadRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync());

        Assert.Contains("ドキュメントID", exception.Message);
        _mockLogger.Received(1).LogWarning("CloudHSMドキュメントIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PostAsync_WithRawUrl_ValidatesMissingPathBeforeSending()
    {
        var builder = new DownloadRequestBuilder("https://custom.example.com/path", _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync());

        Assert.Contains("リソースID", exception.Message);
        _mockLogger.Received().LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PostAsync_WithUrl_ValidatesMissingPathBeforeSending()
    {
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = "document-1"
        };
        var builder = new DownloadRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory).WithUrl("https://custom.example.com/path");

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync());

        Assert.Contains("リソースID", exception.Message);
        _mockLogger.Received().LogWarning("ライセンスリソースIDを入力してください。");
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task PostAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = "document-1"
        };
        var builder = new DownloadRequestBuilder(parameters, adapter, _mockLoggerFactory);

        await builder.PostAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
    }

    private static bool HasApiErrorMapping(Dictionary<string, ParsableFactory<IParsable>> errorMapping)
    {
        return errorMapping != null && errorMapping.Count == 1
            && errorMapping.TryGetValue("XXX", out var handler)
            && handler == ApiError.CreateFromDiscriminatorValue;
    }

    [Fact]
    public void PostRequest_PropagatesBothIdsAndUsesBodylessJsonPost()
    {
        var parameters = new Dictionary<string, object> { ["baseurl"] = "https://api.example.com" };
        var builder = new LicensesRequestBuilder(parameters, _mockRequestAdapter, _mockLoggerFactory)["license-1"].Documents["document-2"].Download;
        var request = builder.ToPostRequestInformation();

        Assert.Equal(Method.POST, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/licenses/license-1/documents/document-2/download", request.URI.AbsoluteUri);
        Assert.True(request.Content == null || request.Content == Stream.Null);
        Assert.Contains("application/json", request.Headers["Accept"]);
    }

    [Fact]
    public async Task PostAsync_ReturnsDeclaredDownloadResponse()
    {
        var adapter = _mockRequestAdapter;
        var parameters = new Dictionary<string, object> { ["baseurl"] = "https://api.example.com" };
        var builder = new LicensesRequestBuilder(parameters, adapter, _mockLoggerFactory)["license-1"].Documents["document-1"].Download;
        var response = new WrappedCloudHSMDocumentDownload { Document = new CloudHSMDocumentDownload { URL = "https://example.com/file" }, IsOk = true };
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                var parsed = call.ArgAt<ParsableFactory<WrappedCloudHSMDocumentDownload>>(1)(Substitute.For<IParseNode>());
                Assert.IsType<WrappedCloudHSMDocumentDownload>(parsed);
                Assert.Contains("Document", parsed.GetFieldDeserializers().Keys);
                return Task.FromResult<WrappedCloudHSMDocumentDownload?>(response);
            });

        Assert.Same(response, await builder.PostAsync());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメントのダウンロードURL取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメントのダウンロードURL取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")),
            null, Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.POST
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses/license-1/documents/document-1/download"
                && request.Headers["Accept"].Contains("application/json")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
    }
}
