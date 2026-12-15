using Sacloud.Sdk.Shared.Helpers;
using System;
using System.IO;

namespace Sacloud.Sdk.Shared.Profiles
{
    /// <summary>
    /// SDKのプロファイルディレクトリを解決します。
    /// </summary>
    internal static class ProfileDirectoryResolver
    {
        /// <summary>
        /// プロファイルディレクトリを解決します。
        /// </summary>
        /// <returns>プロファイルディレクトリの絶対パス</returns>
        internal static string Resolve()
        {
            return ResolveCore(
                name => Environment.GetEnvironmentVariable(name),
                () => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        }

        /// <summary>
        /// プロファイルディレクトリを解決します。
        /// </summary>
        /// <param name="environmentVariableResolver">環境変数を解決する関数</param>
        /// <param name="userHomeResolver">ユーザーホームディレクトリを解決する関数</param>
        /// <returns>プロファイルディレクトリの絶対パス</returns>
        private static string ResolveCore(
            Func<string, string> environmentVariableResolver,
            Func<string> userHomeResolver)
        {
            // SAKURA_PROFILE_DIR環境変数が設定されていればそれを使用する
            var profileDirectory = environmentVariableResolver("SAKURA_PROFILE_DIR");
            if (!string.IsNullOrWhiteSpace(profileDirectory))
            {
                return GetAbsolutePath(profileDirectory, "SAKURA_PROFILE_DIR", userHomeResolver);
            }

            // XDG_CONFIG_HOME環境変数が設定されていればそれを使用する
            var xdgConfigHome = environmentVariableResolver("XDG_CONFIG_HOME");
            if (!string.IsNullOrWhiteSpace(xdgConfigHome))
            {
                return Path.GetFullPath(Path.Combine(
                    GetAbsolutePath(xdgConfigHome, "XDG_CONFIG_HOME", userHomeResolver),
                    "sakura"));
            }

            // ホームディレクトリを使用する
            var home = userHomeResolver();
            if (string.IsNullOrWhiteSpace(home))
            {
                throw new InvalidOperationException("ユーザーホームディレクトリを解決できません。");
            }

            var sakuraDirectory = Path.Combine(home, ".config", "sakura");
            return Path.GetFullPath(sakuraDirectory);
        }

        /// <summary>
        /// 環境変数のパスの~を展開し、絶対パスであることを検証して正規化します。
        /// </summary>
        /// <param name="path">環境変数に指定されたパス</param>
        /// <param name="environmentVariableName">エラーメッセージに使用する環境変数名</param>
        /// <param name="userHomeResolver">ユーザーホームディレクトリを解決する関数</param>
        /// <returns>正規化された絶対パス</returns>
        private static string GetAbsolutePath(
            string path,
            string environmentVariableName,
            Func<string> userHomeResolver)
        {
            path = HomeDirectoryPathResolver.ExpandHomeDirectory(path, userHomeResolver);

            // ~の展開後も相対パスの場合は、作業ディレクトリ基準で補完せず例外にする
            if (!IsAbsolutePath(path))
            {
                throw new InvalidOperationException(
                    $"環境変数 {environmentVariableName} には絶対パスを指定してください。");
            }

            // 絶対パスであることを確認してから正規化する
            return Path.GetFullPath(path);
        }

        /// <summary>
        /// 実行環境のパス形式に従い、作業ディレクトリに依存しない絶対パスか判定します。
        /// </summary>
        /// <param name="path">判定するパス</param>
        /// <returns>絶対パスの場合はtrue</returns>
        private static bool IsAbsolutePath(string path)
        {
            // ルートを持たないパスは相対パスとして扱う
            if (!Path.IsPathRooted(path))
            {
                return false;
            }

            // 絶対パス化によってルートが補完されるパスは、作業ディレクトリに依存するため受け入れない
            var root = Path.GetPathRoot(path);
            var absoluteRoot = Path.GetPathRoot(Path.GetFullPath(path));
            return string.Equals(root, absoluteRoot, StringComparison.OrdinalIgnoreCase);
        }
    }
}