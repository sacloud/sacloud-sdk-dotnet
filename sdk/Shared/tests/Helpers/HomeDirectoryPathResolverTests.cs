using Sacloud.Sdk.Shared.Helpers;

namespace Sacloud.Sdk.Shared.Tests.Helpers;

/// <summary>
/// ホームディレクトリ表記を含むパス解決のテストです。
/// </summary>
public class HomeDirectoryPathResolverTests
{
    /// <summary>
    /// パス先頭の~をユーザーホームディレクトリへ展開することを確認します。
    /// </summary>
    [Theory]
    [InlineData("~/sample.txt", "sample.txt")]
    [InlineData("~\\sample.txt", "sample.txt")]
    [InlineData("~\\sub\\sample.txt", "sub/sample.txt")]
    public void ExpandHomeDirectory_ExpandsTildePrefix(string path, string relativePath)
    {
        var home = Path.Combine(Path.GetTempPath(), "sacloud-home");

        var result = HomeDirectoryPathResolver.ExpandHomeDirectory(path, () => home);

        Assert.Equal(
            Path.Combine(home, relativePath.Replace('/', Path.DirectorySeparatorChar)),
            result);
    }

    /// <summary>
    /// ~user形式や通常のパスを変更せず返すことを確認します。
    /// </summary>
    [Theory]
    [InlineData("~user/sample.txt")]
    [InlineData("relative/sample.txt")]
    [InlineData("/absolute/sample.txt")]
    public void ExpandHomeDirectory_LeavesPathsWithoutTildePrefixUnchanged(string path)
    {
        var result = HomeDirectoryPathResolver.ExpandHomeDirectory(
            path,
            () => throw new InvalidOperationException("ホームディレクトリは参照されない想定です。"));

        Assert.Equal(path, result);
    }

    /// <summary>
    /// ~の展開に必要なホームディレクトリを解決できない場合に例外をスローすることを確認します。
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ExpandHomeDirectory_ThrowsWhenHomeCannotBeResolved(string? home)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            HomeDirectoryPathResolver.ExpandHomeDirectory("~", () => home!));

        Assert.Equal("ユーザーホームディレクトリを解決できません。", exception.Message);
    }
}
