using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public class AiSample(AddOnClient client) : AbstractSample(client)
{
    /// <summary>
    /// AI機能リソースを作成する
    /// </summary>
    public async Task CreateAsync()
    {
        Console.WriteLine("\nPOST /ai | AI機能リソースの作成\n");

        var location = ReadEnumInput<AiRequestBody_location>("デプロイ先のリージョン (japaneast)", "デプロイ先のリージョン");
        var sku = ReadIntInput("SKU (1: S0)", "SKU");

        var body = new AiRequestBody
        {
            Location = location,
            Sku = sku
        };

        var response = await _client.Ai.PostAsync(body);

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintPostDeploymentResponse(response);
    }

    /// <summary>
    /// AI機能リソースの一覧を取得する
    /// </summary>
    public async Task ListAsync()
    {
        Console.WriteLine("\nGET /ai | AI機能リソース一覧の取得\n");

        var response = await _client.Ai.GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機

        Console.WriteLine();
        PrintListResourcesResponse(response);
    }

    /// <summary>
    /// 指定されたAI機能リソースを取得する
    /// </summary>
    public async Task GetAsync()
    {
        Console.WriteLine("\nGET /ai/{resourceGroupName} | AI機能リソースの取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");

        var response = await _client.Ai[resourceGroupName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        await PrintGetResourceResponseAsync(response);
    }

    /// <summary>
    /// 指定されたAI機能リソースのステータスを取得する
    /// </summary>
    public async Task GetStatusAsync()
    {
        Console.WriteLine("\nGET /ai/status/{resourceGroupName}/{deploymentName} | AI機能リソースのステータス取得\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");
        var deploymentName = ReadRequiredInput("デプロイメント名");

        var response = await _client.Ai.Status[resourceGroupName][deploymentName].GetAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        PrintDeploymentStatus(response);
    }

    /// <summary>
    /// 指定されたAI機能リソースを削除する
    /// </summary>
    public async Task DeleteAsync()
    {
        Console.WriteLine("\nDELETE /ai/{resourceGroupName} | AI機能リソースの削除\n");

        var resourceGroupName = ReadRequiredInput("リソースグループ名");

        await _client.Ai[resourceGroupName].DeleteAsync();

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS));

        Console.WriteLine();
        Console.WriteLine("指定されたAI機能リソースの削除が開始されました（レスポンスボディなし）");
    }
}
