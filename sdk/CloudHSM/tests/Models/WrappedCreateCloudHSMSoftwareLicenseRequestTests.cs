using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging.Abstractions;
using Sacloud.Sdk.Shared.Validation;
using System;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using System.Collections.Generic;
using System.Text;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// WrappedCreateCloudHSMSoftwareLicenseRequestモデルのテスト
/// </summary>
public class WrappedCreateCloudHSMSoftwareLicenseRequestTests
{
    [Fact]
    public void Tags_ValidatesNestedElements()
    {
        var request = new CreateCloudHSMSoftwareLicenseRequest { Name = "name", ServiceClass = CreateCloudHSMSoftwareLicenseRequest_ServiceClass.CloudCloudhsmLicenseL7 };
        var body = new WrappedCreateCloudHSMSoftwareLicenseRequest { License = request };
        foreach (var tags in new List<string>?[] { null, new(), new() { "tag" } })
        {
            request.Tags = tags;
            RequestParameterValidator.ValidateRequestBody(body, NullLogger.Instance);
        }
        foreach (var tags in new[] { new List<string> { null! }, new List<string> { "tag", null! } })
        {
            request.Tags = tags;
            Assert.Throws<ValidationException>(() => RequestParameterValidator.ValidateRequestBody(body, NullLogger.Instance));
        }
    }

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload("""{"License":{"Name":"license","Description":"description","Tags":["tag"],"ServiceClass":"cloud/cloudhsm/license/l7"}}""", WrappedCreateCloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue);


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicenseRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("License"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicenseRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMSoftwareLicenseRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("License"));

        parseNode.GetObjectValue<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest>>()).Returns(Substitute.For<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest>());

        deserializers["License"](parseNode);
        Assert.NotNull(model.License);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMSoftwareLicenseRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest();
        originalModel.License = new Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMSoftwareLicenseRequest();

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.License);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMSoftwareLicenseRequest_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest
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
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMSoftwareLicenseRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }
}
