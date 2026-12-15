using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class DataLakeSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /analytics/datalake | データレイクリソースの作成\n");

        var location = ReadEnumInput<DatalakePostRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var performance = ReadIntInput("パフォーマンス (1: Standard, 2: Premium)", "パフォーマンス");
        var redundancy = ReadIntInput("冗長性 (1: LRS, 2: GRS, 3: ZRS, 4: GZRS)", "冗長性");
        var body = new DatalakePostRequestBody { Location = location, Performance = performance, Redundancy = redundancy };
        var response = await _client.Analytics.Datalake.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /analytics/datalake | データレイクリソース一覧の取得\n");

        var response = await _client.Analytics.Datalake.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /analytics/datalake/{resourceGroupName} | データレイクリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Analytics.Datalake[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /analytics/datalake/status/{resourceGroupName}/{deploymentName} | データレイクリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Analytics.Datalake.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /analytics/datalake/{resourceGroupName} | データレイクリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Analytics.Datalake[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたデータレイクリソースの削除が開始されました（レスポンスボディなし）");
    }
}
