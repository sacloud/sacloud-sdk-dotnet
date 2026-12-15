using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedVaultRequestモデルのテスト
/// </summary>
public class WrappedVaultRequestTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedVaultRequest_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedVaultRequest.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedVaultRequest>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedVaultRequest_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedVaultRequest.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedVaultRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedVaultRequest();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("Vault"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedVaultRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedVaultRequest();

        Assert.Throws<ArgumentNullException>(() => model.Serialize(null));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedVaultRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedVaultRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var vault = new VaultRequest
        {
            Name = "test-vault",
            Description = "test-description"
        };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<VaultRequest>>()).Returns(vault);
        deserializers["Vault"](parseNode);

        var deserializedVault = model.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal("test-vault", deserializedVault.Name);
        Assert.Equal("test-description", deserializedVault.Description);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedVaultRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalVault = new VaultRequest
        {
            Name = "test-vault",
            Description = "test-description",
            Tags = new List<string> { "test-tag-1", "test-tag-2" }
        };
        var originalModel = new WrappedVaultRequest
        {
            Vault = originalVault
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue(WrappedVaultRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedVault = deserializedModel.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal(originalVault.Name, deserializedVault.Name);
        Assert.Equal(originalVault.Description, deserializedVault.Description);
        Assert.NotNull(deserializedVault.Tags);
        Assert.Collection(
            deserializedVault.Tags,
            tag => Assert.Equal("test-tag-1", tag),
            tag => Assert.Equal("test-tag-2", tag));
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedVaultRequest_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalVault = new VaultRequest { Name = "test-vault" };
        var originalModel = new WrappedVaultRequest
        {
            Vault = originalVault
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
        var deserializedModel = parseNode.GetObjectValue(WrappedVaultRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedVault = deserializedModel.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal(originalVault.Name, deserializedVault.Name);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
    }
}
