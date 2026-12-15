using System;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// WrappedCreateCloudHSMSoftwareLicenseモデルのテスト
/// </summary>
public class WrappedCreateCloudHSMSoftwareLicenseTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task SuccessFlag_PreservesTrueFalseAndNull(bool? value)
    {
        var model = await ModelJsonTestHelper.Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}", WrappedCreateCloudHSMSoftwareLicense.CreateFromDiscriminatorValue);
        Assert.Equal(typeof(bool?), typeof(WrappedCreateCloudHSMSoftwareLicense).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = ModelJsonTestHelper.Serialize(model);
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
    }

    [Fact]
    public async Task LicenseCreation_UsesDeclaredLicenseKey()
    {
        var model = await ModelJsonTestHelper.Parse("""{"License":{"Name":"license","ServiceClass":"cloud/cloudhsm/license/l7"},"is_ok":true}""", WrappedCreateCloudHSMSoftwareLicense.CreateFromDiscriminatorValue);
        Assert.Equal("license", model.License!.Name);
        Assert.Equal(CreateCloudHSMSoftwareLicense_ServiceClass.CloudCloudhsmLicenseL7, model.License.ServiceClass);
        Assert.DoesNotContain("CloudHSM", model.GetFieldDeserializers().Keys);
        using var json = ModelJsonTestHelper.Serialize(model);
        Assert.Equal("license", json.RootElement.GetProperty("License").GetProperty("Name").GetString());
        Assert.False(json.RootElement.TryGetProperty("CloudHSM", out _));
    }


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicense_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("License"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicense_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicense_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("License"));

        parseNode.GetObjectValue<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicense>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicense>>()).Returns(Substitute.For<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicense>());

        deserializers["License"](parseNode);
        Assert.NotNull(model.License);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMSoftwareLicense_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense();
        originalModel.License = new Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicense();

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.License);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMSoftwareLicense_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense
        {
            AdditionalData = new Dictionary<string, object>
            {
                { "extra_key", "extra-value" },
            },
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, model);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicense.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }

    /// <summary>
    /// レスポンスのプロパティが不足していても入力検証しないことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicense_Validation_WithMissingProperty_ReturnsNoValidationError()
    {
        var model = new WrappedCreateCloudHSMSoftwareLicense();
        var validationContext = new ValidationContext(model);
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);

        Assert.True(isValid);
        Assert.Empty(validationResults);
    }
}
