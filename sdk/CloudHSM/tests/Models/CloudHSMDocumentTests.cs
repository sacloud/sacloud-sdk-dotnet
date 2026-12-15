using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CloudHSMDocumentモデルのテスト
/// </summary>
public class CloudHSMDocumentTests : ModelTestsBase<CloudHSMDocument>
{
    protected override ParsableFactory<CloudHSMDocument> Factory => CloudHSMDocument.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"CreatedAt":"2026-01-01T00:00:00Z","ID":"document-id","ModifiedAt":"2026-01-02T09:00:00+09:00","Name":"document"}""";

    [Fact]
    public async Task Deserialize_SetsAllDocumentProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("document-id", model.ID);
        Assert.Equal("document", model.Name);
        Assert.Equal(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), model.CreatedAt);
        Assert.Equal(new DateTimeOffset(2026, 1, 2, 9, 0, 0, TimeSpan.FromHours(9)), model.ModifiedAt);
    }
}
