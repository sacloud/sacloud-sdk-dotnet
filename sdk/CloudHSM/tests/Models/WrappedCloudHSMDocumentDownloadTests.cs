using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// WrappedCloudHSMDocumentDownloadモデルのテスト
/// </summary>
public class WrappedCloudHSMDocumentDownloadTests : ModelTestsBase<WrappedCloudHSMDocumentDownload>
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validation_AcceptsMissingResponseDocument(bool isOk)
    {
        var model = new WrappedCloudHSMDocumentDownload
        {
            IsOk = isOk,
            Document = new CloudHSMDocumentDownload { URL = "https://example.com/document" }
        };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
        model.Document = null;
        var results = new List<ValidationResult>();

        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), results, true));
        Assert.Empty(results);
    }

    protected override ParsableFactory<WrappedCloudHSMDocumentDownload> Factory => WrappedCloudHSMDocumentDownload.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Document":{"URL":"https://example.com/document"},"is_ok":false}""";

    [Fact]
    public async Task Deserialize_SetsDocumentUrlAndSuccessFlag()
    {
        var model = await Parse(SampleJson);

        Assert.NotNull(model.Document);
        Assert.Equal("https://example.com/document", model.Document.URL);
        Assert.False(model.IsOk);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task IsOk_RoundTrip_UsesApiKey(bool? value)
    {
        var model = await Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}");
        Assert.Equal(typeof(bool?), typeof(WrappedCloudHSMDocumentDownload).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = Serialize(model);
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        Assert.Equal(value, (await Parse(json.RootElement.GetRawText())).IsOk);
    }

    [Fact]
    public async Task DownloadResponse_UsesDocumentUrlAndIsOk()
    {
        var model = await Parse("""{"Document":{"URL":"https://example.com/file"},"is_ok":true}""");
        Assert.Equal("https://example.com/file", model.Document!.URL);
        Assert.True(model.IsOk);
        using var json = Serialize(model);
        Assert.Equal(model.Document.URL, json.RootElement.GetProperty("Document").GetProperty("URL").GetString());
        Assert.True(json.RootElement.GetProperty("is_ok").GetBoolean());
    }
}
