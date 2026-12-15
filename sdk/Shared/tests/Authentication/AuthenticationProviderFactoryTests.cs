using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using Sacloud.Sdk.Shared.Authentication;
using Sacloud.Sdk.Shared.Configuration;
using System.Text;

namespace Sacloud.Sdk.Shared.Tests.Authentication;

/// <summary>
/// 認証プロバイダー生成のテストです。
/// </summary>
public class AuthenticationProviderFactoryTests
{
    /// <summary>
    /// APIキーからAPIキー認証プロバイダーを生成できることを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_WithApiKeyCredentials_ReturnsApiKeyAuthenticationProvider()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration("access-token", "access-token-secret", CreateApiEndpoint()));

        Assert.IsType<ApiKeyAuthenticationProvider>(provider);
    }

    /// <summary>
    /// 生成したプロバイダーがBasic認証のAuthorizationヘッダーを設定することを確認します。
    /// </summary>
    [Fact]
    public async Task CreateProvider_WithApiKeyCredentials_AddsBasicAuthorizationHeader()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration("access-token", "access-token-secret", CreateApiEndpoint()));
        var request = new RequestInformation
        {
            URI = new Uri("https://api.example.com/resources")
        };

        await provider.AuthenticateRequestAsync(request);

        Assert.True(request.Headers.ContainsKey("Authorization"));
        Assert.Single(request.Headers["Authorization"]);
        Assert.Equal(
            "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("access-token:access-token-secret")),
            request.Headers["Authorization"].Single());
    }

    /// <summary>
    /// 許可されていないホストにはAuthorizationヘッダーを設定しないことを確認します。
    /// </summary>
    [Fact]
    public async Task CreateProvider_WithApiKeyCredentials_DoesNotAddAuthorizationHeaderForDisallowedHost()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration("access-token", "access-token-secret", CreateApiEndpoint()));
        var request = new RequestInformation
        {
            URI = new Uri("https://other.example.com/resources")
        };

        await provider.AuthenticateRequestAsync(request);

        Assert.False(request.Headers.ContainsKey("Authorization"));
    }

    /// <summary>
    /// HTTPの送信先を拒否することを確認します。
    /// </summary>
    [Fact]
    public async Task CreateProvider_WithApiKeyCredentials_RejectsHttpEndpoint()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration("access-token", "access-token-secret", CreateApiEndpoint()));
        var request = new RequestInformation
        {
            URI = new Uri("http://api.example.com/resources")
        };

        await Assert.ThrowsAsync<ArgumentException>(() => provider.AuthenticateRequestAsync(request));
    }

    /// <summary>
    /// endpointがない場合はホスト制限なしで認証ヘッダーを設定することを確認します。
    /// </summary>
    [Fact]
    public async Task CreateProvider_WithApiKeyCredentials_AllowsAnyHostWhenEndpointsAreMissing()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration("access-token", "access-token-secret"));
        var request = new RequestInformation
        {
            URI = new Uri("https://other.example.com/resources")
        };

        await provider.AuthenticateRequestAsync(request);

        Assert.True(request.Headers.ContainsKey("Authorization"));
    }

    /// <summary>
    /// APIキーが不足している場合に例外をスローすることを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_RejectsMissingApiKeySecret()
    {
        Assert.Throws<InvalidOperationException>(() =>
            AuthenticationProviderFactory.CreateProvider(
                CreateConfiguration("access-token", null!)));
    }

    /// <summary>
    /// サービスプリンシパル設定からBearer認証プロバイダーを生成できることを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_WithServicePrincipal_ReturnsBearerAuthenticationProvider()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateServicePrincipalConfiguration());

        Assert.IsType<BaseBearerTokenAuthenticationProvider>(provider);
    }

    /// <summary>
    /// nullの設定を拒否することを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_RejectsNullConfiguration()
    {
        Assert.Throws<ArgumentNullException>(() =>
            AuthenticationProviderFactory.CreateProvider(null!));
    }

    /// <summary>
    /// 両方の資格情報がある場合にサービスプリンシパルの認証プロバイダーを生成することを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_WithBothCredentials_ReturnsBearerAuthenticationProvider()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfigurationWithBothCredentials());

        Assert.IsType<BaseBearerTokenAuthenticationProvider>(provider);
    }

    /// <summary>
    /// 認証情報がない設定から匿名認証プロバイダーを生成できることを確認します。
    /// </summary>
    [Fact]
    public void CreateProvider_WithoutAuthentication_ReturnsAnonymousAuthenticationProvider()
    {
        var provider = AuthenticationProviderFactory.CreateProvider(
            CreateConfiguration(null!, null!));

        Assert.IsType<AnonymousAuthenticationProvider>(provider);
    }

    /// <summary>
    /// テスト用の解決済み設定を作成します。
    /// </summary>
    private static SdkConfiguration CreateConfiguration(
        string accessToken,
        string accessTokenSecret,
        IDictionary<string, string>? endpoints = null)
    {
        return new SdkConfiguration(
            "profile",
            accessToken,
            accessTokenSecret,
            null!,
            null!,
            null!,
            null!,
            endpoints ?? new Dictionary<string, string>());
    }

    private static IDictionary<string, string> CreateApiEndpoint()
    {
        return new Dictionary<string, string>
        {
            ["api"] = "https://api.example.com"
        };
    }

    /// <summary>
    /// テスト用のサービスプリンシパル設定を作成します。
    /// </summary>
    private static SdkConfiguration CreateServicePrincipalConfiguration()
    {
        return new SdkConfiguration(
            "profile",
            null!,
            null!,
            "principal-id",
            "key-id",
            null!,
            "inline-key",
            new Dictionary<string, string>
            {
                ["apigw"] = "https://api.example.com/apigw"
            });
    }

    /// <summary>
    /// APIキーとサービスプリンシパルの両方の資格情報を持つテスト用の設定を作成します。
    /// </summary>
    private static SdkConfiguration CreateConfigurationWithBothCredentials()
    {
        return new SdkConfiguration(
            "profile",
            "access-token",
            "access-token-secret",
            "principal-id",
            "key-id",
            null!,
            "inline-key",
            new Dictionary<string, string>
            {
                ["apigw"] = "https://api.example.com/apigw"
            });
    }
}