using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedUnveilResponseモデルのテスト
/// </summary>
public class WrappedUnveilResponseTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilResponse_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedUnveilResponse.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedUnveilResponse>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilResponse_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedUnveilResponse.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilResponse_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedUnveilResponse();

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
    public void WrappedUnveilResponse_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedUnveilResponse();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedUnveilResponse_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedUnveilResponse();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        parseNode.GetBoolValue().Returns(true);
        deserializers["is_ok"](parseNode);
        Assert.Equal(true, model.IsOk);

        var secret = new UnveilResponse { Name = "test-secret" };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<UnveilResponse>>()).Returns(secret);
        deserializers["Secret"](parseNode);

        var deserializedSecret = Assert.IsType<UnveilResponse>(model.Secret);
        Assert.Equal("test-secret", deserializedSecret.Name);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedUnveilResponse_CanSerializeAndDeserializeWithAllProperties()
    {
        var secret = new UnveilResponse
        {
            Name = "test-secret",
            Value = "test-value",
            Version = 1
        };
        var originalModel = new WrappedUnveilResponse
        {
            IsOk = true,
            Secret = secret
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(WrappedUnveilResponse.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        var deserializedSecret = Assert.IsType<UnveilResponse>(deserializedModel.Secret);
        Assert.Equal(secret.Name, deserializedSecret.Name);
        Assert.Equal(secret.Value, deserializedSecret.Value);
        Assert.Equal(secret.Version, deserializedSecret.Version);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedUnveilResponse_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalModel = new WrappedUnveilResponse
        {
            IsOk = true,
            Secret = new UnveilResponse { Name = "test-secret" }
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
        var deserializedModel = parseNode.GetObjectValue(WrappedUnveilResponse.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        Assert.Equal("custom_value_1", deserializedModel.AdditionalData["custom_field_1"]?.ToString());
        Assert.Equal("42", deserializedModel.AdditionalData["custom_field_2"]?.ToString());
    }
}
