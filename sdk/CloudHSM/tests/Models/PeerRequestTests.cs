using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// PeerRequestモデルのテスト
/// </summary>
public class PeerRequestTests : ModelTestsBase<PeerRequest>
{
    [Theory]
    [InlineData(nameof(PeerRequest.ID))]
    [InlineData(nameof(PeerRequest.SecretKey))]
    public void Validation_RequiresNonEmptyFields(string propertyName)
    {
        var model = new PeerRequest { ID = "peer", SecretKey = "secret" };
        foreach (var value in new[] { null, "" })
        {
            typeof(PeerRequest).GetProperty(propertyName)!.SetValue(model, value);
            Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
        }
    }

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload(SampleJson, PeerRequest.CreateFromDiscriminatorValue, allowsId: true);

    protected override ParsableFactory<PeerRequest> Factory => PeerRequest.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"ID":"peer-id","SecretKey":"dummy-secret"}""";

    [Fact]
    public async Task Deserialize_SetsAllPeerRequestProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("peer-id", model.ID);
        Assert.Equal("dummy-secret", model.SecretKey);
        Assert.DoesNotContain("Enabled", model.GetFieldDeserializers().Keys);
        Assert.DoesNotContain("Description", model.GetFieldDeserializers().Keys);
    }
}
