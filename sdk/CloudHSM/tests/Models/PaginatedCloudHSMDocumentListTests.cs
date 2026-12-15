using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// PaginatedCloudHSMDocumentListモデルのテスト
/// </summary>
public class PaginatedCloudHSMDocumentListTests : ModelTestsBase<PaginatedCloudHSMDocumentList>
{
    [Fact]
    public void Validation_AcceptsEmptyListAndFalseIsOk()
    {
        var model = new PaginatedCloudHSMDocumentList { Count = 0, From = 0, Total = 0, IsOk = false, CloudHSMDocuments = new() };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
    }

    protected override ParsableFactory<PaginatedCloudHSMDocumentList> Factory => PaginatedCloudHSMDocumentList.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"CloudHSMDocuments":[{"ID":"document-1","Name":"first"},{"ID":"document-2","Name":"second"}],"Count":2,"From":0,"is_ok":false,"Total":3}""";

    [Fact]
    public async Task Deserialize_SetsPaginationAndDocumentCollection()
    {
        var model = await Parse(SampleJson);

        Assert.Equal(2, model.Count);
        Assert.Equal(0, model.From);
        Assert.Equal(3, model.Total);
        Assert.False(model.IsOk);
        Assert.Collection(model.CloudHSMDocuments!,
            document => { Assert.Equal("document-1", document.ID); Assert.Equal("first", document.Name); },
            document => { Assert.Equal("document-2", document.ID); Assert.Equal("second", document.Name); });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task IsOk_RoundTrip_UsesApiKey(bool? value)
    {
        var model = await Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}");
        Assert.Equal(typeof(bool?), typeof(PaginatedCloudHSMDocumentList).GetProperty(nameof(model.IsOk))!.PropertyType);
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
    public async Task DocumentsList_RoundTripsAllRequiredFields()
    {
        var model = await Parse("""{"Count":1,"From":0,"Total":1,"is_ok":true,"CloudHSMDocuments":[{"ID":"doc","Name":"document","CreatedAt":"2026-01-01T00:00:00Z","ModifiedAt":"2026-01-02T00:00:00Z"}]}""");
        var document = Assert.Single(model.CloudHSMDocuments!);
        Assert.Equal("doc", document.ID);
        Assert.Equal("document", document.Name);
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), document.CreatedAt);
        Assert.Equal(new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero), document.ModifiedAt);
        using var json = Serialize(model);
        var restored = await Parse(json.RootElement.GetRawText());
        Assert.Equal(1, restored.Count);
        Assert.Equal(0, restored.From);
        Assert.Equal(1, restored.Total);
        Assert.True(restored.IsOk);
        Assert.Equal(document.CreatedAt, Assert.Single(restored.CloudHSMDocuments!).CreatedAt);
    }

    [Fact]
    public async Task EmptyDocuments_RoundTrip_PreservesEmptyCollection()
    {
        var model = await Parse("""{"CloudHSMDocuments":[]}""");

        Assert.NotNull(model.CloudHSMDocuments);
        Assert.Empty(model.CloudHSMDocuments);
        using var json = Serialize(model);
        Assert.Equal(0, json.RootElement.GetProperty("CloudHSMDocuments").GetArrayLength());
    }
}
