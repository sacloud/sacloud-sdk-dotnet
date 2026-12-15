using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Tests.Models;

/// <summary>
/// CachePurgeRequestBodyモデルのテスト
/// </summary>
public class CachePurgeRequestBodyTests
{
    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void CachePurgeRequestBody_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new CachePurgeRequestBody();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.True(deserializers.ContainsKey("contentPaths"));
        Assert.True(deserializers.ContainsKey("location"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void CachePurgeRequestBody_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new CachePurgeRequestBody();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void CachePurgeRequestBody_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new CachePurgeRequestBody();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("contentPaths"));

        parseNode.GetCollectionOfPrimitiveValues<string>().Returns(new List<string> { "/images/*", "/index.html" });

        deserializers["contentPaths"](parseNode);
        Assert.NotNull(model.ContentPaths);

        Assert.True(deserializers.ContainsKey("location"));

        parseNode.GetEnumValue<CachePurgeRequestBody_location>().Returns(CachePurgeRequestBody_location.Japaneast);

        deserializers["location"](parseNode);
        Assert.NotNull(model.Location);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task CachePurgeRequestBody_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new CachePurgeRequestBody
        {
            Location = CachePurgeRequestBody_location.Japaneast,
            ContentPaths = new List<string> { "/images/*", "/index.html" }
        };
        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        writer.GetSerializedContent().CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<CachePurgeRequestBody>(CachePurgeRequestBody.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(originalModel.Location, deserializedModel.Location);
        Assert.Equal(originalModel.ContentPaths, deserializedModel.ContentPaths);
    }
}