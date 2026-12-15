using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class WafSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /security/waf | WAFサービスリソースの作成\n");

        var location = ReadEnumInput<WafRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var level = ReadIntInput("価格レベル (1: Standard, 2: Premium)", "価格レベル");
        Console.WriteLine("ルートのパスパターンを1行ずつ入力してください。空行で入力を終了します。");
        var patterns = new List<string>();
        while (true)
        {
            var pattern = Console.ReadLine();
            if (string.IsNullOrEmpty(pattern))
            {
                break;
            }
            patterns.Add(pattern);
        }
        var hostName = ReadRequiredInput("配信元のホスト名");
        var hostHeader = ReadRequiredInput("配信元のホストヘッダー");
        var body = new WafRequestBody
        {
            Location = location,
            Profile = new FrontDoorProfile { Level = level },
            Endpoint = new FrontDoorEndpoint
            {
                Route = new FrontDoorRoute
                {
                    Patterns = patterns,
                    OriginGroup = new FrontDoorOriginGroup
                    {
                        Origin = new FrontDoorOrigin { HostName = hostName, HostHeader = hostHeader }
                    }
                }
            }
        };
        var response = await _client.Security.Waf.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /security/waf | WAFサービスリソース一覧の取得\n");

        var response = await _client.Security.Waf.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /security/waf/{resourceGroupName} | WAFサービスリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Security.Waf[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /security/waf/status/{resourceGroupName}/{deploymentName} | WAFサービスリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Security.Waf.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /security/waf/{resourceGroupName} | WAFサービスリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Security.Waf[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたWAFサービスリソースの削除が開始されました（レスポンスボディなし）");
    }
}
