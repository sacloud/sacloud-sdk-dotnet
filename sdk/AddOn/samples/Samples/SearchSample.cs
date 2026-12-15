using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class SearchSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /analytics/search | 検索機能リソースの作成\n");

        var location = ReadEnumInput<SearchPostRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var partitionCount = ReadIntInput("パーティション数", "パーティション数");
        var replicaCount = ReadIntInput("レプリカ数", "レプリカ数");
        var sku = ReadIntInput("SKU", "SKU");
        var body = new SearchPostRequestBody { Location = location, PartitionCount = partitionCount, ReplicaCount = replicaCount, Sku = sku };
        var response = await _client.Analytics.Search.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /analytics/search | 検索機能リソース一覧の取得\n");

        var response = await _client.Analytics.Search.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /analytics/search/{resourceGroupName} | 検索機能リソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Analytics.Search[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /analytics/search/status/{resourceGroupName}/{deploymentName} | 検索機能リソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Analytics.Search.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /analytics/search/{resourceGroupName} | 検索機能リソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Analytics.Search[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定された検索機能リソースの削除が開始されました（レスポンスボディなし）");
    }
}
