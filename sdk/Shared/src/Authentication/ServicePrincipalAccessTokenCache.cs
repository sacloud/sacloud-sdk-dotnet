using Sacloud.Sdk.Shared.Models;
using System;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// サービスプリンシパルアクセストークンをメモリ上に有効期限付きで保持します。
    /// </summary>
    internal sealed class ServicePrincipalAccessTokenCache
    {
        // メモリ上のキャッシュを同期するためのロック
        private readonly object syncRoot = new object();

        // メモリ上のアクセストークン
        private string accessToken;

        // アクセストークンの期限
        private DateTimeOffset expiresAt;

        /// <summary>
        /// メモリ上のアクセストークンキャッシュを初期化します。
        /// </summary>
        public ServicePrincipalAccessTokenCache()
        {
        }

        /// <summary>
        /// 有効なアクセストークンを取得します。
        /// </summary>
        /// <param name="now">有効期限判定に使用する時刻</param>
        /// <param name="token">アクセストークン</param>
        /// <returns>有効なトークンがある場合はtrue</returns>
        public bool TryGet(DateTimeOffset now, out string token)
        {
            // 読み取り中に別スレッドがトークンや期限を書き換えないよう同期する
            lock (syncRoot)
            {
                if (!string.IsNullOrWhiteSpace(accessToken) && now < expiresAt)
                {
                    token = accessToken;
                    return true;
                }
            }

            // キャッシュが空、または安全マージンを含めて期限切れの場合はミスとして返す
            token = null;
            return false;
        }

        /// <summary>
        /// トークンレスポンスをメモリにキャッシュします。
        /// </summary>
        /// <param name="response">トークンレスポンス</param>
        /// <param name="now">キャッシュ時刻</param>
        public void Set(ServicePrincipalOAuth2AccessToken response, DateTimeOffset now)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response));
            }

            // 絶対期限がないレスポンスでは取得時刻と相対期限から算出し、期限の30秒前に更新する
            var responseExpiresAt = response.TokenExpiredAt ?? now.AddSeconds(response.ExpiresIn ?? 0);
            var refreshAt = responseExpiresAt.Subtract(TimeSpan.FromSeconds(30));

            // トークンと期限を同じロック内で更新し、読み取り側に一貫した状態を見せる
            lock (syncRoot)
            {
                accessToken = response.AccessToken;
                expiresAt = refreshAt;
            }
        }
    }
}