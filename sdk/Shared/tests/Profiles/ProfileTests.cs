using Sacloud.Sdk.Shared.Profiles;
using System.Text.Json;

namespace Sacloud.Sdk.Shared.Tests.Profiles;

/// <summary>
/// SacloudProfile のテストです。
/// </summary>
public class ProfileTests
{
    /// <summary>
    /// プロファイル名が空白の場合に例外をスローすることを確認します。
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_RejectsBlankName(string name)
    {
        var attributes = CreateAttributes();

        var exception = Assert.Throws<ArgumentException>(() =>
            new Profile(name, attributes, Path.GetTempPath()));

        Assert.Equal("name", exception.ParamName);
    }

    /// <summary>
    /// attributes が null の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Constructor_RejectsNullAttributes()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Profile("profile", null!, Path.GetTempPath()));

        Assert.Equal("attributes", exception.ParamName);
    }

    /// <summary>
    /// プロファイルディレクトリが空白の場合に例外をスローすることを確認します。
    /// </summary>
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_RejectsBlankDirectoryPath(string directoryPath)
    {
        var attributes = CreateAttributes();

        var exception = Assert.Throws<ArgumentException>(() =>
            new Profile("profile", attributes, directoryPath));

        Assert.Equal("directoryPath", exception.ParamName);
    }

    /// <summary>
    /// キーが null の場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void TryGetValue_RejectsNullKey()
    {
        var profile = new Profile("profile", CreateAttributes(), Path.GetTempPath());

        var exception = Assert.Throws<ArgumentNullException>(() => profile.TryGetValue(null!, out _));

        Assert.Equal("key", exception.ParamName);
    }

    private static IDictionary<string, JsonElement> CreateAttributes()
    {
        using var document = JsonDocument.Parse("{\"AccessToken\":\"token\"}");
        return new Dictionary<string, JsonElement>
        {
            ["AccessToken"] = document.RootElement.GetProperty("AccessToken").Clone()
        };
    }
}
