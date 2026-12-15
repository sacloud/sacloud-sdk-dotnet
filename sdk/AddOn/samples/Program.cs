using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Logging;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Sacloud.Sdk.AddOn;
using Sacloud.Sdk.AddOn.Samples;
using Sacloud.Sdk.Shared.Models;
using Sacloud.Sdk.Shared.Helpers;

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
/*
string jwt = "<YOUR_JSON_WEB_TOKEN>";

ServicePrincipalOAuth2AccessToken servicePrincipalOAuth2AccessToken = await AccessTokenHelper.GetAccessTokenAsync(jwt, loggerFactory: loggerFactory);
ApiKeyAuthenticationProvider authProvider = new(
    $"Bearer {servicePrincipalOAuth2AccessToken.AccessToken}",
    "Authorization",
    ApiKeyAuthenticationProvider.KeyLocation.Header);
*/

// 認証プロバイダーを使用してアダプターを初期化
using HttpClientRequestAdapter adapter = new(authProvider);

// AddOnクライアントの初期化
var addOnClient = new AddOnClient(adapter, loggerFactory);

// 操作を実行
var operations = new AddOnOperations(addOnClient);
while (true)
{
    try
    {
        if (await operations.RunInteractiveMenuAsync())
        {
            break;
        }
    }
    catch (ValidationException ex)
    {
        Console.WriteLine();
        Console.Error.WriteLine("バリデーションエラーが発生しました。");
        foreach (string validationError in ex.Message.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Console.Error.WriteLine($"  - {validationError.TrimEnd('\r')}");
        }
    }
    catch (ApiError ex)
    {
        Console.WriteLine();
        Console.Error.WriteLine("APIエラーが発生しました。");
        Console.Error.WriteLine($"ステータスコード: {ex.ResponseStatusCode}");
        Console.Error.WriteLine($"エラーメッセージ: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.Error.WriteLine("エラーが発生しました。");
        Console.Error.WriteLine($"エラーメッセージ: {ex}");
    }
}
