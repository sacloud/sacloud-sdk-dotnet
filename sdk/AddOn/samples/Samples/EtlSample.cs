using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class EtlSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /analytics/etl | データETLリソースの作成\n");

        var location = ReadEnumInput<EtlPostRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var body = new EtlPostRequestBody { Location = location };
        var response = await _client.Analytics.Etl.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /analytics/etl | データETLリソース一覧の取得\n");

        var response = await _client.Analytics.Etl.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /analytics/etl/{resourceGroupName} | データETLリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Analytics.Etl[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /analytics/etl/status/{resourceGroupName}/{deploymentName} | データETLリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Analytics.Etl.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /analytics/etl/{resourceGroupName} | データETLリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Analytics.Etl[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたデータETLリソースの削除が開始されました（レスポンスボディなし）");
    }
}
