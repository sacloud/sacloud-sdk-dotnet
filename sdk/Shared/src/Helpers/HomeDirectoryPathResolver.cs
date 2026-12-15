using System;
using System.IO;

namespace Sacloud.Sdk.Shared.Helpers
{
    /// <summary>
    /// パスに含まれるホームディレクトリ表記を解決します。
    /// </summary>
    internal static class HomeDirectoryPathResolver
    {
        /// <summary>
        /// パスの先頭にある~をユーザーホームディレクトリへ展開します。
        /// </summary>
        /// <param name="path">展開するパス</param>
        /// <returns>~を展開したパス</returns>
        internal static string ExpandHomeDirectory(string path)
        {
            return ExpandHomeDirectory(
                path,
                () => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
        }

        internal static string ExpandHomeDirectory(
            string path,
            Func<string> userHomeResolver)
        {
            // 先頭要素が~の場合のみ展開し、~userなどは展開しない
            if (!string.IsNullOrEmpty(path) &&
                path[0] == '~' &&
                (path.Length == 1 || IsDirectorySeparator(path[1])))
            {
                // 展開に必要なホームディレクトリを解決できなければ例外にする
                var userHome = userHomeResolver();
                if (string.IsNullOrWhiteSpace(userHome))
                {
                    throw new InvalidOperationException("ユーザーホームディレクトリを解決できません。");
                }

                // 後続パスがルート付きと解釈されないように区切り文字を除いて結合する
                path = Path.Combine(
                    userHome,
                    path.Substring(1)
                        .TrimStart('/', '\\')
                        .Replace('\\', Path.DirectorySeparatorChar)
                        .Replace('/', Path.DirectorySeparatorChar));
            }

            return path;
        }

        private static bool IsDirectorySeparator(char value)
        {
            return value == '/' || value == '\\';
        }
    }
}
