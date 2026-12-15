using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class DdosSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /security/ddos | DDoS対策サービスリソースの作成\n");

        var location = ReadEnumInput<DdosRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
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
        var body = new DdosRequestBody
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
        var response = await _client.Security.Ddos.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /security/ddos | DDoS対策サービスリソース一覧の取得\n");

        var response = await _client.Security.Ddos.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /security/ddos/{resourceGroupName} | DDoS対策サービスリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Security.Ddos[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /security/ddos/status/{resourceGroupName}/{deploymentName} | DDoS対策サービスリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Security.Ddos.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /security/ddos/{resourceGroupName} | DDoS対策サービスリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Security.Ddos[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたDDoS対策サービスリソースの削除が開始されました（レスポンスボディなし）");
    }
}
