using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CloudHSMSoftwareLicenseRequestモデルのテスト
/// </summary>
public class CloudHSMSoftwareLicenseRequestTests : ModelTestsBase<CloudHSMSoftwareLicenseRequest>
{
    [Fact]
    public void Name_ValidatesLengthBoundaries()
    {
        var model = new CloudHSMSoftwareLicenseRequest();
        foreach (var length in new[] { 0, 1, 255, 256 })
        {
            model.Name = new string('a', length);
            Assert.Equal(length is 1 or 255, IsValid(model));
        }
        model.Name = null;
        Assert.False(IsValid(model));
    }

    [Fact]
    public void Tags_AcceptsNullAndEmptyButRejectsInvalidElements()
    {
        var model = new CloudHSMSoftwareLicenseRequest { Name = "name" };
        foreach (var tags in new List<string>?[] { null, new(), new() { "tag" } })
        {
            model.Tags = tags;
            Assert.True(IsValid(model));
        }
        foreach (var tags in new[] { new List<string> { "" }, new List<string> { null! }, new List<string> { "tag", null! } })
        {
            model.Tags = tags;
            var results = new List<ValidationResult>();
            Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), results, true));
            Assert.Contains(results, result => result.MemberNames.Contains(nameof(model.Tags)));
        }
    }

    private static bool IsValid(CloudHSMSoftwareLicenseRequest model) => Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload(SampleJson, CloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue);

    protected override ParsableFactory<CloudHSMSoftwareLicenseRequest> Factory => CloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Description":"description","Name":"license","Tags":["tag-1","tag-2"]}""";

    [Fact]
    public async Task Deserialize_SetsAllLicenseRequestProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("description", model.Description);
        Assert.Equal("license", model.Name);
        Assert.Equal(new[] { "tag-1", "tag-2" }, model.Tags);
        Assert.DoesNotContain("ServiceClass", model.GetFieldDeserializers().Keys);
        Assert.DoesNotContain("ID", model.GetFieldDeserializers().Keys);
    }
}
