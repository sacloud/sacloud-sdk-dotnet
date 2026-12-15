using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// CreateVaultモデルのテスト
/// </summary>
public class CreateVaultTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void CreateVault_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = CreateVault.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<CreateVault>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void CreateVault_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => CreateVault.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void CreateVault_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new CreateVault();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(7, deserializers.Count);
        Assert.True(deserializers.ContainsKey("CreatedAt"));
        Assert.True(deserializers.ContainsKey("Description"));
        Assert.True(deserializers.ContainsKey("ID"));
        Assert.True(deserializers.ContainsKey("KmsKeyID"));
        Assert.True(deserializers.ContainsKey("ModifiedAt"));
        Assert.True(deserializers.ContainsKey("Name"));
        Assert.True(deserializers.ContainsKey("Tags"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void CreateVault_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new CreateVault();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void CreateVault_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new CreateVault();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var createdAt = new DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero);
        parseNode.GetDateTimeOffsetValue().Returns(createdAt);
        deserializers["CreatedAt"](parseNode);
        Assert.Equal(createdAt, model.CreatedAt);

        parseNode.GetStringValue().Returns("test-description");
        deserializers["Description"](parseNode);
        Assert.Equal("test-description", model.Description);

        parseNode.GetStringValue().Returns("test-id");
        deserializers["ID"](parseNode);
        Assert.Equal("test-id", model.ID);

        parseNode.GetStringValue().Returns("test-kms-key-id");
        deserializers["KmsKeyID"](parseNode);
        Assert.Equal("test-kms-key-id", model.KmsKeyID);

        var modifiedAt = new DateTimeOffset(2025, 2, 3, 4, 5, 6, TimeSpan.FromHours(9));
        parseNode.GetDateTimeOffsetValue().Returns(modifiedAt);
        deserializers["ModifiedAt"](parseNode);
        Assert.Equal(modifiedAt, model.ModifiedAt);

        parseNode.GetStringValue().Returns("test-name");
        deserializers["Name"](parseNode);
        Assert.Equal("test-name", model.Name);

        var tags = new List<string> { "tag1", "tag2" };
        parseNode.GetCollectionOfPrimitiveValues<string>().Returns(tags);
        deserializers["Tags"](parseNode);
        Assert.NotNull(model.Tags);
        Assert.Equal(tags, model.Tags);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task CreateVault_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new CreateVault
        {
            CreatedAt = new DateTimeOffset(2025, 1, 2, 3, 4, 5, TimeSpan.Zero),
            Description = "test-description",
            KmsKeyID = "test-kms-key-id",
            ModifiedAt = new DateTimeOffset(2025, 2, 3, 4, 5, 6, TimeSpan.FromHours(9)),
            Name = "test-name",
            Tags = new List<string> { "tag1", "tag2" }
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(CreateVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(originalModel.CreatedAt, deserializedModel.CreatedAt);
        Assert.Equal(originalModel.CreatedAt?.Offset, deserializedModel.CreatedAt?.Offset);
        Assert.Equal(originalModel.Description, deserializedModel.Description);
        Assert.Equal(originalModel.KmsKeyID, deserializedModel.KmsKeyID);
        Assert.Equal(originalModel.ModifiedAt, deserializedModel.ModifiedAt);
        Assert.Equal(originalModel.ModifiedAt?.Offset, deserializedModel.ModifiedAt?.Offset);
        Assert.Equal(originalModel.Name, deserializedModel.Name);
        Assert.NotNull(deserializedModel.Tags);
        Assert.Equal(originalModel.Tags, deserializedModel.Tags);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task CreateVault_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalModel = new CreateVault
        {
            Name = "test-name"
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
        var deserializedModel = parseNode.GetObjectValue(CreateVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(originalModel.Name, deserializedModel.Name);
        Assert.Equal("custom_value_1", deserializedModel.AdditionalData["custom_field_1"]);
        Assert.Equal("42", deserializedModel.AdditionalData["custom_field_2"].ToString());
    }
}
