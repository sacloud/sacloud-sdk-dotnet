using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedCreateSecretResponseモデルのテスト
/// </summary>
public class WrappedCreateSecretResponseTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretResponse_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedCreateSecretResponse.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedCreateSecretResponse>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretResponse_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedCreateSecretResponse.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretResponse_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedCreateSecretResponse();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("Secret"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretResponse_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedCreateSecretResponse();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateSecretResponse_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedCreateSecretResponse();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var secret = new CreateSecretResponse
        {
            Name = "test-secret",
            LatestVersion = 5
        };
        parseNode.GetBoolValue().Returns(true);
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<CreateSecretResponse>>()).Returns(secret);
        deserializers["is_ok"](parseNode);
        deserializers["Secret"](parseNode);

        Assert.Equal(true, model.IsOk);
        var deserializedSecret = Assert.IsType<CreateSecretResponse>(model.Secret);
        Assert.Equal("test-secret", deserializedSecret.Name);
        Assert.Equal(5, deserializedSecret.LatestVersion);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateSecretResponse_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalSecret = new CreateSecretResponse
        {
            Name = "test-secret",
            LatestVersion = 5
        };
        var originalModel = new WrappedCreateSecretResponse
        {
            IsOk = true,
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateSecretResponse.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        var deserializedSecret = Assert.IsType<CreateSecretResponse>(deserializedModel.Secret);
        Assert.Equal(originalSecret.Name, deserializedSecret.Name);
        Assert.Equal(originalSecret.LatestVersion, deserializedSecret.LatestVersion);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateSecretResponse_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalSecret = new CreateSecretResponse
        {
            Name = "test-secret",
            LatestVersion = 5
        };
        var originalModel = new WrappedCreateSecretResponse
        {
            IsOk = true,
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateSecretResponse.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        var deserializedSecret = Assert.IsType<CreateSecretResponse>(deserializedModel.Secret);
        Assert.Equal(originalSecret.Name, deserializedSecret.Name);
        Assert.Equal(originalSecret.LatestVersion, deserializedSecret.LatestVersion);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
