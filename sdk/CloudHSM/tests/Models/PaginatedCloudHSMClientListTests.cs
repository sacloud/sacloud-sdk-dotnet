using System.ComponentModel.DataAnnotations;
using System;
using Sacloud.Sdk.CloudHSM.Tests.Helpers;
using System.Collections.Generic;
using System.Text;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// PaginatedCloudHSMClientListモデルのテスト
/// </summary>
public class PaginatedCloudHSMClientListTests
{
    [Fact]
    public void Validation_AcceptsEmptyListAndFalseIsOk()
    {
        var model = new PaginatedCloudHSMClientList { Count = 0, From = 0, Total = 0, IsOk = false, Clients = new() };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task SuccessFlag_PreservesTrueFalseAndNull(bool? value)
    {
        var model = await ModelJsonTestHelper.Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}", PaginatedCloudHSMClientList.CreateFromDiscriminatorValue);
        Assert.Equal(typeof(bool?), typeof(PaginatedCloudHSMClientList).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = ModelJsonTestHelper.Serialize(model);
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
    }


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMClientList_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(5, deserializers.Count);
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("Clients"));
        Assert.True(deserializers.ContainsKey("Count"));
        Assert.True(deserializers.ContainsKey("From"));
        Assert.True(deserializers.ContainsKey("Total"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMClientList_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMClientList_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("is_ok"));

        parseNode.GetBoolValue().Returns(true);

        deserializers["is_ok"](parseNode);
        Assert.NotNull(model.IsOk);

        Assert.True(deserializers.ContainsKey("Clients"));

        parseNode.GetCollectionOfObjectValues<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>>()).Returns(new List<Sacloud.Sdk.CloudHSM.Models.CloudHSMClient>());

        deserializers["Clients"](parseNode);
        Assert.NotNull(model.Clients);

        Assert.True(deserializers.ContainsKey("Count"));

        parseNode.GetIntValue().Returns(123);

        deserializers["Count"](parseNode);
        Assert.NotNull(model.Count);

        Assert.True(deserializers.ContainsKey("From"));

        parseNode.GetIntValue().Returns(123);

        deserializers["From"](parseNode);
        Assert.NotNull(model.From);

        Assert.True(deserializers.ContainsKey("Total"));

        parseNode.GetIntValue().Returns(123);

        deserializers["Total"](parseNode);
        Assert.NotNull(model.Total);
    }

    /// <summary>
    /// すべてのプロパティでシリアライズとデシリアライズができることを確認
    /// </summary>
    [Fact]
    public async Task PaginatedCloudHSMClientList_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList();
        originalModel.Clients = [];
        originalModel.Count = 1;
        originalModel.From = 1;
        originalModel.Total = 1;
        originalModel.IsOk = true;

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList>(global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.Clients);
        Assert.Equal(originalModel.Count, deserializedModel!.Count);
        Assert.Equal(originalModel.From, deserializedModel!.From);
        Assert.Equal(originalModel.Total, deserializedModel!.Total);
        Assert.Equal(originalModel.IsOk, deserializedModel!.IsOk);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task PaginatedCloudHSMClientList_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList
        {
            AdditionalData = new Dictionary<string, object>
            {
                { "extra_key", "extra-value" },
            },
        };

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, model);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList>(global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMClientList.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }
}
