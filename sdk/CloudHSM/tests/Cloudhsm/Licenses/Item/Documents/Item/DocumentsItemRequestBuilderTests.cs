using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using NSubstitute;
using Sacloud.Sdk.CloudHSM.Models;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item.Documents.Item;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item.Documents.Item.Download;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Licenses.Item.Documents.Item;

public class DocumentsItemRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<DownloadRequestBuilder> _mockLogger;

    public DocumentsItemRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockLogger = Substitute.For<ILogger<DownloadRequestBuilder>>();
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLoggerFactory.CreateLogger<DownloadRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public void Constructor_WithRawUrl_PropagatesUrlToDownload()
    {
        var adapter = _mockRequestAdapter;
        var factory = _mockLoggerFactory;
        const string rawUrl = "https://custom.example.com/explicit/path?Count=7";

        var builder = new DocumentsItemRequestBuilder(rawUrl, adapter, factory);
        var download = builder.Download;
        var request = download.ToPostRequestInformation();

        Assert.IsType<DownloadRequestBuilder>(download);
        Assert.Equal(rawUrl, request.URI.AbsoluteUri);
        factory.Received(1).CreateLogger(typeof(DownloadRequestBuilder).FullName!);
    }

    [Fact]
    public async Task Download_PropagatesAdapterAndLoggerFactory()
    {
        var adapter = _mockRequestAdapter;
        var factory = _mockLoggerFactory;
        var logger = _mockLogger;
        var response = new WrappedCloudHSMDocumentDownload();
        adapter.SendAsync<WrappedCloudHSMDocumentDownload>(Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<WrappedCloudHSMDocumentDownload?>(response));
        var parameters = new Dictionary<string, object>
        {
            ["baseurl"] = "https://api.example.com", ["license_resource_id"] = "license-1", ["id"] = "client-1"
        };
        var builder = new DocumentsItemRequestBuilder(parameters, adapter, factory);

        Assert.Same(response, await builder.Download.PostAsync());

        await adapter.Received(1).SendAsync<WrappedCloudHSMDocumentDownload>(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.POST
                && request.URI.AbsolutePath == "/cloudhsm/licenses/license-1/documents/client-1/download"),
            Arg.Any<ParsableFactory<WrappedCloudHSMDocumentDownload>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        Assert.Equal(2, logger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log"
            && Equals(call.GetArguments()[0], LogLevel.Information)));
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new DocumentsItemRequestBuilder(
            "https://custom.example.com/document", _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public async Task Download_WithRawUrl_PropagatesLoggerFactoryAndValidatesMissingPath()
    {
        var adapter = _mockRequestAdapter;
        var factory = _mockLoggerFactory;
        var logger = _mockLogger;
        var builder = new DocumentsItemRequestBuilder("https://custom.example.com/document", adapter, factory);

        await Assert.ThrowsAsync<ValidationException>(() => builder.Download.PostAsync());

        Assert.Contains(logger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log"
            && Equals(call.GetArguments()[0], LogLevel.Warning));
        Assert.DoesNotContain(logger.ReceivedCalls(), call => call.GetMethodInfo().Name == "Log"
            && Equals(call.GetArguments()[0], LogLevel.Information));
        Assert.DoesNotContain(adapter.ReceivedCalls(), call => call.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }
}
