using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Tests.Models;

/// <summary>
/// PostPurgeResponseモデルのテスト
/// </summary>
public class PostPurgeResponseTests
{
    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void PostPurgeResponse_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new PostPurgeResponse();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("resourceGroupName"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void PostPurgeResponse_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new PostPurgeResponse();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void PostPurgeResponse_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new PostPurgeResponse();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("resourceGroupName"));

        parseNode.GetStringValue().Returns("sample");

        deserializers["resourceGroupName"](parseNode);
        Assert.NotNull(model.ResourceGroupName);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task PostPurgeResponse_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new PostPurgeResponse { ResourceGroupName = "test-group" };
        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        writer.GetSerializedContent().CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<PostPurgeResponse>(PostPurgeResponse.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(originalModel.ResourceGroupName, deserializedModel.ResourceGroupName);
    }
}