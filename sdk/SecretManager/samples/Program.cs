// さくらのクラウドに作成したSecretManagerに対してSDKを介してリクエストを送信する
// 対話メニューを用いてVault/Secretの基本操作を確認するサンプル
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Sacloud.sdk.SecretManager.Samples;
using Sacloud.Sdk.SecretManager;
using Sacloud.Sdk.Shared.Helpers;
using Sacloud.Sdk.Shared.Models;

// ロガーファクトリーの設定
using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole().SetMinimumLevel(LogLevel.Information);
});

// 認証プロバイダの初期化
// 使用する認証方法に応じて、認証プロバイダを選択してください。
// 本サンプルコードでは、APIキー認証を例として使用します。
// サービスプリンシパル認証を利用する場合は、コメントアウトされているコードを参考にしてください。

// APIキー認証を利用する
string accessToken = "<YOUR_API_KEY_ACCESS_TOKEN>";
string accessTokenSecret = "<YOUR_API_KEY_ACCESS_TOKEN_SECRET>";
BasicAuthenticationProvider authProvider = new BasicAuthenticationProvider(accessToken, accessTokenSecret);

// サービスプリンシパル認証を利用する
/*
string jwt = "<YOUR_JSON_WEB_TOKEN>";

ServicePrincipalOAuth2AccessToken servicePrincipalOAuth2AccessToken = await AccessTokenHelper.GetAccessTokenAsync(jwt, loggerFactory: loggerFactory);
ApiKeyAuthenticationProvider authProvider = new ApiKeyAuthenticationProvider(
    $"Bearer {servicePrincipalOAuth2AccessToken.AccessToken}",
    "Authorization",
    ApiKeyAuthenticationProvider.KeyLocation.Header);
*/

// 認証プロバイダの選択
using HttpClientRequestAdapter adapter = new HttpClientRequestAdapter(authProvider);

while (true)
{
    // SecretManagerクライアントの初期化
    var zone = SelectZone();
    if (!zone.HasValue) break;
    SecretManagerClient client = new SecretManagerClient(adapter, zone.Value, loggerFactory);

    while (true)
    {
        try
        {
            // 操作を実行
            var operations = new SecretManagerOperations(client);
            if (await operations.RunInteractiveMenuAsync())
            {
                break;
            }
        }
        catch (ValidationException ex)
        {
            Console.WriteLine();
            Console.Error.WriteLine($"バリデーションエラーが発生しました。");
            foreach (string validationError in ex.Message.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                Console.Error.WriteLine($"  - {validationError.TrimEnd('\r')}");
            }
        }
        catch (ApiError ex)
        {
            Console.WriteLine();
            Console.Error.WriteLine($"APIエラーが発生しました。");
            Console.Error.WriteLine($"  - ステータスコード: {ex.ResponseStatusCode}");

            if (ex.ResponseBody is null || !ex.ResponseBody.Any())
            {
                Console.Error.WriteLine("  - エラーレスポンス本文: なし");
                continue;
            }

            Console.Error.WriteLine("  - エラーレスポンス本文:");
            foreach (KeyValuePair<string, object> entry in ex.ResponseBody)
            {
                Console.Error.WriteLine($"    - {entry.Key}: {entry.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.Error.WriteLine($"エラーが発生しました。");
            Console.Error.WriteLine($"  - {ex.Message}");
        }
    }
}

/// <summary>
/// 利用するゾーンを対話的に選択する
/// </summary>
static SecretManagerClient.SakuraCloudZone? SelectZone()
{
    Console.WriteLine("\n使用するゾーンを選択してください:");
    Console.WriteLine("1. Is1a (石狩第1ゾーン)");
    Console.WriteLine("2. Is1b (石狩第2ゾーン)");
    Console.WriteLine("3. Is1c (石狩第3ゾーン)");
    Console.WriteLine("4. Tk1a (東京第1ゾーン)");
    Console.WriteLine("5. Tk1b (東京第2ゾーン)");
    Console.WriteLine("0. 終了");
    Console.WriteLine("---------------------");
    Console.Write("選択 (1 ~ 5 から入力): ");

    var input = Console.ReadLine();
    switch (input)
    {
        case "0":
            return null;
        case "1":
            return SecretManagerClient.SakuraCloudZone.Is1a;
        case "2":
            return SecretManagerClient.SakuraCloudZone.Is1b;
        case "3":
            return SecretManagerClient.SakuraCloudZone.Is1c;
        case "4":
            return SecretManagerClient.SakuraCloudZone.Tk1a;
        case "5":
            return SecretManagerClient.SakuraCloudZone.Tk1b;
        default:
            Console.WriteLine("無効な番号のため Is1a を使用します。");
            return SecretManagerClient.SakuraCloudZone.Is1a;
    }
}
