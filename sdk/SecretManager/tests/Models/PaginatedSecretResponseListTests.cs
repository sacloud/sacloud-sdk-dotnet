using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// PaginatedSecretResponseListモデルのテスト
/// </summary>
public class PaginatedSecretResponseListTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void PaginatedSecretResponseList_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = PaginatedSecretResponseList.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<PaginatedSecretResponseList>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void PaginatedSecretResponseList_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => PaginatedSecretResponseList.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void PaginatedSecretResponseList_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new PaginatedSecretResponseList();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(5, deserializers.Count);
        Assert.True(deserializers.ContainsKey("Count"));
        Assert.True(deserializers.ContainsKey("From"));
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("Secrets"));
        Assert.True(deserializers.ContainsKey("Total"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void PaginatedSecretResponseList_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new PaginatedSecretResponseList();

        Assert.Throws<ArgumentNullException>(() => model.Serialize(null));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void PaginatedSecretResponseList_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new PaginatedSecretResponseList();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        parseNode.GetIntValue().Returns(10);
        deserializers["Count"](parseNode);
        Assert.Equal(10, model.Count);

        parseNode.GetIntValue().Returns(0);
        deserializers["From"](parseNode);
        Assert.Equal(0, model.From);

        parseNode.GetBoolValue().Returns(true);
        deserializers["is_ok"](parseNode);
        Assert.Equal(true, model.IsOk);

        parseNode.GetIntValue().Returns(100);
        deserializers["Total"](parseNode);
        Assert.Equal(100, model.Total);

        var secretsList = new List<SecretResponse> { new() { Name = "test-secret" } };
        parseNode.GetCollectionOfObjectValues(Arg.Any<ParsableFactory<SecretResponse>>()).Returns(secretsList);
        deserializers["Secrets"](parseNode);
        Assert.NotNull(model.Secrets);
        Assert.Single(model.Secrets);
        Assert.Equal("test-secret", model.Secrets[0].Name);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task PaginatedSecretResponseList_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new PaginatedSecretResponseList
        {
            Count = 10,
            From = 0,
            IsOk = true,
            Total = 100,
            Secrets = new List<SecretResponse>
            {
                new() { Name = "test-secret-1" },
                new() { Name = "test-secret-2" }
            }
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(PaginatedSecretResponseList.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(10, deserializedModel.Count);
        Assert.Equal(0, deserializedModel.From);
        Assert.Equal(true, deserializedModel.IsOk);
        Assert.Equal(100, deserializedModel.Total);
        Assert.NotNull(deserializedModel.Secrets);
        Assert.Equal(2, deserializedModel.Secrets.Count);
        Assert.Equal("test-secret-1", deserializedModel.Secrets[0].Name);
        Assert.Equal("test-secret-2", deserializedModel.Secrets[1].Name);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task PaginatedSecretResponseList_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalModel = new PaginatedSecretResponseList
        {
            Count = 10,
            IsOk = true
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
        var deserializedModel = parseNode.GetObjectValue(PaginatedSecretResponseList.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(10, deserializedModel.Count);
        Assert.Equal(true, deserializedModel.IsOk);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
