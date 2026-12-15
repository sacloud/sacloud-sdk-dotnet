using Microsoft.Extensions.Logging;
using Sacloud.Sdk.Shared.Configuration;
using System;
using System.IO;
using System.Net.Http;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// プロファイルから認証済みのKiotaリクエストアダプターを生成します。
    /// </summary>
    public static class SacloudRequestAdapterFactory
    {
        /// <summary>
        /// プロファイルからSDK設定を読み込み、指定したサービスのリクエストアダプターを生成します。
        /// </summary>
        /// <param name="serviceName">Endpointsに登録されたサービス名</param>
        /// <param name="loggerFactory">ロガー生成に使用するファクトリ</param>
        /// <param name="httpClient">API通信およびサービスプリンシパル認証のトークン取得に使用するHTTPクライアント。nullの場合はKiotaの既定クライアントを使用</param>
        /// <returns>BaseUrlが設定されたリクエストアダプター</returns>
        /// <remarks>
        /// プロファイル保存先は環境変数などから解決します。currentファイルで指定されたプロファイルを使用し、未指定の場合はdefaultを使用します。
        /// 呼び出しごとに設定を読み込み、設定解決中の例外は呼び出し元に通知します。
        /// </remarks>
        /// <exception cref="ArgumentException">サービス名がnull、空文字列、または空白の場合</exception>
        /// <exception cref="FileNotFoundException">プロファイル設定または秘密鍵のファイルが存在しない場合</exception>
        /// <exception cref="InvalidDataException">プロファイル設定が不正な場合</exception>
        /// <exception cref="InvalidOperationException">プロファイル保存先を解決できない、またはサービスendpointが設定されていない場合</exception>
        public static ProfileRequestAdapter Create(
            string serviceName,
            ILoggerFactory loggerFactory = null,
            HttpClient httpClient = null)
        {
            // サービス名がnullまたは空でないことを確認
            if (string.IsNullOrWhiteSpace(serviceName))
            {
                throw new ArgumentException("サービス名を指定してください。", nameof(serviceName));
            }

            // プロファイルからSDK設定を解決
            var configuration = new SdkConfigurationResolver().Resolve();

            // サービスのAPIエンドポイントが設定されていることを確認
            if (!configuration.TryGetEndpoint(serviceName, out var serviceEndpoint))
            {
                throw new InvalidOperationException($"サービスのAPIエンドポイントが設定されていません。: {serviceName}");
            }

            // SDK設定に対応する認証プロバイダーを生成
            var authenticationProvider = AuthenticationProviderFactory.CreateProvider(
                configuration,
                httpClient,
                loggerFactory);

            // 認証プロバイダーを使用してKiotaのリクエストアダプターを生成
            var adapter = new ProfileRequestAdapter(authenticationProvider, httpClient);
            adapter.BaseUrl = serviceEndpoint;
            return adapter;
        }

    }
}
