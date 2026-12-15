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
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item.Documents;
using Sacloud.Sdk.CloudHSM.Cloudhsm.Licenses.Item;

namespace Sacloud.Sdk.CloudHSM.Tests.Cloudhsm.Licenses.Item;

/// <summary>
/// License_resource_ItemRequestBuilderのテスト
/// </summary>
public class License_resource_ItemRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<License_resource_ItemRequestBuilder> _mockLogger;
    private readonly Dictionary<string, object> _pathParameters = new()
    {
        ["baseurl"] = "https://api.example.com",
        ["license_resource_id"] = "license-1"
    };

    public License_resource_ItemRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new Microsoft.Kiota.Serialization.Json.JsonSerializationWriterFactory());
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLogger = Substitute.For<ILogger<License_resource_ItemRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<License_resource_ItemRequestBuilder>().Returns(_mockLogger);
    }

    [Fact]
    public async Task GetAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.GetAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PutAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMSoftwareLicenseRequest
        {
            License = new CloudHSMSoftwareLicenseRequest { Name = "name" }
        };

        await builder.PutAsync(body);
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(x => HasApiErrorMapping(x)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_PassesApiErrorMapping()
    {
        var adapter = _mockRequestAdapter;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);

        await builder.DeleteAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
        _mockLogger.DidNotReceive().Log(LogLevel.Error, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());

        await adapter.Received(1).SendNoContentAsync(
            Arg.Any<RequestInformation>(),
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
    public async Task PutRequest_UsesDedicatedBodyAndDeclaredJsonKey()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var request = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicenseRequest { License = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicenseRequest { Name = "updated" } });
        Assert.Equal(Method.PUT, request.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/licenses/license-1", request.URI.AbsoluteUri);
        Assert.Contains("application/json", request.Headers["Content-Type"]);
        Assert.Contains("application/json", request.Headers["Accept"]);
        Assert.NotNull(request.Content);
        using var stream = request.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        Assert.Single(json.RootElement.EnumerateObject());
        var license = json.RootElement.GetProperty("License");
        Assert.Equal("updated", license.GetProperty("Name").GetString());
        Assert.False(license.TryGetProperty("ID", out _));
        Assert.False(license.TryGetProperty("CreatedAt", out _));
        Assert.False(license.TryGetProperty("Availability", out _));
    }

    [Fact]
    public async Task PutAsync_ReturnsDeclaredResponse()
    {
        var adapter = _mockRequestAdapter;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, adapter, _mockLoggerFactory);
        var body = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicenseRequest { License = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicenseRequest { Name = "name" } };
        var response = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicense { License = new global::Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicense { Name = "updated" }, IsOk = true };
        RequestInformation? sent = null;
        WrappedCloudHSMSoftwareLicense? parsed = null;
        adapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                sent = call.ArgAt<RequestInformation>(0);
                parsed = call.ArgAt<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCloudHSMSoftwareLicense?>(response);
            });

        Assert.Same(response, await builder.PutAsync(body));
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        Assert.IsType<WrappedCloudHSMSoftwareLicense>(parsed);
        Assert.Contains("License", parsed!.GetFieldDeserializers().Keys);
        Assert.NotNull(sent);
        Assert.Equal(Method.PUT, sent.HttpMethod);
        Assert.Equal("https://api.example.com/cloudhsm/licenses/license-1", sent.URI.AbsoluteUri);
        Assert.Contains("application/json", sent.Headers["Accept"]);
        Assert.Contains("application/json", sent.Headers["Content-Type"]);
        Assert.NotNull(sent.Content);
        using var stream = sent.Content;
        using var json = await JsonDocument.ParseAsync(stream);
        var license = json.RootElement.GetProperty("License");
        Assert.Equal("name", license.GetProperty("Name").GetString());
        Assert.False(license.TryGetProperty("ID", out _));
        Assert.False(license.TryGetProperty("CreatedAt", out _));
        await adapter.Received(1).SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの更新を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの更新が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_ReturnsDeclaredResponse()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var response = new WrappedCloudHSMSoftwareLicense { License = new CloudHSMSoftwareLicense { Name = "name" }, IsOk = true };
        WrappedCloudHSMSoftwareLicense? parsed = null;
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                parsed = call.ArgAt<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(1)(Substitute.For<IParseNode>());
                return Task.FromResult<WrappedCloudHSMSoftwareLicense?>(response);
            });

        Assert.Same(response, await builder.GetAsync());
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        Assert.IsType<WrappedCloudHSMSoftwareLicense>(parsed);
        Assert.Contains("License", parsed!.GetFieldDeserializers().Keys);
        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.GET
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses/license-1"
                && request.Headers["Accept"].Contains("application/json")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス詳細の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス詳細の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task DeleteAsync_SendsRequestAndLogsSuccess()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        await builder.DeleteAsync();
        Assert.Equal(2, _mockLogger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));

        await _mockRequestAdapter.Received(1).SendNoContentAsync(
            Arg.Is<RequestInformation>(request => request.HttpMethod == Method.DELETE
                && request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses/license-1"
                && !request.Headers.ContainsKey("Accept")
                && (request.Content == null || request.Content == Stream.Null)),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの削除を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの削除が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 204\]$")), null, Arg.Any<Func<object, Exception?, string>>());
    }

    [Fact]
    public async Task GetAsync_WithApiError_ThrowsApiException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス詳細取得のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PutAsync_WithApiError_ThrowsApiException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest { Name = "name" } };
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.PutAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス更新のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task DeleteAsync_WithApiError_ThrowsApiException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new ApiError { ResponseStatusCode = 403 };
        ((IAdditionalDataHolder)exception).AdditionalData = new Dictionary<string, object>
        {
            ["error_code"] = "forbidden", ["error_msg"] = "denied", ["is_fatal"] = false,
            ["serial"] = "123", ["status"] = "403 Forbidden"
        };
        _mockRequestAdapter.SendNoContentAsync(Arg.Any<RequestInformation>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<ApiError>(() => builder.DeleteAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス削除のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 403\], \[error_code, forbidden\], \[error_msg, denied\], \[is_fatal, False\], \[serial, 123\], \[status, 403 Forbidden\]$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task GetAsync_WithOtherError_ThrowsException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.GetAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンス詳細の取得中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task PutAsync_WithOtherError_ThrowsException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest { Name = "name" } };
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendAsync(Arg.Any<RequestInformation>(), Arg.Any<ParsableFactory<WrappedCloudHSMSoftwareLicense>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.PutAsync(body)));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの更新中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Fact]
    public async Task DeleteAsync_WithOtherError_ThrowsException()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var exception = new InvalidOperationException("test failure");
        _mockRequestAdapter.SendNoContentAsync(Arg.Any<RequestInformation>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>()).ThrowsAsync(exception);

        Assert.Same(exception, await Assert.ThrowsAsync<InvalidOperationException>(() => builder.DeleteAsync()));

        _mockLogger.Received(1).Log(LogLevel.Error, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMライセンスの削除中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            exception, Arg.Any<Func<object, Exception?, string>>());
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Information));
        Assert.Single(_mockLogger.ReceivedCalls(), c => c.GetMethodInfo().Name == "Log" && Equals(c.GetArguments()[0], LogLevel.Error));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task GetAsync_WithInvalidLicenseId_ThrowsValidationException(string? id)
    {
        _pathParameters["license_resource_id"] = id!;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task PutAsync_WithInvalidLicenseId_ThrowsValidationException(string? id)
    {
        _pathParameters["license_resource_id"] = id!;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest { Name = "name" } };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body));

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task DeleteAsync_WithInvalidLicenseId_ThrowsValidationException(string? id)
    {
        _pathParameters["license_resource_id"] = id!;
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.DeleteAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PutAsync_WithMissingBodyOrLicense_ThrowsValidationException(bool nullBody)
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = nullBody ? null : new WrappedCloudHSMSoftwareLicenseRequest();

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body!));

        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
        if (!nullBody)
            Assert.Contains("License", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithRawUrl_ValidatesMissingPath()
    {
        var builder = new License_resource_ItemRequestBuilder("https://api.example.com/cloudhsm/licenses/license-1", _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetAsync_WithUrl_PropagatesLoggerFactoryAndValidatesMissingPath()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://api.example.com/cloudhsm/licenses/license-1");

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.GetAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task PutAsync_WithRawUrl_ValidatesPathBeforeBody(int bodyCase)
    {
        var builder = new License_resource_ItemRequestBuilder("https://api.example.com/cloudhsm/licenses/license-1", _mockRequestAdapter, _mockLoggerFactory);
        var body = bodyCase switch
        {
            0 => null,
            1 => new WrappedCloudHSMSoftwareLicenseRequest(),
            2 => new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest() },
            _ => new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest { Name = "name" } }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body!));

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task PutAsync_WithUrl_PropagatesLoggerFactoryAndValidatesPathBeforeBody(int bodyCase)
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://api.example.com/cloudhsm/licenses/license-1");
        var body = bodyCase switch
        {
            0 => null,
            1 => new WrappedCloudHSMSoftwareLicenseRequest(),
            2 => new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest() },
            _ => new WrappedCloudHSMSoftwareLicenseRequest { License = new CloudHSMSoftwareLicenseRequest { Name = "name" } }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PutAsync(body!));

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeleteAsync_WithRawUrl_ValidatesMissingPath()
    {
        var builder = new License_resource_ItemRequestBuilder("https://api.example.com/cloudhsm/licenses/license-1", _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.DeleteAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeleteAsync_WithUrl_PropagatesLoggerFactoryAndValidatesMissingPath()
    {
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory)
            .WithUrl("https://api.example.com/cloudhsm/licenses/license-1");

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.DeleteAsync());

        Assert.Equal("ライセンスリソースIDを入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning(exception.Message);
        _mockLogger.DidNotReceive().Log(LogLevel.Information, Arg.Any<EventId>(), Arg.Any<object>(), Arg.Any<Exception>(), Arg.Any<Func<object, Exception?, string>>());
        Assert.DoesNotContain(_mockRequestAdapter.ReceivedCalls(), c => c.GetMethodInfo().Name.StartsWith("Send", StringComparison.Ordinal));
    }

    [Fact]
    public void Constructor_WithPathParametersAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithRawUrlAndNullLoggerFactory_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new License_resource_ItemRequestBuilder("https://api.example.com/cloudhsm/licenses/license-1", _mockRequestAdapter, null!));

        Assert.Equal("loggerFactory", exception.ParamName);
    }

    [Fact]
    public async Task Documents_PropagatesAdapterAndLoggerFactory()
    {
        var logger = Substitute.For<ILogger<DocumentsRequestBuilder>>();
        _mockLoggerFactory.CreateLogger<DocumentsRequestBuilder>().Returns(logger);
        var builder = new License_resource_ItemRequestBuilder(_pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        await builder.Documents.GetAsync();

        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Is<RequestInformation>(request => request.URI.AbsoluteUri == "https://api.example.com/cloudhsm/licenses/license-1/documents"),
            Arg.Any<ParsableFactory<PaginatedCloudHSMDocumentList>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(), Arg.Any<CancellationToken>());
        logger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメント一覧の取得を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")), null, Arg.Any<Func<object, Exception?, string>>());
        logger.Received(1).Log(LogLevel.Information, Arg.Any<EventId>(),
            Arg.Is<object>(state => Regex.IsMatch(state.ToString()!, @"^CloudHSMドキュメント一覧の取得が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 200\]$")), null, Arg.Any<Func<object, Exception?, string>>());
        Assert.Equal(2, logger.ReceivedCalls().Count(call => call.GetMethodInfo().Name == "Log" && Equals(call.GetArguments()[0], LogLevel.Information)));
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
            { "license_resource_id", "test-license-resource-id" },
        };

        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cloudhsm/licenses/test-license-resource-id";

        var builder = new License_resource_ItemRequestBuilder(rawUrl, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// Documentsプロパティが正しくDocumentsRequestBuilderを返すことを確認
    /// </summary>
    [Fact]
    public void Documents_ReturnsDocumentsRequestBuilder()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var result = builder.Documents;

        Assert.NotNull(result);
        Assert.IsType<DocumentsRequestBuilder>(result);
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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToDeleteRequestInformation();

        Assert.True(requestInfo.PathParameters.ContainsKey("license_resource_id"));
        Assert.Equal("test-license-resource-id", requestInfo.PathParameters["license_resource_id"]);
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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToGetRequestInformation();

        Assert.True(requestInfo.PathParameters.ContainsKey("license_resource_id"));
        Assert.Equal("test-license-resource-id", requestInfo.PathParameters["license_resource_id"]);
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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicenseRequest());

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicenseRequest());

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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var requestInfo = builder.ToPutRequestInformation(new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMSoftwareLicenseRequest());

        Assert.True(requestInfo.PathParameters.ContainsKey("license_resource_id"));
        Assert.Equal("test-license-resource-id", requestInfo.PathParameters["license_resource_id"]);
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
            { "license_resource_id", "test-license-resource-id" },
        };
        var builder = new License_resource_ItemRequestBuilder(pathParameters, _mockRequestAdapter, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        var newUrl = "https://newapi.example.com/cloudhsm/licenses/new-license-resource-id";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<License_resource_ItemRequestBuilder>(newBuilder);
    }
}
