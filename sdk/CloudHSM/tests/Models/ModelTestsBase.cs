using System.Text;
using System.Text.Json;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;
using NSubstitute;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

public abstract class ModelTestsBase<T> where T : class, IParsable, IAdditionalDataHolder, new()
{
    protected abstract ParsableFactory<T> Factory { get; }
    protected abstract string SampleJson { get; }

    protected async Task<T> Parse(string json)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var node = await new JsonParseNodeFactory().GetRootParseNodeAsync("application/json", stream);
        return Assert.IsType<T>(node.GetObjectValue(Factory));
    }

    protected static JsonDocument Serialize(T model)
    {
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue(null, model);
        using var stream = writer.GetSerializedContent();
        return JsonDocument.Parse(stream);
    }

    private static void AssertJsonEqual(JsonElement expected, JsonElement actual)
    {
        Assert.Equal(expected.ValueKind, actual.ValueKind);
        switch (expected.ValueKind)
        {
            case JsonValueKind.Object:
                Assert.Equal(expected.EnumerateObject().Count(), actual.EnumerateObject().Count());
                foreach (var property in expected.EnumerateObject())
                    AssertJsonEqual(property.Value, actual.GetProperty(property.Name));
                break;
            case JsonValueKind.Array:
                Assert.Equal(expected.GetArrayLength(), actual.GetArrayLength());
                for (var i = 0; i < expected.GetArrayLength(); i++)
                    AssertJsonEqual(expected[i], actual[i]);
                break;
            case JsonValueKind.String:
                var expectedText = expected.GetString();
                var actualText = actual.GetString();
                if (expected.TryGetDateTimeOffset(out var expectedDate) && actual.TryGetDateTimeOffset(out var actualDate))
                    Assert.Equal(expectedDate, actualDate);
                else
                    Assert.Equal(expectedText, actualText);
                break;
            default:
                Assert.Equal(expected.GetRawText(), actual.GetRawText());
                break;
        }
    }

    [Fact]
    public void Constructor_InitializesEmptyAdditionalDataAndNullProperties()
    {
        var model = new T();

        Assert.NotNull(model.AdditionalData);
        Assert.Empty(model.AdditionalData);
        Assert.NotSame(model.AdditionalData, new T().AdditionalData);
        foreach (var property in typeof(T).GetProperties().Where(p => p.Name != nameof(IAdditionalDataHolder.AdditionalData)))
            Assert.Null(property.GetValue(model));
    }

    [Fact]
    public void CreateFromDiscriminatorValue_ReturnsNewModel()
    {
        var node = Substitute.For<IParseNode>();

        var model = Assert.IsType<T>(Factory(node));

        Assert.Empty(model.AdditionalData);
        Assert.NotSame(model, Factory(node));
    }

    [Fact]
    public void CreateFromDiscriminatorValue_WithNullNode_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Factory(null!));

        Assert.Equal("parseNode", exception.ParamName);
    }

    [Fact]
    public void GetFieldDeserializers_ReturnsDeclaredKeys()
    {
        using var sample = JsonDocument.Parse(SampleJson);
        var expectedKeys = sample.RootElement.EnumerateObject().Select(p => p.Name).OrderBy(n => n).ToArray();

        Assert.Equal(expectedKeys, new T().GetFieldDeserializers().Keys.OrderBy(n => n).ToArray());
    }

    [Fact]
    public async Task GetFieldDeserializers_AllActionsSetExpectedValues()
    {
        var model = new T();
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(SampleJson));
        var node = await new JsonParseNodeFactory().GetRootParseNodeAsync("application/json", stream);
        var deserializers = model.GetFieldDeserializers();

        foreach (var entry in deserializers)
        {
            var childNode = node.GetChildNode(entry.Key);
            Assert.NotNull(childNode);
            entry.Value(childNode);
        }

        using var expected = JsonDocument.Parse(SampleJson);
        using var actual = Serialize(model);
        AssertJsonEqual(expected.RootElement, actual.RootElement);
        Assert.Empty(model.AdditionalData);
    }

    [Fact]
    public void Serialize_WithNullWriter_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new T().Serialize(null!));

        Assert.Equal("writer", exception.ParamName);
    }

    [Fact]
    public async Task AllProperties_RoundTrip_PreservesJsonKeysAndValues()
    {
        var model = await Parse(SampleJson);
        Assert.Empty(model.AdditionalData);

        using var expected = JsonDocument.Parse(SampleJson);
        using var serialized = Serialize(model);
        AssertJsonEqual(expected.RootElement, serialized.RootElement);
        var restored = await Parse(serialized.RootElement.GetRawText());
        using var roundTrip = Serialize(restored);
        AssertJsonEqual(expected.RootElement, roundTrip.RootElement);
    }

    [Fact]
    public async Task AdditionalData_RoundTrip_PreservesUnknownValues()
    {
        const string json = """{"extra_key":"extra-value","extra_number":42,"extra_flag":false}""";
        var model = await Parse(json);

        Assert.Equal(3, model.AdditionalData.Count);
        Assert.Contains("extra_key", model.AdditionalData.Keys);
        Assert.Contains("extra_number", model.AdditionalData.Keys);
        Assert.Contains("extra_flag", model.AdditionalData.Keys);
        using var expected = JsonDocument.Parse(json);
        using var serialized = Serialize(model);
        AssertJsonEqual(expected.RootElement, serialized.RootElement);
        var restored = await Parse(serialized.RootElement.GetRawText());
        using var roundTrip = Serialize(restored);
        AssertJsonEqual(expected.RootElement, roundTrip.RootElement);
    }

    [Fact]
    public async Task NullProperties_DeserializeAsNullAndAreOmittedWhenSerialized()
    {
        var keys = new T().GetFieldDeserializers().Keys;
        var json = "{" + string.Join(",", keys.Select(key => JsonSerializer.Serialize(key) + ":null")) + "}";
        var model = await Parse(json);

        foreach (var property in typeof(T).GetProperties().Where(p => p.Name != nameof(IAdditionalDataHolder.AdditionalData)))
            Assert.Null(property.GetValue(model));
        Assert.Empty(model.AdditionalData);
        using var serialized = Serialize(model);
        Assert.Empty(serialized.RootElement.EnumerateObject());
    }
}
