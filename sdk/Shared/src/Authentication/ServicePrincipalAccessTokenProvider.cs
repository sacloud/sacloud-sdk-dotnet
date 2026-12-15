using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Sacloud.Sdk.Shared.Configuration;
using Sacloud.Sdk.Shared.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// サービスプリンシパルJWTからBearerアクセストークンを取得します。
    /// </summary>
    internal sealed class ServicePrincipalAccessTokenProvider : IAccessTokenProvider, IDisposable
    {
        // SDK設定
        private readonly SdkConfiguration configuration;

        // HTTPクライアント
        private readonly HttpClient httpClient;

        // ロガー生成に使用するファクトリ
        private readonly ILoggerFactory loggerFactory;

        // アクセストークンのメモリキャッシュ
        private readonly ServicePrincipalAccessTokenCache cache;

        // 同時に複数のトークンを取得しないためのロック
        private readonly SemaphoreSlim refreshLock = new SemaphoreSlim(1, 1);

        // 破棄済みかどうかを示すフラグ
        private int disposed;

        /// <summary>
        /// サービスプリンシパルアクセストークンプロバイダーを初期化します。
        /// </summary>
        /// <param name="configuration">サービスプリンシパル設定</param>
        /// <param name="httpClient">トークン取得に使用するHTTPクライアント。nullの場合は既定のクライアントを使用</param>
        /// <param name="loggerFactory">ロガー生成に使用するファクトリ</param>
        /// <param name="cache">アクセストークンのメモリキャッシュ。nullの場合は新規作成</param>
        /// <param name="allowedHosts">アクセストークンを使用できるAPIホスト一覧</param>
        internal ServicePrincipalAccessTokenProvider(
            SdkConfiguration configuration,
            HttpClient httpClient = null,
            ILoggerFactory loggerFactory = null,
            ServicePrincipalAccessTokenCache cache = null,
            IEnumerable<string> allowedHosts = null)
        {
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            this.httpClient = httpClient;
            this.loggerFactory = loggerFactory ?? NullLoggerFactory.Instance;
            this.cache = cache ?? new ServicePrincipalAccessTokenCache();

            var hosts = (allowedHosts ?? Enumerable.Empty<string>()).ToArray();
            if (hosts.Length == 0 || hosts.Any(string.IsNullOrWhiteSpace))
            {
                throw new ArgumentException(
                    "許可するAPIホストを1つ以上指定してください。",
                    nameof(allowedHosts));
            }

            AllowedHostsValidator = new AllowedHostsValidator(hosts);
        }

        /// <summary>
        /// トークン送信先ホストの検証に使用するバリデーターを取得します。
        /// </summary>
        public AllowedHostsValidator AllowedHostsValidator { get; }

        /// <summary>
        /// 有効なBearerアクセストークンを取得します。
        /// </summary>
        /// <param name="uri">アクセストークンを使用するAPI URI</param>
        /// <param name="additionalAuthenticationContext">追加の認証コンテキスト</param>
        /// <param name="cancellationToken">キャンセル用トークン</param>
        /// <returns>Bearerアクセストークン</returns>
        public async Task<string> GetAuthorizationTokenAsync(
            Uri uri,
            Dictionary<string, object> additionalAuthenticationContext = null,
            CancellationToken cancellationToken = default)
        {
            // プロバイダーが破棄済みでないことを確認
            ThrowIfDisposed();

            // URIがnullでないことを確認
            if (uri == null)
            {
                throw new ArgumentNullException(nameof(uri));
            }

            // URIがHTTPSの絶対URIであることを確認
            if (!uri.IsAbsoluteUri ||
                !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("HTTPSの絶対URIを指定してください。", nameof(uri));
            }

            // URIのホストが許可されているか確認
            if (!AllowedHostsValidator.IsUrlHostValid(uri))
            {
                throw new InvalidOperationException("許可されていないホストにはBearerトークンを使用できません。");
            }

            // 有効なトークンがメモリにあればトークン発行APIへの要求を省略
            if (cache.TryGet(DateTimeOffset.UtcNow, out var token))
            {
                return token;
            }

            // キャッシュミス時の同時要求を一つにまとめる
            await refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                ThrowIfDisposed();

                // ロック待機中に別の要求がキャッシュを更新していないか再確認
                if (cache.TryGet(DateTimeOffset.UtcNow, out token))
                {
                    return token;
                }

                // キャッシュミス時にJWTを生成し、アクセストークンを取得
                var jwt = ServicePrincipalJwtGenerator.Generate(configuration, AccessTokenHelper.TokenEndpoint);
                var requestStartedAt = DateTimeOffset.UtcNow;
                var response = await AccessTokenHelper.GetAccessTokenAsync(
                    jwt,
                    httpClient,
                    loggerFactory,
                    cancellationToken).ConfigureAwait(false);

                // 取得したトークンをメモリにのみ保存
                cache.Set(response, requestStartedAt);
                return response.AccessToken;
            }
            finally
            {
                // 次の要求がキャッシュを確認または更新できるようロックを解放
                refreshLock.Release();
            }

        }

        /// <summary>
        /// プロバイダーを破棄済み状態にします。
        /// </summary>
        /// <remarks>
        /// 呼び出し中のトークン取得は継続し、以降の呼び出しを拒否します。
        /// </remarks>
        public void Dispose()
        {
            Interlocked.Exchange(ref disposed, 1);
        }

        /// <summary>
        /// Dispose済みのプロバイダーが使用されていないことを確認します。
        /// </summary>
        private void ThrowIfDisposed()
        {
            if (Volatile.Read(ref disposed) != 0)
            {
                throw new ObjectDisposedException(nameof(ServicePrincipalAccessTokenProvider));
            }
        }
    }
}
