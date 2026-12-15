using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CreateCloudHSMClientRequestモデルのテスト
/// </summary>
public class CreateCloudHSMClientRequestTests : ModelTestsBase<CreateCloudHSMClientRequest>
{
    [Fact]
    public void Name_ValidatesLengthBoundaries()
    {
        var model = new CreateCloudHSMClientRequest { Certificate = "certificate" };
        foreach (var length in new[] { 0, 1, 255, 256 })
        {
            model.Name = new string('a', length);
            Assert.Equal(length is 1 or 255, Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
        }
        model.Name = null;
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
    }

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload(SampleJson, CreateCloudHSMClientRequest.CreateFromDiscriminatorValue);

    protected override ParsableFactory<CreateCloudHSMClientRequest> Factory => CreateCloudHSMClientRequest.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Certificate":"dummy-certificate","Name":"client"}""";

    [Fact]
    public async Task Deserialize_SetsAllClientCreationProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("dummy-certificate", model.Certificate);
        Assert.Equal("client", model.Name);
        Assert.DoesNotContain("ID", model.GetFieldDeserializers().Keys);
    }
}
