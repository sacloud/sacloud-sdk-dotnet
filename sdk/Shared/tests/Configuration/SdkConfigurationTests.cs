using Sacloud.Sdk.Shared.Configuration;

namespace Sacloud.Sdk.Shared.Tests.Configuration;

/// <summary>
/// 解決済みSDK設定モデルのテストです。
/// </summary>
public class SdkConfigurationTests
{
    /// <summary>
    /// serviceName が null の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void TryGetEndpoint_RejectsNullServiceName()
    {
        var configuration = new SdkConfiguration(
            "profile",
            null,
            null,
            null,
            null,
            null,
            null,
            new Dictionary<string, string>());

        var exception = Assert.Throws<ArgumentNullException>(() => configuration.TryGetEndpoint(null!, out _));

        Assert.Equal("serviceName", exception.ParamName);
    }
}
