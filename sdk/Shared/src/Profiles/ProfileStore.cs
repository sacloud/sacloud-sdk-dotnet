using Sacloud.Sdk.Shared.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using YamlDotNet.RepresentationModel;

namespace Sacloud.Sdk.Shared.Profiles
{
    /// <summary>
    /// SDKのプロファイルを読み込みます。
    /// </summary>
    internal sealed class ProfileStore
    {
        // 現在のプロファイル名を指定するファイル名
        private const string CurrentProfileFileName = "current";

        // プロファイル設定のファイル名
        private const string ConfigurationFileName = "config.yaml";

        // credentialsセクションのYAMLキーとプロファイル属性名の対応表。
        private static readonly (string YamlKey, string PropertyName)[] CredentialAttributeMappings =
        {
            ("access_token", nameof(SdkConfiguration.AccessToken)),
            ("access_token_secret", nameof(SdkConfiguration.AccessTokenSecret)),
            ("service_principal_id", nameof(SdkConfiguration.ServicePrincipalID)),
            ("service_principal_key_kid", nameof(SdkConfiguration.ServicePrincipalKeyKID)),
            ("private_key", nameof(SdkConfiguration.PrivateKey)),
            ("private_key_path", nameof(SdkConfiguration.PrivateKeyPEMPath)),
        };

        /// <summary>
        /// 指定したディレクトリを使用するプロファイルストアを初期化します。
        /// </summary>
        /// <param name="directoryPath">プロファイルディレクトリ</param>
        public ProfileStore(string directoryPath)
        {
            // ディレクトリパスが空でないことを確認する
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                throw new ArgumentException("プロファイルディレクトリを指定してください。", nameof(directoryPath));
            }

            DirectoryPath = Path.GetFullPath(directoryPath);
        }

        /// <summary>
        /// プロファイルディレクトリを取得します。
        /// </summary>
        public string DirectoryPath { get; }

        /// <summary>
        /// 保存されているプロファイル名を取得します。
        /// </summary>
        /// <returns>プロファイル名の一覧</returns>
        public IReadOnlyList<string> List()
        {
            // プロファイルディレクトリが存在するか確認する
            if (!Directory.Exists(DirectoryPath))
            {
                return new List<string>();
            }

            // プロファイルディレクトリ配下のディレクトリを取得し、設定ファイルが存在するものだけを返す
            return Directory.GetDirectories(DirectoryPath)
                .Where(HasConfigurationFile)
                .Select(Path.GetFileName)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// 指定したプロファイルを読み込みます。
        /// </summary>
        /// <param name="name">プロファイル名</param>
        /// <returns>読み込んだプロファイル</returns>
        public Profile Read(string name)
        {
            // プロファイル名を検証し、設定ファイルのパスを取得する
            var profileName = ValidateProfileName(name);
            var path = FindConfigurationFilePath(profileName);
            var attributes = ReadYamlAttributes(path);

            // 読み込んだ属性を使用してSDKにプロファイルを設定する
            return new Profile(profileName, attributes, DirectoryPath, path);
        }

        /// <summary>
        /// 現在のプロファイル名を取得します。
        /// </summary>
        /// <returns>現在のプロファイル名。未設定の場合はnull</returns>
        public string GetCurrentName()
        {
            // 現在のプロファイル名を取得する
            var path = Path.Combine(DirectoryPath, CurrentProfileFileName);
            if (!File.Exists(path))
            {
                return null;
            }

            // ファイルから現在のプロファイル名を読み込む
            var name = File.ReadAllText(path).Trim();
            return string.IsNullOrEmpty(name) ? null : ValidateProfileName(name);
        }

        /// <summary>
        /// プロファイル名からプロファイルディレクトリのパスを作成します。
        /// </summary>
        private string GetProfileDirectoryPath(string name)
        {
            return Path.Combine(DirectoryPath, ValidateProfileName(name));
        }

        /// <summary>
        /// プロファイルディレクトリ配下から実在する設定ファイルのパスを検索します。
        /// </summary>
        /// <param name="name">プロファイル名</param>
        /// <returns>設定ファイルのパス</returns>
        /// <exception cref="FileNotFoundException">設定ファイルが見つからない場合</exception>
        private string FindConfigurationFilePath(string name)
        {
            // プロファイル名を検証し、対象ディレクトリ内の設定ファイルのパスを組み立てる
            var profileDirectory = GetProfileDirectoryPath(name);
            var path = Path.Combine(profileDirectory, ConfigurationFileName);
            // 設定ファイルが存在する場合は、そのパスを読み込み元として返す
            if (File.Exists(path))
            {
                return path;
            }

            // 別のプロファイルへ切り替えず、見つからなかったパスを含む例外をスローする
            throw new FileNotFoundException("プロファイル設定が見つかりません。", path);
        }

        /// <summary>
        /// 指定したディレクトリにconfig.yamlが存在するかを確認します。
        /// </summary>
        /// <param name="directory">確認するディレクトリ</param>
        /// <returns>設定ファイルが存在する場合はtrue</returns>
        private bool HasConfigurationFile(string directory)
        {
            return File.Exists(Path.Combine(directory, ConfigurationFileName));
        }

        /// <summary>
        /// YAML設定ファイルを読み込み、SDKが使用する属性名とJsonElement値の辞書へ変換します。
        /// </summary>
        /// <param name="path">読み込む設定ファイルのパス</param>
        /// <returns>認証情報、エンドポイント、バージョンを保持する属性辞書</returns>
        /// <exception cref="InvalidDataException">YAMLの構造が不正、または属性辞書へ変換できない場合</exception>
        private static Dictionary<string, JsonElement> ReadYamlAttributes(string path)
        {
            // 設定ファイルをYAMLノードとして読み込み、セクションごとの変換に使用する
            var yaml = new YamlStream();
            using (var reader = new StringReader(File.ReadAllText(path)))
            {
                yaml.Load(reader);
            }

            // 設定全体は、単一ドキュメントのキーと値からなるオブジェクトに限定する
            if (yaml.Documents.Count != 1 || !(yaml.Documents[0].RootNode is YamlMappingNode root))
            {
                throw new InvalidDataException("プロファイル設定はYAMLオブジェクトである必要があります。");
            }

            // 対応するセクションのみをSDKの属性へ変換し、未知のセクションは取り込まない
            var attributes = new Dictionary<string, object>(StringComparer.Ordinal);
            foreach (var entry in root.Children)
            {
                var key = ((YamlScalarNode)entry.Key).Value;
                if (string.Equals(key, "credentials", StringComparison.OrdinalIgnoreCase))
                {
                    // 認証情報はYAMLのキーをSDKのプロパティ名へ変換し、属性辞書へ展開する
                    AddCredentialAttributes(attributes, entry.Value as YamlMappingNode);
                }
                else if (string.Equals(key, "endpoints", StringComparison.OrdinalIgnoreCase))
                {
                    // エンドポイントはサービス名とURLの辞書として保持する
                    attributes["Endpoints"] = ConvertMapping(entry.Value as YamlMappingNode);
                }
                else if (string.Equals(key, "version", StringComparison.OrdinalIgnoreCase))
                {
                    // バージョンは他のスカラー値と同様に文字列として保持する
                    attributes["Version"] = ConvertScalar(entry.Value as YamlScalarNode);
                }
            }

            // 中間辞書をJSON経由で変換し、プロファイルが扱うJsonElement型へ値の表現を統一する
            var json = JsonSerializer.Serialize(attributes);
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json)
                ?? throw new InvalidDataException("プロファイル設定を読み込めませんでした。");
        }

        /// <summary>
        /// credentialsセクションの認証情報をSDKのプロパティ名へ変換し、属性辞書へ追加します。
        /// </summary>
        /// <param name="attributes">認証情報の追加先となる属性辞書</param>
        /// <param name="credentials">認証情報を保持するYAMLマッピングノード</param>
        /// <exception cref="InvalidDataException">credentialsがYAMLオブジェクトでない、または対応する認証情報の値がスカラー値でない場合</exception>
        private static void AddCredentialAttributes(
            IDictionary<string, object> attributes,
            YamlMappingNode credentials)
        {
            // オブジェクト以外のセクションが渡された場合は、設定不備として例外をスローする
            if (credentials == null)
            {
                throw new InvalidDataException("credentialsはYAMLオブジェクトである必要があります。");
            }

            // YAMLキーの大文字・小文字を区別せず、SDKのプロパティ名を検索できるようにする
            var names = CredentialAttributeMappings.ToDictionary(
                mapping => mapping.YamlKey,
                mapping => mapping.PropertyName,
                StringComparer.OrdinalIgnoreCase);

            // 対応表にある認証情報のみを取り込み、未知のキーは取り込まない
            foreach (var entry in credentials.Children)
            {
                var key = ((YamlScalarNode)entry.Key).Value;
                if (names.TryGetValue(key, out var attributeName))
                {
                    // 値がスカラーであることを検証し、文字列値をSDK側の属性名で保持する
                    attributes[attributeName] = ConvertScalar(entry.Value as YamlScalarNode);
                }
            }
        }

        /// <summary>
        /// YAMLマッピングノードをキーと値の文字列辞書へ変換します。
        /// </summary>
        /// <param name="mapping">変換対象のYAMLマッピングノード</param>
        /// <returns>変換後の辞書</returns>
        /// <exception cref="InvalidDataException">マッピングがYAMLオブジェクトでない場合</exception>
        private static Dictionary<string, object> ConvertMapping(YamlMappingNode mapping)
        {
            // endpointsがオブジェクト以外の場合は、設定不備として例外をスローする
            if (mapping == null)
            {
                throw new InvalidDataException("endpointsはYAMLオブジェクトである必要があります。");
            }

            // サービス名の大文字・小文字を区別しない辞書にエンドポイントを格納する
            var result = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in mapping.Children)
            {
                // URLの値がスカラーであることを検証し、サービス名に対応する文字列値として保持する
                result[((YamlScalarNode)entry.Key).Value] = ConvertScalar(entry.Value as YamlScalarNode);
            }

            return result;
        }

        /// <summary>
        /// YAMLスカラーノードの値を文字列として取得します。
        /// </summary>
        /// <param name="scalar">変換対象のYAMLスカラーノード</param>
        /// <returns>スカラーノードの値</returns>
        /// <exception cref="InvalidDataException">ノードがスカラー値でない場合</exception>
        private static string ConvertScalar(YamlScalarNode scalar)
        {
            // スカラーノードがnull（文字列に変換できない値）の場合は、設定不備として例外をスローする
            if (scalar == null)
            {
                throw new InvalidDataException("プロファイル設定の値は文字列である必要があります。");
            }

            return scalar.Value;
        }

        /// <summary>
        /// プロファイル名が単一のディレクトリ名であることを検証します。
        /// </summary>
        private static string ValidateProfileName(string name)
        {
            // 空の名前、現在・親ディレクトリの指定、パス区切り文字を拒否し、単一のディレクトリ名に限定する
            if (string.IsNullOrWhiteSpace(name) || name == "." || name == ".." ||
                name.IndexOf(Path.DirectorySeparatorChar) >= 0 ||
                name.IndexOf(Path.AltDirectorySeparatorChar) >= 0 ||
                name.IndexOf(Path.VolumeSeparatorChar) >= 0)
            {
                throw new ArgumentException("不正なプロファイル名です。", nameof(name));
            }

            // 検証済みの名前を変更せず返し、プロファイルのパス構築に使用する
            return name;
        }

    }
}