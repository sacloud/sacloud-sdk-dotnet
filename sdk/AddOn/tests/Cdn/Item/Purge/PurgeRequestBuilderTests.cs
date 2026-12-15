using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Sacloud.Sdk.AddOn.Cdn.Item.Purge;
using Sacloud.Sdk.AddOn.Models;
using Sacloud.Sdk.Shared.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Sacloud.Sdk.AddOn.Tests.Cdn.Item.Purge;

/// <summary>
/// PurgeRequestBuilderのテスト
/// </summary>
public class PurgeRequestBuilderTests
{
    private readonly IRequestAdapter _mockRequestAdapter;
    private readonly ILoggerFactory _mockLoggerFactory;
    private readonly ILogger<PurgeRequestBuilder> _mockLogger;

    public PurgeRequestBuilderTests()
    {
        _mockRequestAdapter = Substitute.For<IRequestAdapter>();
        _mockRequestAdapter.BaseUrl = "https://api.example.com";
        _mockRequestAdapter.SerializationWriterFactory.Returns(new JsonSerializationWriterFactory());
        _mockLogger = Substitute.For<ILogger<PurgeRequestBuilder>>();
        _mockLoggerFactory = Substitute.For<ILoggerFactory>();
        _mockLoggerFactory.CreateLogger<PurgeRequestBuilder>().Returns(_mockLogger);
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
            { "resourceGroupName", "test-resourceGroupName" }
        };

        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        Assert.NotNull(builder);
    }

    /// <summary>
    /// コンストラクタ（RawUrl版）が正常に初期化されることを確認
    /// </summary>
    [Fact]
    public void Constructor_WithRawUrl_InitializesSuccessfully()
    {
        var rawUrl = "https://api.example.com/cdn/test-resourceGroupName/purge";

        var builder = new PurgeRequestBuilder(rawUrl, _mockRequestAdapter, _mockLoggerFactory);

        Assert.NotNull(builder);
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
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var requestInfo = builder.ToPostRequestInformation(new CachePurgeRequestBody());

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
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var requestInfo = builder.ToPostRequestInformation(new CachePurgeRequestBody());

        Assert.True(requestInfo.Headers.ContainsKey("Accept"));
        Assert.Contains("application/json", requestInfo.Headers["Accept"]);
    }

    /// <summary>
    /// ToPostRequestInformationが正しいContent-Typeヘッダーを設定することを確認
    /// </summary>
    [Fact]
    public void ToPostRequestInformation_SetsContentTypeHeader()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var requestInfo = builder.ToPostRequestInformation(new CachePurgeRequestBody());

        Assert.True(requestInfo.Headers.ContainsKey("Content-Type"));
        Assert.Contains("application/json", requestInfo.Headers["Content-Type"]);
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
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var requestInfo = builder.ToPostRequestInformation(new CachePurgeRequestBody());

        Assert.True(requestInfo.PathParameters.ContainsKey("resourceGroupName"));
        Assert.Equal("test-resourceGroupName", requestInfo.PathParameters["resourceGroupName"]);
    }

    /// <summary>
    /// ToPostRequestInformationのリクエストボディがnullの場合に例外がスローされることを確認
    /// </summary>
    [Fact]
    public void ToPostRequestInformation_WithNullRequestBody_ThrowsArgumentNullException()
    {
        var builder = new PurgeRequestBuilder([], _mockRequestAdapter, _mockLoggerFactory);

        Assert.Throws<ArgumentNullException>(() => builder.ToPostRequestInformation(null));
    }

    /// <summary>
    /// PostAsyncのパスパラメータにresourceGroupNameがないか無効な値を入力した場合に例外がスローされることを確認
    /// </summary>
    [Theory]
    [InlineData("invalidKey", "test-value")]
    [InlineData("resourceGroupName", "")]
    [InlineData("resourceGroupName", " ")]
    [InlineData("resourceGroupName", "　")]
    public async Task PostAsync_WithInvalidPathParameters_ThrowsValidationException(string pathParameterKey, string pathParameterValue)
    {
        var requestAdapter = Substitute.For<IRequestAdapter>();
        requestAdapter.BaseUrl = "https://api.example.com";
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { pathParameterKey, pathParameterValue }
        };
        var builder = new PurgeRequestBuilder(pathParameters, requestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = new List<string> { "/*" }
        };

        requestAdapter.SendAsync<PostPurgeResponse>(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>()
        ).Returns(new PostPurgeResponse());

        var exception = await Assert.ThrowsAsync<ValidationException>(async () =>
        {
            await builder.PostAsync(body);
        });

        Assert.Equal("リソースグループ名を入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning("リソースグループ名を入力してください。");
    }

    /// <summary>
    /// PostAsyncのリクエストボディがnullの場合に例外がスローされることを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_WithNullRequestBody_ThrowsValidationException()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(null));

        Assert.Equal("リクエストボディは必須です。", exception.Message);
        _mockLogger.Received(1).LogWarning("リクエストボディは必須です。");
    }

    /// <summary>
    /// PostAsyncのリクエストボディパラメータが未入力の場合に例外がスローされることを確認
    /// </summary>
    [Theory]
    [InlineData("Location")]
    [InlineData("ContentPaths")]
    public async Task PostAsync_WithNullParameter_ThrowsValidationException(string invalidParameterName)
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = invalidParameterName == "Location" ? null : CachePurgeRequestBody_location.Japaneast,
            ContentPaths = invalidParameterName == "ContentPaths" ? null : new List<string> { "/*" }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body));

        Assert.Equal($"{invalidParameterName}が入力されていません。", exception.Message);
        _mockLogger.Received(1).LogWarning($"{invalidParameterName}が入力されていません。");
    }

    /// <summary>
    /// PostAsyncのリクエストボディパラメータの配列要素がnullの場合に例外がスローされることを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_WithNullArrayElementRequestBodyParameter_ThrowsValidationException()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = new List<string> { "/*", null }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body));

        Assert.Equal("ContentPathsの各要素はnullにできません。", exception.Message);
        _mockLogger.Received(1).LogWarning("ContentPathsの各要素はnullにできません。");
    }

    /// <summary>
    /// PostAsyncのリクエストボディパラメータがEnum範囲外の値の場合に例外がスローされることを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_WithOutOfEnumRequestBodyParameter_ThrowsValidationException()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = (CachePurgeRequestBody_location)99,
            ContentPaths = new List<string> { "/*" }
        };

        var exception = await Assert.ThrowsAsync<ValidationException>(() => builder.PostAsync(body));

        Assert.Equal("LocationはEnumに含まれる値を入力してください。", exception.Message);
        _mockLogger.Received(1).LogWarning("LocationはEnumに含まれる値を入力してください。");
    }

    /// <summary>
    /// PostAsyncでAPIエラーが発生した場合に例外をスローすることを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_WithApiError_ThrowsApiException()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = ["/*"]
        };
        var expectedException = new ApiError
        {
            ResponseStatusCode = 401
        };
        ((IAdditionalDataHolder)expectedException).AdditionalData = new Dictionary<string, object>
        {
            { "error_code", "unauthorized" },
            { "error_msg", "error-unauthorized" },
            { "is_fatal", true },
            { "serial", "1234567890" },
            { "status", "401 Unauthorized" }
        };

        _mockRequestAdapter.SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>()).ThrowsAsync(expectedException);

        await Assert.ThrowsAsync<ApiError>(async () =>
        {
            await builder.PostAsync(body);
        });

        _mockLogger.Received(1).Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Is<object>(state =>
                Regex.IsMatch(
                    state.ToString() ?? string.Empty,
                    @"^指定されたCDNサービスリソースのキャッシュ削除のAPIエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 401\], \[error_code, unauthorized\], \[error_msg, error\-unauthorized\], \[is_fatal, True\], \[serial, 1234567890\], \[status, 401 Unauthorized\]$")),
            Arg.Any<ApiException>(),
            Arg.Any<Func<object, Exception?, string>>());
    }

    /// <summary>
    /// PostAsyncでその他のエラーが発生した場合に例外をスローすることを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_WithOtherError_ThrowsException()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = ["/*"]
        };
        var expectedException = new Exception();

        _mockRequestAdapter.SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>()).ThrowsAsync(expectedException);

        await Assert.ThrowsAsync<Exception>(async () =>
        {
            await builder.PostAsync(body);
        });

        _mockLogger.Received(1).Log(
            LogLevel.Error,
            Arg.Any<EventId>(),
            Arg.Is<object>(state =>
                Regex.IsMatch(
                    state.ToString() ?? string.Empty,
                    @"^指定されたCDNサービスリソースのキャッシュ削除中にエラーが発生しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            Arg.Any<Exception>(),
            Arg.Any<Func<object, Exception?, string>>());
    }

    /// <summary>
    /// PostAsyncがRequestAdapterのSendAsyncを呼び出すことを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_CallsRequestAdapterSendAsync()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = ["/*"]
        };
        var expectedResponse = new PostPurgeResponse();
        _mockRequestAdapter.SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>()).Returns(expectedResponse);

        var result = await builder.PostAsync(body);

        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>());

        Assert.Equal(expectedResponse, result);

        _mockLogger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Is<object>(state =>
                Regex.IsMatch(
                    state.ToString() ?? string.Empty,
                    @"^指定されたCDNサービスリソースのキャッシュ削除を開始します。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z$")),
            null,
            Arg.Any<Func<object, Exception?, string>>());
        _mockLogger.Received(1).Log(
            LogLevel.Information,
            Arg.Any<EventId>(),
            Arg.Is<object>(state =>
                Regex.IsMatch(
                    state.ToString() ?? string.Empty,
                    @"^指定されたCDNサービスリソースのキャッシュ削除が完了しました。 \d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z \[StatusCode, 202\]$")),
            null,
            Arg.Any<Func<object, Exception?, string>>());
    }

    /// <summary>
    /// PostAsyncがXXXキーに汎用ApiErrorのエラーマッピングを使用することを確認
    /// </summary>
    [Fact]
    public async Task PostAsync_SendsWithXxxErrorMapping()
    {
        var pathParameters = new Dictionary<string, object>
        {
            { "baseurl", "https://api.example.com" },
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var body = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = ["/*"]
        };
        _mockRequestAdapter.SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Any<Dictionary<string, ParsableFactory<IParsable>>>(),
            Arg.Any<CancellationToken>()).Returns(new PostPurgeResponse());

        await builder.PostAsync(body);

        await _mockRequestAdapter.Received(1).SendAsync(
            Arg.Any<RequestInformation>(),
            Arg.Any<ParsableFactory<PostPurgeResponse>>(),
            Arg.Is<Dictionary<string, ParsableFactory<IParsable>>>(errorMapping =>
                errorMapping.Count == 1
                && errorMapping.ContainsKey("XXX")
                && errorMapping["XXX"] == ApiError.CreateFromDiscriminatorValue),
            Arg.Any<CancellationToken>());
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
            { "resourceGroupName", "test-resourceGroupName" }
        };
        var builder = new PurgeRequestBuilder(pathParameters, _mockRequestAdapter, _mockLoggerFactory);
        var newUrl = "https://newapi.example.com/cdn/test-resourceGroupName/purge";

        var newBuilder = builder.WithUrl(newUrl);

        Assert.NotNull(newBuilder);
        Assert.NotSame(builder, newBuilder);
        Assert.IsType<PurgeRequestBuilder>(newBuilder);
    }
}
