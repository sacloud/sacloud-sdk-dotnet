using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class StreamingSample(AddOnClient client) : AbstractSample(client)
{
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /analytics/streaming | ストリーミング処理機能リソースの作成\n");

        var location = ReadEnumInput<StreamingRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var unitCount = ReadRequiredInput("ストリーミングユニット数");
        var body = new StreamingRequestBody { Location = location, UnitCount = unitCount };
        var response = await _client.Analytics.Streaming.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /analytics/streaming | ストリーミング処理機能リソース一覧の取得\n");

        var response = await _client.Analytics.Streaming.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /analytics/streaming/{resourceGroupName} | ストリーミング処理機能リソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var response = await _client.Analytics.Streaming[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /analytics/streaming/status/{resourceGroupName}/{deploymentName} | ストリーミング処理機能リソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");
        var response = await _client.Analytics.Streaming.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /analytics/streaming/{resourceGroupName} | ストリーミング処理機能リソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        await _client.Analytics.Streaming[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたストリーミング処理機能リソースの削除が開始されました（レスポンスボディなし）");
    }
}
