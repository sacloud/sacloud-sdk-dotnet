using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Sacloud.Sdk.Shared.Profiles
{
    /// <summary>
    /// SDKのプロファイルを表します。
    /// </summary>
    internal sealed class Profile
    {
        /// <summary>
        /// プロファイルを初期化します。
        /// </summary>
        /// <param name="name">プロファイル名</param>
        /// <param name="attributes">プロファイルの設定値</param>
        /// <param name="directoryPath">プロファイルを格納するディレクトリ</param>
        public Profile(
            string name,
            IDictionary<string, JsonElement> attributes,
            string directoryPath,
            string configurationFilePath = null)
        {
            // プロファイル名が空でないことを確認する
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("プロファイル名を指定してください。", nameof(name));
            }

            // 設定値がnullでないことを確認する
            if (attributes == null)
            {
                throw new ArgumentNullException(nameof(attributes));
            }

            // プロファイルディレクトリが空でないことを確認する
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException("プロファイルディレクトリを指定してください。", nameof(directoryPath));
            }

            Name = name;
            Attributes = new Dictionary<string, JsonElement>(attributes, StringComparer.Ordinal);
            DirectoryPath = Path.GetFullPath(directoryPath);
            ConfigurationFilePath = configurationFilePath ?? Path.Combine(DirectoryPath, Name, "config.yaml");
        }

        /// <summary>
        /// プロファイル名を取得します。
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// プロファイルの設定値を取得します。
        /// </summary>
        public IDictionary<string, JsonElement> Attributes { get; }

        /// <summary>
        /// プロファイルを格納するディレクトリを取得します。
        /// </summary>
        public string DirectoryPath { get; }

        /// <summary>
        /// プロファイルの設定ファイルパスを取得します。
        /// </summary>
        public string ConfigurationFilePath
        {
            get;
        }

        /// <summary>
        /// 指定した設定値を取得します。
        /// </summary>
        /// <param name="key">設定キー</param>
        /// <param name="value">設定値</param>
        /// <returns>設定値が存在する場合はtrue</returns>
        public bool TryGetValue(string key, out JsonElement value)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            return Attributes.TryGetValue(key, out value);
        }
    }
}