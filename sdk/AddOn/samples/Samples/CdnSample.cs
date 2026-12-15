using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class CdnSample(AddOnClient client) : AbstractSample(client)
{
    /// <summary>
    /// CDNサービスリソースを作成する
    /// </summary>
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /cdn | CDNサービスリソースの作成\n");

        var location = ReadEnumInput<NetworkRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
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
        var body = new NetworkRequestBody
        {
            Location = location,
            Profile = new FrontDoorProfile
            {
                Level = level
            },
            Endpoint = new FrontDoorEndpoint
            {
                Route = new FrontDoorRoute
                {
                    Patterns = patterns,
                    OriginGroup = new FrontDoorOriginGroup
                    {
                        Origin = new FrontDoorOrigin
                        {
                            HostName = hostName,
                            HostHeader = hostHeader
                        }
                    }
                }
            }
        };

        var response = await _client.Cdn.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    /// <summary>
    /// CDNサービスリソースの一覧を取得する
    /// </summary>
    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /cdn | CDNサービスリソース一覧の取得\n");

        var response = await _client.Cdn.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    /// <summary>
    /// 指定されたCDNサービスリソースを取得する
    /// </summary>
    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /cdn/{resourceGroupName} | CDNサービスリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");

        var response = await _client.Cdn[resourceGroupName].GetAsync();
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    /// <summary>
    /// 指定されたCDNサービスリソースのステータスを取得する
    /// </summary>
    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /cdn/status/{resourceGroupName}/{deploymentName} | CDNサービスリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Cdn.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    /// <summary>
    /// 指定されたCDNサービスリソースを削除する
    /// </summary>
    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /cdn/{resourceGroupName} | CDNサービスリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Cdn[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたCDNサービスリソースの削除が開始されました（レスポンスボディなし）");
    }

    /// <summary>
    /// 指定されたCDNサービスリソースのキャッシュを削除する
    /// </summary>
    public async Task PurgeAsync()
    {
        Console.WriteLine("\nPOST /cdn/{resourceGroupName}/purge | CDNサービスリソースのキャッシュ削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var location = ReadEnumInput<CachePurgeRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        Console.WriteLine("パージ対象のコンテンツパスを1行ずつ入力してください。空行で入力を終了します。");
        var contentPaths = new List<string>();
        while (true)
        {
            var contentPath = Console.ReadLine();
            if (string.IsNullOrEmpty(contentPath))
            {
                break;
            }
            contentPaths.Add(contentPath);
        }

        var body = new CachePurgeRequestBody
        {
            Location = location,
            ContentPaths = contentPaths
        };
        var response = await _client.Cdn[resourceGroupName].Purge.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine($"ResourceGroupName: {response.ResourceGroupName ?? "(null)"}");
    }
}
