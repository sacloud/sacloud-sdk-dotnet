using System.Text;
using System.Text.Json;
using Microsoft.Kiota.Abstractions.Serialization;
using Microsoft.Kiota.Serialization.Json;

namespace Sacloud.Sdk.CloudHSM.Tests.Helpers;

internal static class ModelJsonTestHelper
{
    internal static async Task<T> Parse<T>(string json, ParsableFactory<T> factory) where T : IParsable
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        var node = await new JsonParseNodeFactory().GetRootParseNodeAsync("application/json", stream);
        return Assert.IsType<T>(node.GetObjectValue(factory));
    }

    internal static JsonDocument Serialize(IParsable model)
    {
        using var writer = new JsonSerializationWriter();
        writer.WriteObjectValue<IParsable>(null, model);
        using var stream = writer.GetSerializedContent();
        return JsonDocument.Parse(stream);
    }

    internal static void AssertJsonEqual(JsonElement expected, JsonElement actual)
    {
        Assert.Equal(expected.ValueKind, actual.ValueKind);
        if (expected.ValueKind == JsonValueKind.Object)
        {
            Assert.Equal(expected.EnumerateObject().Count(), actual.EnumerateObject().Count());
            foreach (var property in expected.EnumerateObject())
                AssertJsonEqual(property.Value, actual.GetProperty(property.Name));
        }
        else if (expected.ValueKind == JsonValueKind.Array)
        {
            Assert.Equal(expected.GetArrayLength(), actual.GetArrayLength());
            for (var i = 0; i < expected.GetArrayLength(); i++)
                AssertJsonEqual(expected[i], actual[i]);
        }
        else
        {
            Assert.Equal(expected.ToString(), actual.ToString());
        }
    }

    internal static async Task VerifyRequestPayload<T>(string example, ParsableFactory<T> factory, bool allowsId = false) where T : IParsable
    {
        var model = await Parse(example, factory);
        using var expected = JsonDocument.Parse(example);
        foreach (var property in expected.RootElement.EnumerateObject())
            Assert.Contains(property.Name, model.GetFieldDeserializers().Keys);
        using var actual = Serialize(model);
        AssertJsonEqual(expected.RootElement, actual.RootElement);
        var restored = await Parse(actual.RootElement.GetRawText(), factory);
        using var roundTrip = Serialize(restored);
        AssertJsonEqual(expected.RootElement, roundTrip.RootElement);
        Assert.DoesNotContain("CreatedAt", model.GetFieldDeserializers().Keys);
        Assert.DoesNotContain("Availability", model.GetFieldDeserializers().Keys);
        if (!allowsId)
            Assert.DoesNotContain("ID", model.GetFieldDeserializers().Keys);
    }

    internal static async Task VerifyResponseDatesAndEnums<T>(ParsableFactory<T> factory) where T : IParsable
    {
        var type = typeof(T);
        var values = new Dictionary<string, string>();
        foreach (var key in new[] { "Availability", "ServiceClass" })
        {
            var property = type.GetProperty(key);
            if (property == null) continue;
            var enumType = Nullable.GetUnderlyingType(property.PropertyType)!;
            Assert.Equal(type.Name + "_" + key, enumType.Name);
            var member = enumType.GetFields().First(f => f.IsLiteral);
            var attribute = (System.Runtime.Serialization.EnumMemberAttribute)Attribute.GetCustomAttribute(member, typeof(System.Runtime.Serialization.EnumMemberAttribute))!;
            values[key] = attribute.Value!;
        }
        var model = await Parse(JsonSerializer.Serialize(values), factory);
        foreach (var key in values.Keys)
            Assert.NotNull(type.GetProperty(key)!.GetValue(model));
        var date = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
        foreach (var key in new[] { "CreatedAt", "ModifiedAt" })
        {
            var property = type.GetProperty(key)!;
            Assert.Equal(typeof(DateTimeOffset?), property.PropertyType);
            property.SetValue(model, date);
        }
        using var json = Serialize(model);
        var restored = await Parse(json.RootElement.GetRawText(), factory);
        foreach (var key in new[] { "CreatedAt", "ModifiedAt", "Availability", "ServiceClass" })
        {
            var property = type.GetProperty(key);
            if (property == null) continue;
            if (property.SetMethod?.IsPublic == true)
            {
                Assert.True(json.RootElement.TryGetProperty(key, out _));
                Assert.Equal(property.GetValue(model), property.GetValue(restored));
            }
            else
            {
                Assert.False(json.RootElement.TryGetProperty(key, out _));
                Assert.Null(property.GetValue(restored));
            }
        }
    }
}
