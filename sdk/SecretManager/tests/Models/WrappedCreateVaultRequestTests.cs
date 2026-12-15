using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedCreateVaultRequestモデルのテスト
/// </summary>
public class WrappedCreateVaultRequestTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVaultRequest_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedCreateVaultRequest.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedCreateVaultRequest>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVaultRequest_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedCreateVaultRequest.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVaultRequest_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedCreateVaultRequest();

        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Single(deserializers);
        Assert.True(deserializers.ContainsKey("Vault"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVaultRequest_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedCreateVaultRequest();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVaultRequest_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedCreateVaultRequest();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        var vault = new CreateVaultRequest
        {
            Name = "test-vault",
            Description = "test-description",
            KmsKeyID = "test-kms-key",
            Tags = new() { "test-tag-1", "test-tag-2" }
        };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<CreateVaultRequest>>()).Returns(vault);
        deserializers["Vault"](parseNode);

        var deserializedVault = model.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal("test-vault", deserializedVault.Name);
        Assert.Equal("test-description", deserializedVault.Description);
        Assert.Equal("test-kms-key", deserializedVault.KmsKeyID);
        Assert.Equal(new[] { "test-tag-1", "test-tag-2" }, deserializedVault.Tags);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateVaultRequest_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalVault = new CreateVaultRequest
        {
            Name = "test-vault",
            Description = "test-description",
            KmsKeyID = "test-kms-key",
            Tags = new() { "test-tag-1", "test-tag-2" }
        };
        var originalModel = new WrappedCreateVaultRequest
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateVaultRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        var deserializedVault = deserializedModel.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal(originalVault.Name, deserializedVault.Name);
        Assert.Equal(originalVault.Description, deserializedVault.Description);
        Assert.Equal(originalVault.KmsKeyID, deserializedVault.KmsKeyID);
        Assert.Equal(originalVault.Tags, deserializedVault.Tags);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateVaultRequest_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalVault = new CreateVaultRequest
        {
            Name = "test-vault",
            Description = "test-description",
            KmsKeyID = "test-kms-key",
            Tags = new() { "test-tag-1", "test-tag-2" }
        };
        var originalModel = new WrappedCreateVaultRequest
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateVaultRequest.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));

        var deserializedVault = deserializedModel.Vault;
        Assert.NotNull(deserializedVault);
        Assert.Equal(originalVault.Name, deserializedVault.Name);
        Assert.Equal(originalVault.Description, deserializedVault.Description);
        Assert.Equal(originalVault.KmsKeyID, deserializedVault.KmsKeyID);
        Assert.Equal(originalVault.Tags, deserializedVault.Tags);
    }
}
