using Sacloud.Sdk.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.IO;

namespace Sacloud.Sdk.Shared.Configuration
{
    /// <summary>
    /// 解決済みSDK設定を検証します。
    /// </summary>
    internal static class SdkConfigurationValidator
    {
        /// <summary>
        /// 設定値を検証します。
        /// </summary>
        /// <param name="configuration">検証対象の設定</param>
        internal static void Validate(SdkConfiguration configuration)
        {
            // SDK設定がnullでないことを確認
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            // 認証情報が正しく設定されていることを確認
            ValidateAuthentication(configuration);

            // 秘密鍵ファイルのパスが正しく設定されていることを確認
            ValidatePrivateKeyPath(configuration);

            // APIエンドポイントが正しく設定されていることを確認
            ValidateEndpoints(configuration.Endpoints);
        }

        /// <summary>
        /// 認証方式の組み合わせを検証します。
        /// </summary>
        private static void ValidateAuthentication(SdkConfiguration configuration)
        {
            // 各認証情報の有無を確認
            var hasAccessToken = !string.IsNullOrWhiteSpace(configuration.AccessToken);
            var hasAccessTokenSecret = !string.IsNullOrWhiteSpace(configuration.AccessTokenSecret);
            var hasServicePrincipalID = !string.IsNullOrWhiteSpace(configuration.ServicePrincipalID);
            var hasServicePrincipalKeyKID = !string.IsNullOrWhiteSpace(configuration.ServicePrincipalKeyKID);
            var hasPrivateKey = !string.IsNullOrWhiteSpace(configuration.PrivateKey);
            var hasPrivateKeyPath = !string.IsNullOrWhiteSpace(configuration.PrivateKeyPEMPath);
            var hasServicePrincipal = hasServicePrincipalID || hasServicePrincipalKeyKID || hasPrivateKey || hasPrivateKeyPath;

            // AccessTokenとAccessTokenSecretがどちらか一方だけ指定されていないことを確認
            if (hasAccessToken != hasAccessTokenSecret)
            {
                throw new InvalidDataException("access_tokenとaccess_token_secretは両方指定してください。");
            }

            // ServicePrincipalに関する情報の組み合わせが正しいことを確認
            if (hasServicePrincipal && (!hasServicePrincipalID || !hasServicePrincipalKeyKID || (!hasPrivateKey && !hasPrivateKeyPath)))
            {
                throw new InvalidDataException("service_principal_idとservice_principal_key_kidの両方、およびprivate_key_pathまたはprivate_keyのどちらか一方を指定してください。");
            }
        }

        /// <summary>
        /// 秘密鍵ファイルのパスを検証します。
        /// </summary>
        private static void ValidatePrivateKeyPath(SdkConfiguration configuration)
        {
            // 秘密鍵ファイルのパスが正しく設定されていることを確認
            if (!string.IsNullOrWhiteSpace(configuration.PrivateKey) ||
                string.IsNullOrWhiteSpace(configuration.PrivateKeyPEMPath))
            {
                return;
            }

            var privateKeyPath = HomeDirectoryPathResolver.ExpandHomeDirectory(configuration.PrivateKeyPEMPath);

            // 秘密鍵パスがディレクトリではないことを確認
            if (Directory.Exists(privateKeyPath) &&
                File.GetAttributes(privateKeyPath).HasFlag(FileAttributes.Directory))
            {
                throw new InvalidDataException("秘密鍵パスにはファイルを指定してください。");
            }

            // 秘密鍵ファイルが存在することを確認
            if (!File.Exists(privateKeyPath))
            {
                throw new FileNotFoundException("秘密鍵ファイルが見つかりません。", privateKeyPath);
            }
        }

        /// <summary>
        /// APIエンドポイントを検証します。
        /// </summary>
        private static void ValidateEndpoints(IReadOnlyDictionary<string, string> endpoints)
        {
            foreach (var endpoint in endpoints)
            {
                ValidateEndpoint(endpoint.Key, endpoint.Value);
            }
        }

        /// <summary>
        /// APIエンドポイントがHTTPまたはHTTPSの絶対URLであることを検証します。
        /// </summary>
        private static void ValidateEndpoint(string serviceName, string endpoint)
        {
            // サービス名が指定されていることを確認
            if (string.IsNullOrWhiteSpace(serviceName))
            {
                throw new InvalidDataException("エンドポイントのサービス名を指定してください。");
            }

            // APIエンドポイントがHTTPまたはHTTPSの絶対URLであることを確認
            if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new InvalidDataException($"エンドポイントにはhttpまたはhttpsの絶対URLを指定してください。: {serviceName}");
            }
        }
    }
}