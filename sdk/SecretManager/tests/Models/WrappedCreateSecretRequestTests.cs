using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedCreateSecretRequestモデルのテスト
/// </summary>
public class WrappedCreateSecretRequestTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretRequest_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedCreateSecretRequest.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedCreateSecretRequest>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretRequest_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedCreateSecretRequest.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedCreateSecretRequest();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("Secret"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedCreateSecretRequest();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedCreateSecretRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var secret = new CreateSecretRequest
        {
            Name = "test-secret",
            Value = "test-value"
        };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<CreateSecretRequest>>()).Returns(secret);
        deserializers["Secret"](parseNode);

        var deserializedSecret = Assert.IsType<CreateSecretRequest>(model.Secret);
        Assert.Equal("test-secret", deserializedSecret.Name);
        Assert.Equal("test-value", deserializedSecret.Value);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateSecretRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalSecret = new CreateSecretRequest
        {
            Name = "test-secret",
            Value = "test-value"
        };
        var originalModel = new WrappedCreateSecretRequest
        {
            Secret = originalSecret
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateSecretRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedSecret = Assert.IsType<CreateSecretRequest>(deserializedModel.Secret);
        Assert.Equal(originalSecret.Name, deserializedSecret.Name);
        Assert.Equal(originalSecret.Value, deserializedSecret.Value);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateSecretRequest_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalSecret = new CreateSecretRequest
        {
            Name = "test-secret",
            Value = "test-value"
        };
        var originalModel = new WrappedCreateSecretRequest
        {
            Secret = originalSecret
        };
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateSecretRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedSecret = Assert.IsType<CreateSecretRequest>(deserializedModel.Secret);
        Assert.Equal(originalSecret.Name, deserializedSecret.Name);
        Assert.Equal(originalSecret.Value, deserializedSecret.Value);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
