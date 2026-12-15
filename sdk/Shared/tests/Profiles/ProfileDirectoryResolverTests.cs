using Sacloud.Sdk.Shared.Profiles;
using System.Reflection;

namespace Sacloud.Sdk.Shared.Tests.Profiles;

/// <summary>
/// プロファイルディレクトリ解決のテストです。
/// </summary>
public class ProfileDirectoryResolverTests
{
    /// <summary>
    /// 実際の環境変数とユーザーホームディレクトリからプロファイルディレクトリを解決することを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesEnvironmentAndUserHomeResolvers()
    {
        var sakuraDirectory = Environment.GetEnvironmentVariable("SAKURA_PROFILE_DIR");
        var xdgConfigHome = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
        var environment = new Dictionary<string, string>
        {
            ["SAKURA_PROFILE_DIR"] = sakuraDirectory ?? "",
            ["XDG_CONFIG_HOME"] = xdgConfigHome ?? ""
        };
        var expected = ResolveWithEnvironment(
            environment,
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

        var result = ProfileDirectoryResolver.Resolve();

        Assert.Equal(expected, result);
    }

    /// <summary>
    /// SAKURA_PROFILE_DIRがXDG_CONFIG_HOMEより優先されることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_PrefersSakuraProfileDirectory()
    {
        var sakuraDirectory = Path.Combine(Path.GetTempPath(), "sacloud-profile-root");
        var environment = new Dictionary<string, string>
        {
            ["SAKURA_PROFILE_DIR"] = sakuraDirectory,
            ["XDG_CONFIG_HOME"] = Path.Combine(Path.GetTempPath(), "xdg")
        };

        var result = ResolveWithEnvironment(environment, Path.GetTempPath());

        Assert.Equal(Path.GetFullPath(sakuraDirectory), result);
    }

    /// <summary>
    /// SAKURA_PROFILE_DIRに相対パスが指定された場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenSakuraProfileDirectoryIsRelative()
    {
        var environment = new Dictionary<string, string>
        {
            ["SAKURA_PROFILE_DIR"] = Path.Combine("relative", "profile-root")
        };

        var exception = Assert.Throws<TargetInvocationException>(() =>
            ResolveWithEnvironment(environment, Path.GetTempPath()));

        var innerException = Assert.IsType<InvalidOperationException>(exception.InnerException);
        Assert.Equal(
            "環境変数 SAKURA_PROFILE_DIR には絶対パスを指定してください。",
            innerException.Message);
    }

    /// <summary>
    /// 両環境変数の先頭の~をユーザーホームディレクトリとして解決することを確認します。
    /// </summary>
    [Theory]
    [InlineData("SAKURA_PROFILE_DIR", "")]
    [InlineData("SAKURA_PROFILE_DIR", "sacloud-profile-root")]
    [InlineData("XDG_CONFIG_HOME", "")]
    [InlineData("XDG_CONFIG_HOME", "sacloud-profile-root")]
    public void Resolve_ExpandsHomeDirectory(string variableName, string subdirectory)
    {
        var home = Path.Combine(Path.GetTempPath(), $"sacloud-home-{Path.GetRandomFileName()}");
        var environment = new Dictionary<string, string>
        {
            [variableName] = Path.Combine("~", subdirectory)
        };

        var result = ResolveWithEnvironment(environment, home);

        var expected = Path.Combine(home, subdirectory);
        if (variableName == "XDG_CONFIG_HOME")
        {
            expected = Path.Combine(expected, "sakura");
        }

        Assert.Equal(Path.GetFullPath(expected), result);
    }

    /// <summary>
    /// ~の展開後にも絶対パスが必要であることを確認します。
    /// </summary>
    [Theory]
    [InlineData("SAKURA_PROFILE_DIR")]
    [InlineData("XDG_CONFIG_HOME")]
    public void Resolve_ThrowsWhenExpandedHomeIsRelative(string variableName)
    {
        var environment = new Dictionary<string, string>
        {
            [variableName] = "~"
        };

        var exception = Assert.Throws<TargetInvocationException>(() =>
            ResolveWithEnvironment(environment, "relative-home"));

        var innerException = Assert.IsType<InvalidOperationException>(exception.InnerException);
        Assert.Equal(
            $"環境変数 {variableName} には絶対パスを指定してください。",
            innerException.Message);
    }

    /// <summary>
    /// SAKURA_PROFILE_DIRが未設定の場合にXDG_CONFIG_HOME/sakuraを使用することを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesXdgSakuraDirectoryWhenSakuraProfileDirectoryIsMissing()
    {
        var xdgConfigHome = Path.Combine(Path.GetTempPath(), "sacloud-xdg-config");
        var environment = new Dictionary<string, string>
        {
            ["XDG_CONFIG_HOME"] = xdgConfigHome
        };

        var result = ResolveWithEnvironment(environment, Path.GetTempPath());

        Assert.Equal(Path.GetFullPath(Path.Combine(xdgConfigHome, "sakura")), result);
    }

    /// <summary>
    /// XDG_CONFIG_HOMEに相対パスが指定された場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenXdgConfigHomeIsRelative()
    {
        var environment = new Dictionary<string, string>
        {
            ["XDG_CONFIG_HOME"] = Path.Combine("relative", "xdg")
        };

        var exception = Assert.Throws<TargetInvocationException>(() =>
            ResolveWithEnvironment(environment, Path.GetTempPath()));

        var innerException = Assert.IsType<InvalidOperationException>(exception.InnerException);
        Assert.Equal(
            "環境変数 XDG_CONFIG_HOME には絶対パスを指定してください。",
            innerException.Message);
    }

    /// <summary>
    /// ホームディレクトリを使用することを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesExistingHomeSakuraDirectory()
    {
        var home = Path.Combine(Path.GetTempPath(), $"sacloud-home-{Path.GetRandomFileName()}");
        var sakuraDirectory = Path.Combine(home, ".config", "sakura");
        Directory.CreateDirectory(sakuraDirectory);

        try
        {
            var result = ResolveWithHome(home);

            Assert.Equal(Path.GetFullPath(sakuraDirectory), result);
        }
        finally
        {
            Directory.Delete(home, true);
        }
    }

    /// <summary>
    /// <summary>
    /// 保存先がない場合に新しい既定ディレクトリを選択することを確認します。
    /// </summary>
    [Fact]
    public void Resolve_UsesHomeSakuraDirectoryWhenNoDirectoryExists()
    {
        var home = Path.Combine(Path.GetTempPath(), $"sacloud-home-{Path.GetRandomFileName()}");
        Directory.CreateDirectory(home);

        try
        {
            var result = ResolveWithHome(home);

            Assert.Equal(Path.GetFullPath(Path.Combine(home, ".config", "sakura")), result);
        }
        finally
        {
            Directory.Delete(home, true);
        }
    }

    /// <summary>
    /// ユーザーホームディレクトリを解決できない場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void Resolve_ThrowsWhenUserHomeCannotBeResolved()
    {
        var method = typeof(ProfileDirectoryResolver).GetMethod(
            "ResolveCore",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        var exception = Assert.Throws<TargetInvocationException>(() =>
            method!.Invoke(null, new object[]
            {
                (Func<string, string?>)(_ => null),
                (Func<string>)(() => "   ")
            }));

        var innerException = Assert.IsType<InvalidOperationException>(exception.InnerException);
        Assert.Equal("ユーザーホームディレクトリを解決できません。", innerException.Message);
    }

    private static string ResolveWithHome(string home)
    {
        return ResolveWithEnvironment(new Dictionary<string, string>(), home);
    }

    private static string ResolveWithEnvironment(IDictionary<string, string> environment, string home)
    {
        var method = typeof(ProfileDirectoryResolver).GetMethod(
            "ResolveCore",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.NotNull(method);

        return (string)method!.Invoke(null, new object[]
        {
            (Func<string, string?>)(key => environment.TryGetValue(key, out var value) ? value : null),
            (Func<string>)(() => home)
        })!;
    }
}
