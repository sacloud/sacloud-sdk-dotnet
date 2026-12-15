// さくらのクラウドCloudHSMリソースに対してSDKを介してリクエストを送信する
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Sacloud.Sdk.CloudHSM;
using Sacloud.Sdk.CloudHSM.Samples;
using Sacloud.Sdk.Shared.Helpers;
using Sacloud.Sdk.Shared.Models;

// ロガーファクトリーの設定
using var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole().SetMinimumLevel(LogLevel.Information);
});

// APIキー認証を利用する
string accessToken = "<YOUR_API_KEY_ACCESS_TOKEN>";
string accessTokenSecret = "<YOUR_API_KEY_ACCESS_TOKEN_SECRET>";

BasicAuthenticationProvider authProvider = new(accessToken, accessTokenSecret);

// サービスプリンシパル認証を利用する場合は、上記のAPIキー認証のコードの代わりに以下のコメントアウトされたコードを使用する
//string jwt = "<YOUR_JSON_WEB_TOKEN>";

//ServicePrincipalOAuth2AccessToken servicePrincipalOAuth2AccessToken = await AccessTokenHelper.GetAccessTokenAsync(jwt, loggerFactory: loggerFactory);
//ApiKeyAuthenticationProvider authProvider = new(
//    $"Bearer {servicePrincipalOAuth2AccessToken.AccessToken}",
//    "Authorization",
//    ApiKeyAuthenticationProvider.KeyLocation.Header);

// 認証プロバイダーを使用してアダプターを初期化
using HttpClientRequestAdapter adapter = new(authProvider);

try
{
    // CloudHSMクライアントの初期化
    // API接続先の選択であり、リソースの物理的な配置・保存先を保証するものではない
    var zone = SelectZone();
    var client = new CloudHSMClient(adapter, zone, loggerFactory);

    // 操作を実行
    var operations = new CloudHSMOperations(client);
    await operations.RunInteractiveMenuAsync();
}
catch (ApiError ex)
{
    Console.WriteLine("-----[APIエラーが発生しました]-----");
    Console.WriteLine($"ステータスコード: {ex.ResponseStatusCode}");
}
catch (Exception ex)
{
    Console.WriteLine("-----[エラーが発生しました]-----");
    Console.WriteLine(ex.Message);
}

/// <summary>
/// 利用するゾーンを対話的に選択する
/// </summary>
static CloudHSMClient.SakuraCloudZone SelectZone()
{
    Console.WriteLine("\n使用するゾーンを選択してください:");
    Console.WriteLine("1. Is1a (石狩第1ゾーン)");
    Console.WriteLine("2. Is1b (石狩第2ゾーン)");
    Console.WriteLine("3. Is1c (石狩第3ゾーン)");
    Console.WriteLine("4. Tk1a (東京第1ゾーン)");
    Console.WriteLine("5. Tk1b (東京第2ゾーン)");
    Console.WriteLine("選択 (1 ~ 5 から入力): ");

    var input = Console.ReadLine();
    switch (input)
    {
        case "1":
            return CloudHSMClient.SakuraCloudZone.Is1a;
        case "2":
            return CloudHSMClient.SakuraCloudZone.Is1b;
        case "3":
            return CloudHSMClient.SakuraCloudZone.Is1c;
        case "4":
            return CloudHSMClient.SakuraCloudZone.Tk1a;
        case "5":
            return CloudHSMClient.SakuraCloudZone.Tk1b;
        default:
            Console.WriteLine("無効な番号のため Is1a を使用します。");
            return CloudHSMClient.SakuraCloudZone.Is1a;
    }
}
