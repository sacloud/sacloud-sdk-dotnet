using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.Sdk.SecretManager.Tests.Models;

/// <summary>
/// WrappedCreateVaultモデルのテスト
/// </summary>
public class WrappedCreateVaultTests
{
    /// <summary>
    /// CreateFromDiscriminatorValueが正しくインスタンスを生成することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVault_CreateFromDiscriminatorValue_ReturnsInstance()
    {
        var parseNode = Substitute.For<IParseNode>();

        var result = WrappedCreateVault.CreateFromDiscriminatorValue(parseNode);

        Assert.NotNull(result);
        Assert.IsType<WrappedCreateVault>(result);
    }

    /// <summary>
    /// CreateFromDiscriminatorValueがnullのparseNodeで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVault_CreateFromDiscriminatorValue_WithNullParseNode_ThrowsArgumentNullException()
    {
        IParseNode? parseNode = null;

        Assert.Throws<ArgumentNullException>(() => WrappedCreateVault.CreateFromDiscriminatorValue(parseNode));
    }

    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVault_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new WrappedCreateVault();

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
    public void WrappedCreateVault_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new WrappedCreateVault();
        ISerializationWriter? writer = null;

        Assert.Throws<ArgumentNullException>(() => model.Serialize(writer));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void WrappedCreateVault_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new WrappedCreateVault();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();
        parseNode.GetBoolValue().Returns(true);

        var vault = new CreateVault
        {
            Name = "test-vault",
            Description = "test-description"
        };
        parseNode.GetObjectValue(Arg.Any<ParsableFactory<CreateVault>>()).Returns(vault);

        deserializers["is_ok"](parseNode);
        deserializers["Vault"](parseNode);

        Assert.Equal(true, model.IsOk);
        var deserializedVault = Assert.IsType<CreateVault>(model.Vault);
        Assert.Equal("test-vault", deserializedVault.Name);
        Assert.Equal("test-description", deserializedVault.Description);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateVault_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalVault = new CreateVault
        {
            Name = "test-vault",
            Description = "test-description"
        };
        var originalModel = new WrappedCreateVault
        {
            IsOk = true,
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        var deserializedVault = Assert.IsType<CreateVault>(deserializedModel.Vault);
        Assert.Equal("test-vault", deserializedVault.Name);
        Assert.Equal("test-description", deserializedVault.Description);
    }

    /// <summary>
    /// AdditionalDataでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task WrappedCreateVault_CanSerializeAndDeserializeWithAdditionalData()
    {
        var originalVault = new CreateVault
        {
            Name = "test-vault",
            Description = "test-description"
        };
        var originalModel = new WrappedCreateVault
        {
            IsOk = true,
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
        var deserializedModel = parseNode.GetObjectValue(WrappedCreateVault.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.Equal(true, deserializedModel.IsOk);
        var deserializedVault = Assert.IsType<CreateVault>(deserializedModel.Vault);
        Assert.Equal("test-vault", deserializedVault.Name);
        Assert.Equal("test-description", deserializedVault.Description);
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_1"));
        Assert.True(deserializedModel.AdditionalData.ContainsKey("custom_field_2"));
        Assert.Equal("custom_value_1", deserializedModel.AdditionalData["custom_field_1"]);
        Assert.Equal(42, Convert.ToInt32(deserializedModel.AdditionalData["custom_field_2"]));
    }
}
