using Sacloud.Sdk.Shared.Authentication;
using Sacloud.Sdk.Shared.Models;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// サービスプリンシパルアクセストークンのメモリキャッシュを検証します。
/// </summary>
public class ServicePrincipalAccessTokenCacheTests
{
    /// <summary>
    /// キャッシュが空の場合にトークンを取得できないことを確認します。
    /// </summary>
    [Fact]
    public void TryGet_ReturnsFalse_WhenCacheIsEmpty()
    {
        var cache = new ServicePrincipalAccessTokenCache();

        Assert.False(cache.TryGet(DateTimeOffset.UtcNow, out var token));
        Assert.Null(token);
    }

    /// <summary>
    /// 有効期限の30秒前まではトークンを返し、その後は期限切れとして扱うことを確認します。
    /// </summary>
    [Fact]
    public void Set_CachesTokenUntilThirtySecondsBeforeExpiration()
    {
        var cache = new ServicePrincipalAccessTokenCache();
        var now = new DateTimeOffset(2026, 10, 27, 0, 0, 0, TimeSpan.Zero);
        cache.Set(new ServicePrincipalOAuth2AccessToken
        {
            AccessToken = "memory-token",
            ExpiresIn = 120
        }, now);

        Assert.True(cache.TryGet(now.AddSeconds(89), out var token));
        Assert.Equal("memory-token", token);
        Assert.False(cache.TryGet(now.AddSeconds(90), out _));
    }

    /// <summary>
    /// 絶対有効期限が相対有効期限より優先されることを確認します。
    /// </summary>
    [Fact]
    public void Set_PrefersAbsoluteExpirationWhenProvided()
    {
        var cache = new ServicePrincipalAccessTokenCache();
        var now = new DateTimeOffset(2026, 10, 27, 0, 0, 0, TimeSpan.Zero);
        cache.Set(new ServicePrincipalOAuth2AccessToken
        {
            AccessToken = "absolute-expiration-token",
            ExpiresIn = 1,
            TokenExpiredAt = now.AddMinutes(2)
        }, now);

        Assert.True(cache.TryGet(now.AddSeconds(89), out var token));
        Assert.Equal("absolute-expiration-token", token);
        Assert.False(cache.TryGet(now.AddSeconds(90), out _));
    }

    /// <summary>
    /// nullのトークンレスポンスを拒否することを確認します。
    /// </summary>
    [Fact]
    public void Set_RejectsNullResponse()
    {
        var cache = new ServicePrincipalAccessTokenCache();

        Assert.Throws<ArgumentNullException>(() => cache.Set(null!, DateTimeOffset.UtcNow));
    }
}