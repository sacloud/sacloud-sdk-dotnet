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
/// WrappedCloudHSMClientモデルのテスト
/// </summary>
public class WrappedCloudHSMClientTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task SuccessFlag_PreservesTrueFalseAndNull(bool? value)
    {
        var model = await ModelJsonTestHelper.Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}", WrappedCloudHSMClient.CreateFromDiscriminatorValue);
        Assert.Equal(typeof(bool?), typeof(WrappedCloudHSMClient).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = ModelJsonTestHelper.Serialize(model);
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
    }


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCloudHSMClient_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("Client"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCloudHSMClient_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCloudHSMClient_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("is_ok"));

        parseNode.GetBoolValue().Returns(true);

        deserializers["is_ok"](parseNode);
        Assert.NotNull(model.IsOk);

        Assert.True(deserializers.ContainsKey("Client"));

        parseNode.GetObjectValue<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>>()).Returns(Substitute.For<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>());

        deserializers["Client"](parseNode);
        Assert.NotNull(model.Client);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCloudHSMClient_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient();
        originalModel.Client = new Sacloud.Sdk.CloudHSM.Models.CloudHSMClient();
        originalModel.IsOk = true;

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.Client);
        Assert.Equal(originalModel.IsOk, deserializedModel!.IsOk);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCloudHSMClient_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient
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
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient>(global::Sacloud.Sdk.CloudHSM.Models.WrappedCloudHSMClient.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }
}
