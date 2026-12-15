using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CloudHSMRequestモデルのテスト
/// </summary>
public class CloudHSMRequestTests : ModelTestsBase<CloudHSMRequest>
{
    [Fact]
    public void Name_ValidatesLengthBoundaries()
    {
        var model = new CloudHSMRequest { IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 };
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
        var model = new CloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 };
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

    private static bool IsValid(CloudHSMRequest model) => Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload(SampleJson, CloudHSMRequest.CreateFromDiscriminatorValue);

    protected override ParsableFactory<CloudHSMRequest> Factory => CloudHSMRequest.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Description":"description","IPv4NetworkAddress":"192.0.2.0","IPv4PrefixLength":24,"Name":"hsm","Tags":["tag-1","tag-2"]}""";

    [Fact]
    public async Task Deserialize_SetsAllRequestProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("description", model.Description);
        Assert.Equal("192.0.2.0", model.IPv4NetworkAddress);
        Assert.Equal(24, model.IPv4PrefixLength);
        Assert.Equal("hsm", model.Name);
        Assert.Equal(new[] { "tag-1", "tag-2" }, model.Tags);
        Assert.DoesNotContain("ID", model.GetFieldDeserializers().Keys);
        Assert.DoesNotContain("CreatedAt", model.GetFieldDeserializers().Keys);
    }
}
