using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions.Authentication;
using Sacloud.Sdk.Shared.Configuration;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// SDK設定から認証プロバイダーを生成します。
    /// </summary>
    internal static class AuthenticationProviderFactory
    {
        /// <summary>
        /// SDK設定に対応する認証プロバイダーを生成します。
        /// </summary>
        /// <param name="configuration">解決済みSDK設定</param>
        /// <param name="httpClient">トークン取得に使用するHTTPクライアント</param>
        /// <param name="loggerFactory">ロガー生成に使用するファクトリ</param>
        /// <returns>認証プロバイダー</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configuration" />がnullの場合</exception>
        internal static IAuthenticationProvider CreateProvider(
            SdkConfiguration configuration,
            HttpClient httpClient = null,
            ILoggerFactory loggerFactory = null)
        {
            // SDK設定がnullでないことを確認
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            // サービスプリンシパル認証に必要な資格情報が設定されていればサービスプリンシパル方式の認証プロバイダーを生成する
            if (HasAnyServicePrincipalCredential(configuration))
            {
                return CreateServicePrincipalProvider(configuration, httpClient, loggerFactory);
            }

            // APIキー認証に必要な資格情報が設定されていればAPIキー方式の認証プロバイダーを生成する
            if (HasAnyApiKeyCredential(configuration))
            {
                return CreateApiKeyProvider(configuration);
            }

            // 上記のいずれの認証方式にも必要な資格情報が設定されていなければ匿名認証プロバイダーを生成する
            return new AnonymousAuthenticationProvider();
        }

        /// <summary>
        /// サービスプリンシパル認証に必要な資格情報のいずれかが設定されているかを確認します。
        /// </summary>
        /// <param name="configuration">解決済みSDK設定</param>
        /// <returns>サービスプリンシパル関連の設定値が1つ以上存在する場合はtrue</returns>
        private static bool HasAnyServicePrincipalCredential(SdkConfiguration configuration)
        {
            return !string.IsNullOrWhiteSpace(configuration.PrivateKeyPEMPath) ||
                !string.IsNullOrWhiteSpace(configuration.PrivateKey) ||
                !string.IsNullOrWhiteSpace(configuration.ServicePrincipalID) ||
                !string.IsNullOrWhiteSpace(configuration.ServicePrincipalKeyKID);
        }

        /// <summary>
        /// APIキー認証に必要な資格情報のいずれかが設定されているかを確認します。
        /// </summary>
        /// <param name="configuration">解決済みSDK設定</param>
        /// <returns>APIキー関連の設定値が1つ以上存在する場合はtrue</returns>
        private static bool HasAnyApiKeyCredential(SdkConfiguration configuration)
        {
            return !string.IsNullOrWhiteSpace(configuration.AccessToken) ||
                !string.IsNullOrWhiteSpace(configuration.AccessTokenSecret);
        }

        /// <summary>
        /// APIキー方式の認証プロバイダーを生成します。
        /// </summary>
        /// <param name="configuration">解決済みSDK設定</param>
        /// <returns>HTTP Basic認証を行う認証プロバイダー</returns>
        /// <exception cref="ArgumentNullException"><paramref name="configuration" />がnullの場合</exception>
        /// <exception cref="InvalidOperationException">APIキーまたはAPI endpointが設定されていない場合</exception>
        private static IAuthenticationProvider CreateApiKeyProvider(SdkConfiguration configuration)
        {
            // APIキー認証に必要な資格情報がすべて設定されているかを確認
            if (string.IsNullOrWhiteSpace(configuration.AccessToken) ||
                string.IsNullOrWhiteSpace(configuration.AccessTokenSecret))
            {
                throw new InvalidOperationException("APIキー認証にはAccessTokenとAccessTokenSecretが必要です。");
            }

            // APIエンドポイントからHTTPリクエストを許可するホスト名の一覧を取得
            var hosts = configuration.Endpoints.Values
                .Select(endpoint => new Uri(endpoint).Host)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            // Basic認証用のクレデンシャルを生成
            var credentials = $"{configuration.AccessToken}:{configuration.AccessTokenSecret}";
            var basicAuthValue = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(credentials));
            
            return new ApiKeyAuthenticationProvider(
                basicAuthValue,
                "Authorization",
                ApiKeyAuthenticationProvider.KeyLocation.Header,
                hosts);
        }

        /// <summary>
        /// サービスプリンシパル方式の認証プロバイダーを生成します。
        /// </summary>
        /// <param name="configuration">解決済みSDK設定</param>
        /// <param name="httpClient">トークン取得に使用するHTTPクライアント</param>
        /// <param name="loggerFactory">ロガー生成に使用するファクトリ</param>
        /// <returns>Bearer認証を行う認証プロバイダー</returns>
        private static IAuthenticationProvider CreateServicePrincipalProvider(
            SdkConfiguration configuration,
            HttpClient httpClient,
            ILoggerFactory loggerFactory)
        {
            // APIエンドポイントからHTTPリクエストを許可するホスト名の一覧を取得
            var hosts = configuration.Endpoints.Values
                .Select(endpoint => new Uri(endpoint).Host)
                .Distinct(StringComparer.OrdinalIgnoreCase);
            
            // サービスプリンシパル用のアクセストークンプロバイダーを生成
            var provider = new ServicePrincipalAccessTokenProvider(
                configuration,
                httpClient,
                loggerFactory,
                allowedHosts: hosts);
            
            return new BaseBearerTokenAuthenticationProvider(provider);
        }
    }
}