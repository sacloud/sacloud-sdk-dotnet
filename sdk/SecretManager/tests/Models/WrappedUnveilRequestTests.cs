using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedUnveilRequestモデルのテスト
/// </summary>
public class WrappedUnveilRequestTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilRequest_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedUnveilRequest.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedUnveilRequest>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilRequest_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedUnveilRequest.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedUnveilRequest();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("Secret"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedUnveilRequest();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedUnveilRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var secret = new UnveilRequest { Name = "test-secret", Version = 42 };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<UnveilRequest>>()).Returns(secret);
        deserializers["Secret"](parseNode);

        var actualSecret = model.Secret;
        Assert.NotNull(actualSecret);
        Assert.Equal("test-secret", actualSecret.Name);
        Assert.Equal(42, actualSecret.Version);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedUnveilRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var secret = new UnveilRequest { Name = "test-secret", Version = 42 };
        var originalModel = new WrappedUnveilRequest { Secret = secret };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(WrappedUnveilRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedSecret = deserializedModel.Secret;
        Assert.NotNull(deserializedSecret);
        Assert.Equal(secret.Name, deserializedSecret.Name);
        Assert.Equal(secret.Version, deserializedSecret.Version);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedUnveilRequest_CanSerializeAndDeserializeWithAdditionalData()
    {
        var secret = new UnveilRequest { Name = "test-secret", Version = 42 };
        var originalModel = new WrappedUnveilRequest { Secret = secret };
        originalModel.AdditionalData.Add("custom_field_1", "custom_value_1");
        originalModel.AdditionalData.Add("custom_field_2", 42);

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(WrappedUnveilRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedSecret = deserializedModel.Secret;
        Assert.NotNull(deserializedSecret);
        Assert.Equal(secret.Name, deserializedSecret.Name);
        Assert.Equal(secret.Version, deserializedSecret.Version);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
