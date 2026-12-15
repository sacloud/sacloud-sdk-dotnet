using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Tests.Models;

/// <summary>
/// AzureResourceGroupDataモデルのテスト
/// </summary>
public class AzureResourceGroupDataTests
{
    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void AzureResourceGroupData_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new AzureResourceGroupData();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.True(deserializers.ContainsKey("name"));
        Assert.True(deserializers.ContainsKey("location"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void AzureResourceGroupData_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new AzureResourceGroupData();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void AzureResourceGroupData_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new AzureResourceGroupData();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("name"));

        parseNode.GetStringValue().Returns("sample");

        deserializers["name"](parseNode);
        Assert.NotNull(model.Name);

        Assert.True(deserializers.ContainsKey("location"));

        parseNode.GetStringValue().Returns("sample");

        deserializers["location"](parseNode);
        Assert.NotNull(model.Location);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task AzureResourceGroupData_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new AzureResourceGroupData { Name = "test-group", Location = "japaneast" };
        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        writer.GetSerializedContent().CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<AzureResourceGroupData>(AzureResourceGroupData.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(originalModel.Name, deserializedModel.Name);
        Assert.Equal(originalModel.Location, deserializedModel.Location);
    }
}