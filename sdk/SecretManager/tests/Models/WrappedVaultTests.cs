using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedVaultモデルのテスト
/// </summary>
public class WrappedVaultTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedVault_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedVault.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedVault>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedVault_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedVault.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedVault_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedVault();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(2, deserializers.Count);
        Assert.Contains("is_ok", deserializers.Keys);
        Assert.Contains("Vault", deserializers.Keys);
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedVault_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedVault();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedVault_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedVault();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var vault = new Vault
        {
            Name = "test-vault",
            Description = "test-description"
        };
        parseNode.GetBoolValue().Returns(true);
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<Vault>>()).Returns(vault);

        deserializers["is_ok"](parseNode);
        deserializers["Vault"](parseNode);

        Assert.Equal(true, model.IsOk);
        Assert.NotNull(model.Vault);
        Assert.Equal("test-vault", model.Vault.Name);
        Assert.Equal("test-description", model.Vault.Description);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedVault_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new WrappedVault
        {
            IsOk = true,
            Vault = new Vault
            {
                Name = "test-vault",
                Description = "test-description"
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
        var deserializedModel = parseNode.GetObjectValue(WrappedVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        Assert.NotNull(deserializedModel.Vault);
        Assert.Equal("test-vault", deserializedModel.Vault.Name);
        Assert.Equal("test-description", deserializedModel.Vault.Description);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedVault_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalModel = new WrappedVault
        {
            IsOk = true,
            Vault = new Vault
            {
                Name = "test-vault",
                Description = "test-description"
            }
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
        var deserializedModel = parseNode.GetObjectValue(WrappedVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        Assert.NotNull(deserializedModel.Vault);
        Assert.Equal("test-vault", deserializedModel.Vault.Name);
        Assert.Equal("test-description", deserializedModel.Vault.Description);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
