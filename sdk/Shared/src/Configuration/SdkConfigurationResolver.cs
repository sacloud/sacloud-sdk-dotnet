using Sacloud.Sdk.Shared.Profiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Sacloud.Sdk.Shared.Configuration
{
    /// <summary>
    /// プロファイルからSDK設定を解決します。既定のプロファイルディレクトリは環境変数を参照して決定します。
    /// </summary>
    internal sealed class SdkConfigurationResolver
    {
        // currentファイルでプロファイル名が指定されていない場合に使用するプロファイル名
        private const string DefaultProfileName = "default";

        /// <summary>
        /// SDK設定を解決します。
        /// </summary>
        /// <param name="profileStore">プロファイルストア。nullの場合は既定の保存先を使うプロファイルストアを生成します。</param>
        /// <returns>解決済み設定</returns>
        /// <exception cref="FileNotFoundException">使用するプロファイルの設定ファイルが存在しない場合</exception>
        internal SdkConfiguration Resolve(
            ProfileStore profileStore = null)
        {
            var store = profileStore ?? new ProfileStore(ProfileDirectoryResolver.Resolve());
            var profile = LoadProfile(store);
            var endpoints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            AddEndpoints(endpoints, GetProfileEndpoints(profile));

            var configuration = new SdkConfiguration(
                profile.Name,
                GetProfileCredentialValue(profile, "AccessToken"),
                GetProfileCredentialValue(profile, "AccessTokenSecret"),
                GetProfileCredentialValue(profile, "ServicePrincipalID"),
                GetProfileCredentialValue(profile, "ServicePrincipalKeyKID"),
                GetProfileCredentialValue(profile, "PrivateKeyPEMPath"),
                GetProfileCredentialValue(profile, "PrivateKey"),
                endpoints);

            SdkConfigurationValidator.Validate(configuration);
            return configuration;
        }

        /// <summary>
        /// currentファイル、defaultプロファイルの順でプロファイルを読み込みます。
        /// </summary>
        /// <param name="store">プロファイルストア</param>
        /// <returns>解決されたプロファイル</returns>
        /// <exception cref="FileNotFoundException">プロファイルの設定ファイルが存在しない場合</exception>
        private static Profile LoadProfile(
            ProfileStore store)
        {
            // ストアから現在のプロファイル名を取得する
            var profileName = store.GetCurrentName();

            // currentファイルでプロファイル名が指定されていない場合は"default"プロファイルを使用する
            if (string.IsNullOrWhiteSpace(profileName))
            {
                profileName = DefaultProfileName;
            }

            // 設定ファイルが存在しない場合はFileNotFoundExceptionがスローされる
            return store.Read(profileName);
        }

        /// <summary>
        /// エンドポイントを設定へ追加し、キーとURLを正規化します。
        /// </summary>
        private static void AddEndpoints(
            IDictionary<string, string> target,
            IDictionary<string, string> source)
        {
            // ソースがnullの場合は何もしない
            if (source == null)
            {
                return;
            }

            // ソースのエンドポイントをターゲットに追加する
            foreach (var endpoint in source)
            {
                target[endpoint.Key.Trim().ToLowerInvariant()] = endpoint.Value.Trim().TrimEnd('/');
            }
        }

        /// <summary>
        /// プロファイルからendpoint設定を取得します。
        /// </summary>
        private static IDictionary<string, string> GetProfileEndpoints(Profile profile)
        {
            // 取得したエンドポイントを格納するDictionaryを作成する
            var endpoints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            
            // プロファイルにEndpointsが存在しない場合は空のDictionaryを返す
            if (profile == null || !profile.TryGetValue("Endpoints", out var endpointsValue) || endpointsValue.ValueKind != JsonValueKind.Object)
            {
                return endpoints;
            }

            // プロファイルのEndpointsからエンドポイントを取得してDictionaryに追加する
            foreach (var endpoint in endpointsValue.EnumerateObject())
            {
                // プロパティの値が文字列でない場合は例外をスローする
                if (endpoint.Value.ValueKind != JsonValueKind.String)
                {
                    throw new InvalidDataException($"Endpointsの値は文字列で指定してください。: {endpoint.Name}");
                }

                endpoints[endpoint.Name] = endpoint.Value.GetString();
            }

            return endpoints;
        }

        /// <summary>
        /// プロファイルから資格情報を取得します。
        /// </summary>
        private static string GetProfileCredentialValue(
            Profile profile,
            string profileKey)
        {
            // プロファイルに値が存在する場合はそれを返す
            if (profile != null && profile.TryGetValue(profileKey, out var value) && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString();
            }

            // どちらも存在しない場合はnullを返す
            return null;
        }

    }
}