using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CreateCloudHSMSoftwareLicenseRequestモデルのテスト
/// </summary>
public class CreateCloudHSMSoftwareLicenseRequestTests : ModelTestsBase<CreateCloudHSMSoftwareLicenseRequest>
{
    [Fact]
    public void Name_ValidatesLengthBoundaries()
    {
        var model = new CreateCloudHSMSoftwareLicenseRequest { ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 };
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
        var model = new CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 };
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

    [Fact]
    public void ServiceClass_RejectsUndefinedValue()
    {
        var model = new CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = (CreateCloudHSMSoftwareLicenseRequest_ServiceClass)int.MaxValue };
        Assert.False(IsValid(model));
    }

    private static bool IsValid(CreateCloudHSMSoftwareLicenseRequest model) => Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload(SampleJson, CreateCloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue);

    protected override ParsableFactory<CreateCloudHSMSoftwareLicenseRequest> Factory => CreateCloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Description":"description","Name":"new-license","ServiceClass":"cloud/cloudhsm/license/l7","Tags":["tag-1","tag-2"]}""";

    [Fact]
    public async Task Deserialize_SetsAllLicenseCreationProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("description", model.Description);
        Assert.Equal("new-license", model.Name);
        Assert.Equal(CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7, model.ServiceClass);
        Assert.Equal(new[] { "tag-1", "tag-2" }, model.Tags);
        Assert.DoesNotContain("ID", model.GetFieldDeserializers().Keys);
    }
}
