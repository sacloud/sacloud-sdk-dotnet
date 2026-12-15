using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Security;
using Sacloud.Sdk.Shared.Configuration;
using Sacloud.Sdk.Shared.Helpers;
using System;
using System.IO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;

namespace Sacloud.Sdk.Shared.Authentication
{
    /// <summary>
    /// サービスプリンシパル認証に使用するJWTを生成します。
    /// </summary>
    internal static class ServicePrincipalJwtGenerator
    {
        // JWTの有効期限（分）
        private const int TokenLifetimeMinutes = 5;

        // JWTのnotBeforeのスキュー（秒）
        private const int NotBeforeSkewSeconds = 60;

        /// <summary>
        /// サービスプリンシパル設定から署名済みJWTを生成します。
        /// </summary>
        /// <param name="configuration">サービスプリンシパル設定</param>
        /// <param name="tokenEndpoint">JWTのaudに設定するトークンエンドポイント</param>
        /// <param name="issuedAt">JWT発行時刻。省略時はUTC現在時刻</param>
        /// <returns>RS256で署名されたJWT</returns>
        /// <exception cref="ArgumentNullException">必須引数がnullの場合</exception>
        /// <exception cref="InvalidOperationException">サービスプリンシパル設定が不足している場合</exception>
        internal static string Generate(
            SdkConfiguration configuration,
            string tokenEndpoint,
            DateTimeOffset? issuedAt = null)
        {
            // SDK設定がnullでないことを確認
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }

            // トークンエンドポイントがHTTPSの絶対URIであることを確認
            if (tokenEndpoint == null)
            {
                throw new ArgumentNullException(nameof(tokenEndpoint));
            }

            if (!Uri.TryCreate(tokenEndpoint, UriKind.Absolute, out var tokenEndpointUri) ||
                !string.Equals(tokenEndpointUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("HTTPSの絶対URIを指定してください。", nameof(tokenEndpoint));
            }

            // サービスプリンシパルIDとキーIDが指定されていることを確認
            if (string.IsNullOrWhiteSpace(configuration.ServicePrincipalID) ||
                string.IsNullOrWhiteSpace(configuration.ServicePrincipalKeyKID))
            {
                throw new InvalidOperationException("サービスプリンシパルIDとキーIDが必要です。");
            }

            // PrivateKeyまたはPrivateKeyPEMPathが指定されていることを確認
            if (string.IsNullOrWhiteSpace(configuration.PrivateKey) &&
                string.IsNullOrWhiteSpace(configuration.PrivateKeyPEMPath))
            {
                throw new InvalidOperationException("PrivateKeyまたはPrivateKeyPEMPathが必要です。");
            }

            // PrivateKeyを読み込む
            var privateKeyPem = configuration.PrivateKey;
            if (string.IsNullOrWhiteSpace(privateKeyPem))
            {
                var privateKeyPath = HomeDirectoryPathResolver.ExpandHomeDirectory(configuration.PrivateKeyPEMPath);
                privateKeyPem = File.ReadAllText(privateKeyPath);
            }

            // JWTの発行時刻を決定
            var issuedAtValue = issuedAt ?? DateTimeOffset.UtcNow;

            var privateKeyParameters = LoadPrivateKey(privateKeyPem);

            // IdentityModelに破棄済みRSAインスタンスを渡さないよう、鍵パラメーターから署名キーを生成
            var signingKey = new RsaSecurityKey(privateKeyParameters);
            var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256);

            var token = new JwtSecurityToken(
                issuer: configuration.ServicePrincipalID,
                audience: tokenEndpoint,
                claims: new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, configuration.ServicePrincipalID)
                },
                notBefore: issuedAtValue.AddSeconds(-NotBeforeSkewSeconds).UtcDateTime,
                expires: issuedAtValue.AddMinutes(TokenLifetimeMinutes).UtcDateTime,
                signingCredentials: signingCredentials);

            token.Payload["iat"] = issuedAtValue.ToUnixTimeSeconds();
            token.Header["kid"] = configuration.ServicePrincipalKeyKID;

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// PEM形式のRSA秘密鍵を読み込みます。
        /// </summary>
        /// <param name="pem">RSA秘密鍵PEM</param>
        /// <returns>RSA秘密鍵</returns>
        private static RSAParameters LoadPrivateKey(string pem)
        {
            return DotNetUtilities.ToRSAParameters(RsaPemKeyReader.ReadPrivateKey(pem));
        }
    }
}
