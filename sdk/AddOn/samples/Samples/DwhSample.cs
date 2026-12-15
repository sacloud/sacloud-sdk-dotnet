using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class DwhSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /analytics/dwh | データウェアハウスリソースの作成\n");

        var location = ReadEnumInput<DatawarehousePostRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var body = new DatawarehousePostRequestBody { Location = location };
        var response = await _client.Analytics.Dwh.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /analytics/dwh | データウェアハウスリソース一覧の取得\n");

        var response = await _client.Analytics.Dwh.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /analytics/dwh/{resourceGroupName} | データウェアハウスリソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Analytics.Dwh[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /analytics/dwh/status/{resourceGroupName}/{deploymentName} | データウェアハウスリソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Analytics.Dwh.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /analytics/dwh/{resourceGroupName} | データウェアハウスリソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Analytics.Dwh[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたデータウェアハウスリソースの削除が開始されました（レスポンスボディなし）");
    }
}
