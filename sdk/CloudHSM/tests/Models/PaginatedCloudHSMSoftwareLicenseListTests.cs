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
/// PaginatedCloudHSMSoftwareLicenseListモデルのテスト
/// </summary>
public class PaginatedCloudHSMSoftwareLicenseListTests
{
    [Fact]
    public void Validation_AcceptsEmptyListAndFalseIsOk()
    {
        var model = new PaginatedCloudHSMSoftwareLicenseList { Count = 0, From = 0, Total = 0, IsOk = false, Licenses = new() };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
    }

    [Theory]
    [InlineData(nameof(PaginatedCloudHSMSoftwareLicenseList.Count))]
    [InlineData(nameof(PaginatedCloudHSMSoftwareLicenseList.From))]
    [InlineData(nameof(PaginatedCloudHSMSoftwareLicenseList.IsOk))]
    public void Validation_AcceptsMissingResponseField(string propertyName)
    {
        var model = new PaginatedCloudHSMSoftwareLicenseList { Count = 0, From = 0, Total = 0, IsOk = false, Licenses = new() };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
        typeof(PaginatedCloudHSMSoftwareLicenseList).GetProperty(propertyName)!.SetValue(model, null);
        var results = new List<ValidationResult>();

        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), results, true));
        Assert.Empty(results);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task SuccessFlag_PreservesTrueFalseAndNull(bool? value)
    {
        var model = await ModelJsonTestHelper.Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}", PaginatedCloudHSMSoftwareLicenseList.CreateFromDiscriminatorValue);
        Assert.Equal(typeof(bool?), typeof(PaginatedCloudHSMSoftwareLicenseList).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = ModelJsonTestHelper.Serialize(model);
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
    }

    [Fact]
    public async Task LicenseList_UsesDeclaredKey()
    {
        var model = await ModelJsonTestHelper.Parse("""{"Count":1,"From":0,"Total":1,"is_ok":true,"Licenses":[{"ID":"license-1"}]}""", PaginatedCloudHSMSoftwareLicenseList.CreateFromDiscriminatorValue);
        Assert.Equal("license-1", Assert.Single(model.Licenses!).ID);
        Assert.True(model.IsOk);
        Assert.DoesNotContain("CloudHSMs", model.GetFieldDeserializers().Keys);
    }


    /// <summary>
    /// GetFieldDeserializersが正しいマッピングを返すことを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMSoftwareLicenseList_GetFieldDeserializers_ReturnsCorrectMappings()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList();
        var deserializers = model.GetFieldDeserializers();

        Assert.NotNull(deserializers);
        Assert.Equal(5, deserializers.Count);
        Assert.True(deserializers.ContainsKey("is_ok"));
        Assert.True(deserializers.ContainsKey("Licenses"));
        Assert.True(deserializers.ContainsKey("Count"));
        Assert.True(deserializers.ContainsKey("From"));
        Assert.True(deserializers.ContainsKey("Total"));
    }

    /// <summary>
    /// Serializeがnullライターで例外をスローすることを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMSoftwareLicenseList_Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList();
        Assert.Throws<ArgumentNullException>(() => model.Serialize(null!));
    }

    /// <summary>
    /// GetFieldDeserializersのすべてのアクションが正しく動作することを確認
    /// </summary>
    [Fact]
    public void PaginatedCloudHSMSoftwareLicenseList_GetFieldDeserializers_AllActionsWorkCorrectly()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList();
        var deserializers = model.GetFieldDeserializers();
        var parseNode = Substitute.For<IParseNode>();

        Assert.True(deserializers.ContainsKey("Licenses"));

        parseNode.GetCollectionOfObjectValues<Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicense>(Arg.Any<ParsableFactory<Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicense>>()).Returns(new List<Sacloud.Sdk.CloudHSM.Models.CloudHSMSoftwareLicense>());

        deserializers["Licenses"](parseNode);
        Assert.NotNull(model.Licenses);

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
    public async Task PaginatedCloudHSMSoftwareLicenseList_CanSerializeAndDeserializeWithAllProperties()
    {
        var originalModel = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList();
        originalModel.Licenses = [];
        originalModel.Count = 1;
        originalModel.From = 1;
        originalModel.Total = 1;

        using var serializeStream = new MemoryStream();
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, originalModel);
        var content = writer.GetSerializedContent();
        content.CopyTo(serializeStream);

        serializeStream.Position = 0;
        var parseNodeFactory = new JsonParseNodeFactory();
        var parseNode = await parseNodeFactory.GetRootParseNodeAsync("application/json", serializeStream);
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList>(global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList.CreateFromDiscriminatorValue);
        Assert.NotNull(deserializedModel);
        Assert.NotNull(deserializedModel!.Licenses);
        Assert.Equal(originalModel.Count, deserializedModel!.Count);
        Assert.Equal(originalModel.From, deserializedModel!.From);
        Assert.Equal(originalModel.Total, deserializedModel!.Total);
    }

    /// <summary>
    /// AdditionalDataが往復シリアライズで保持されることを確認
    /// </summary>
    [Fact]
    public async Task PaginatedCloudHSMSoftwareLicenseList_AdditionalData_RoundTrip_PreservesSerializedKeys()
    {
        var model = new global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList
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
        var deserializedModel = parseNode.GetObjectValue<global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList>(global::Sacloud.Sdk.CloudHSM.Models.PaginatedCloudHSMSoftwareLicenseList.CreateFromDiscriminatorValue);

        Assert.NotNull(deserializedModel);
        Assert.True(deserializedModel!.AdditionalData.ContainsKey("extra_key"));
    }
}
