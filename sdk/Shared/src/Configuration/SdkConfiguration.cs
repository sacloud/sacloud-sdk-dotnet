using System;
using System.Collections.Generic;

namespace Sacloud.Sdk.Shared.Configuration
{
    /// <summary>
    /// 解決済みのSDK設定を表します。
    /// </summary>
    internal sealed class SdkConfiguration
    {
        /// <summary>
        /// 解決済み設定を初期化します。
        /// </summary>
        /// <param name="profileName">使用したプロファイル名</param>
        /// <param name="accessToken">アクセスキー方式のアクセストークン</param>
        /// <param name="accessTokenSecret">アクセスキー方式のシークレット</param>
        /// <param name="servicePrincipalID">サービスプリンシパルID</param>
        /// <param name="servicePrincipalKeyKID">サービスプリンシパルキーのKID</param>
        /// <param name="privateKey">サービスプリンシパル秘密鍵(PEM)</param>
        /// <param name="privateKeyPemPath">サービスプリンシパル秘密鍵(PEM)のファイルパス</param>
        /// <param name="endpoints">APIごとのベースURL</param>
        public SdkConfiguration(
            string profileName,
            string accessToken,
            string accessTokenSecret,
            string servicePrincipalID,
            string servicePrincipalKeyKID,
            string privateKeyPemPath,
            string privateKey,
            IDictionary<string, string> endpoints)
        {
            ProfileName = profileName;
            AccessToken = accessToken;
            AccessTokenSecret = accessTokenSecret;
            ServicePrincipalID = servicePrincipalID;
            ServicePrincipalKeyKID = servicePrincipalKeyKID;
            PrivateKeyPEMPath = privateKeyPemPath;
            PrivateKey = privateKey;
            Endpoints = new Dictionary<string, string>(endpoints ?? new Dictionary<string, string>(), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 使用するプロファイル名を取得します。
        /// </summary>
        public string ProfileName { get; }

        /// <summary>
        /// アクセスキー方式で使用するアクセストークンを取得します。
        /// </summary>
        public string AccessToken { get; }

        /// <summary>
        /// アクセスキー方式で使用するシークレットを取得します。
        /// </summary>
        public string AccessTokenSecret { get; }

        /// <summary>
        /// サービスプリンシパルIDを取得します。
        /// </summary>
        public string ServicePrincipalID { get; }

        /// <summary>
        /// サービスプリンシパルキーのKIDを取得します。
        /// </summary>
        public string ServicePrincipalKeyKID { get; }

        /// <summary>
        /// サービスプリンシパル秘密鍵(PEM)のファイルパスを取得します。
        /// </summary>
        public string PrivateKeyPEMPath { get; }

        /// <summary>
        /// サービスプリンシパル秘密鍵(PEM)の内容を取得します。
        /// </summary>
        public string PrivateKey { get; }

        /// <summary>
        /// APIごとのエンドポイントURLを取得します。
        /// </summary>
        public IReadOnlyDictionary<string, string> Endpoints { get; }

        /// <summary>
        /// 指定したサービスのエンドポイントを取得します。
        /// </summary>
        /// <param name="serviceName">サービス名</param>
        /// <param name="endpoint">サービスのエンドポイント</param>
        /// <returns>サービスのエンドポイントが存在する場合はtrue</returns>
        public bool TryGetEndpoint(string serviceName, out string endpoint)
        {
            if (serviceName == null)
            {
                throw new ArgumentNullException(nameof(serviceName));
            }

            return Endpoints.TryGetValue(serviceName, out endpoint);
        }
    }
}