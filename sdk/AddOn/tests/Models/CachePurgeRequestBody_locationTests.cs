using Sacloud.Sdk.AddOn.Models;
using System.Reflection;
using System.Runtime.Serialization;

namespace Sacloud.Sdk.AddOn.Tests.Models;

/// <summary>
/// CachePurgeRequestBody_location Enumのテスト
/// </summary>
public class CachePurgeRequestBody_locationTests
{
    /// <summary>
    /// すべてのEnum値が定義されていることを確認
    /// </summary>
    [Fact]
    public void CachePurgeRequestBody_location_HasExpectedValues()
    {
        var values = Enum.GetValues<CachePurgeRequestBody_location>();
        Assert.Contains(CachePurgeRequestBody_location.Japaneast, values);
    }

    /// <summary>
    /// EnumMember属性が正しく設定されていることを確認: Japaneast
    /// </summary>
    [Fact]
    public void CachePurgeRequestBody_location_Japaneast_HasCorrectEnumMemberAttribute()
    {
        var field = typeof(CachePurgeRequestBody_location).GetField(nameof(CachePurgeRequestBody_location.Japaneast));
        var attribute = field?.GetCustomAttribute<EnumMemberAttribute>();

        Assert.NotNull(attribute);
        Assert.Equal("japaneast", attribute.Value);
    }
}