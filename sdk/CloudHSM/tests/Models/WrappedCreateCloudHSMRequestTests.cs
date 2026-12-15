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
/// WrappedCreateCloudHSMRequestモデルのテスト
/// </summary>
public class WrappedCreateCloudHSMRequestTests
{
    [Fact]
    public void Tags_ValidatesNestedElements()
    {
        var request = new CreateCloudHSMRequest { Name = "name", IPv4NetworkAddress = "192.0.2.0", IPv4PrefixLength = 24 };
        var body = new WrappedCreateCloudHSMRequest { CloudHSM = request };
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
    public void Validation_RequiresNestedFields()
    {
        Assert.Throws<ValidationException>(() => RequestParameterValidator.ValidateRequestBody(new WrappedCreateCloudHSMRequest(), NullLogger.Instance));
        Assert.Throws<ValidationException>(() => RequestParameterValidator.ValidateRequestBody(new WrappedCreateCloudHSMRequest { CloudHSM = new CreateCloudHSMRequest { Name = "name" } }, NullLogger.Instance));
    }

    [Fact]
    public Task RequestPayload_RoundTripsDeclaredPropertiesOnly() =>
        ModelJsonTestHelper.VerifyRequestPayload("""{"CloudHSM":{"Name":"hsm","Description":"description","IPv4NetworkAddress":"192.0.2.0","IPv4PrefixLength":24,"Tags":["tag"]}}""", WrappedCreateCloudHSMRequest.CreateFromDiscriminatorValue);


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("CloudHSM"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateCloudHSMRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("CloudHSM"));

        parseNode.GetObjectValue<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest>>()).Returns(Substitute.For<Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest>());

        deserializers["CloudHSM"](parseNode);
        Assert.NotNull(model.CloudHSM);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest();
        originalModel.CloudHSM = new Sacloud.Sdk.CloudHSM.Models.CreateCloudHSMRequest();

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.CloudHSM);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateCloudHSMRequest_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest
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
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCreateCloudHSMRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }
}
