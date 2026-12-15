using Sacloud.Sdk.AddOn.Samples.Samples;

namespace Sacloud.Sdk.AddOn.Samples;

public sealed class AddOnOperations
{
    private readonly Dictionary<string, OperationDetail> operations;

    public AddOnOperations(AddOnClient client)
    {
        ArgumentNullException.ThrowIfNull(client);

        AiSample aiSample = new(client);
        CdnSample cdnSample = new(client);
        DdosSample ddosSample = new(client);
        WafSample wafSample = new(client);
        VulnerabilitySample vulnerabilitySample = new(client);
        DataLakeSample dataLakeSample = new(client);
        DwhSample dwhSample = new(client);
        EtlSample etlSample = new(client);
        QuerySample querySample = new(client);
        SearchSample searchSample = new(client);
        StreamingSample streamingSample = new(client);

        operations = new Dictionary<string, OperationDetail>
        {
            { "1-1", new("AI機能リソース一覧の取得", aiSample.ListAsync) },
            { "1-2", new("AI機能リソースの取得", aiSample.GetAsync) },
            { "1-3", new("AI機能リソースの作成", aiSample.CreateAsync) },
            { "1-4", new("AI機能リソースの削除", aiSample.DeleteAsync) },
            { "1-5", new("AI機能リソースのステータス取得", aiSample.GetStatusAsync) },
            { "2-1", new("CDNサービスリソース一覧の取得", cdnSample.ListAsync) },
            { "2-2", new("CDNサービスリソースの取得", cdnSample.GetAsync) },
            { "2-3", new("CDNサービスリソースの作成", cdnSample.CreateAsync) },
            { "2-4", new("CDNサービスリソースの削除", cdnSample.DeleteAsync) },
            { "2-5", new("CDNサービスリソースのステータス取得", cdnSample.GetStatusAsync) },
            { "2-6", new("CDNサービスリソースのキャッシュ削除", cdnSample.PurgeAsync) },
            { "3-1", new("DDoS対策サービスリソース一覧の取得", ddosSample.ListAsync) },
            { "3-2", new("DDoS対策サービスリソースの取得", ddosSample.GetAsync) },
            { "3-3", new("DDoS対策サービスリソースの作成", ddosSample.CreateAsync) },
            { "3-4", new("DDoS対策サービスリソースの削除", ddosSample.DeleteAsync) },
            { "3-5", new("DDoS対策サービスリソースのステータス取得", ddosSample.GetStatusAsync) },
            { "4-1", new("WAFサービスリソース一覧の取得", wafSample.ListAsync) },
            { "4-2", new("WAFサービスリソースの取得", wafSample.GetAsync) },
            { "4-3", new("WAFサービスリソースの作成", wafSample.CreateAsync) },
            { "4-4", new("WAFサービスリソースの削除", wafSample.DeleteAsync) },
            { "4-5", new("WAFサービスリソースのステータス取得", wafSample.GetStatusAsync) },
            { "5-1", new("脆弱性検出サービスリソース一覧の取得", vulnerabilitySample.ListAsync) },
            { "5-2", new("脆弱性検出サービスリソースの取得", vulnerabilitySample.GetAsync) },
            { "5-3", new("脆弱性検出サービスリソースの作成", vulnerabilitySample.CreateAsync) },
            { "5-4", new("脆弱性検出サービスリソースの削除", vulnerabilitySample.DeleteAsync) },
            { "6-1", new("データレイクリソース一覧の取得", dataLakeSample.ListAsync) },
            { "6-2", new("データレイクリソースの取得", dataLakeSample.GetAsync) },
            { "6-3", new("データレイクリソースの作成", dataLakeSample.CreateAsync) },
            { "6-4", new("データレイクリソースの削除", dataLakeSample.DeleteAsync) },
            { "6-5", new("データレイクリソースのステータス取得", dataLakeSample.GetStatusAsync) },
            { "7-1", new("データウェアハウスリソース一覧の取得", dwhSample.ListAsync) },
            { "7-2", new("データウェアハウスリソースの取得", dwhSample.GetAsync) },
            { "7-3", new("データウェアハウスリソースの作成", dwhSample.CreateAsync) },
            { "7-4", new("データウェアハウスリソースの削除", dwhSample.DeleteAsync) },
            { "7-5", new("データウェアハウスリソースのステータス取得", dwhSample.GetStatusAsync) },
            { "8-1", new("データETLリソース一覧の取得", etlSample.ListAsync) },
            { "8-2", new("データETLリソースの取得", etlSample.GetAsync) },
            { "8-3", new("データETLリソースの作成", etlSample.CreateAsync) },
            { "8-4", new("データETLリソースの削除", etlSample.DeleteAsync) },
            { "8-5", new("データETLリソースのステータス取得", etlSample.GetStatusAsync) },
            { "9-1", new("クエリ機能リソース一覧の取得", querySample.ListAsync) },
            { "9-2", new("クエリ機能リソースの取得", querySample.GetAsync) },
            { "9-3", new("クエリ機能リソースの作成", querySample.CreateAsync) },
            { "9-4", new("クエリ機能リソースの削除", querySample.DeleteAsync) },
            { "9-5", new("クエリ機能リソースのステータス取得", querySample.GetStatusAsync) },
            { "10-1", new("検索機能リソース一覧の取得", searchSample.ListAsync) },
            { "10-2", new("検索機能リソースの取得", searchSample.GetAsync) },
            { "10-3", new("検索機能リソースの作成", searchSample.CreateAsync) },
            { "10-4", new("検索機能リソースの削除", searchSample.DeleteAsync) },
            { "10-5", new("検索機能リソースのステータス取得", searchSample.GetStatusAsync) },
            { "11-1", new("ストリーミング処理機能リソース一覧の取得", streamingSample.ListAsync) },
            { "11-2", new("ストリーミング処理機能リソースの取得", streamingSample.GetAsync) },
            { "11-3", new("ストリーミング処理機能リソースの作成", streamingSample.CreateAsync) },
            { "11-4", new("ストリーミング処理機能リソースの削除", streamingSample.DeleteAsync) },
            { "11-5", new("ストリーミング処理機能リソースのステータス取得", streamingSample.GetStatusAsync) }
        };
    }

    public async Task<bool> RunInteractiveMenuAsync()
    {
        Console.WriteLine("\n実行する操作を選択してください:");
        foreach (KeyValuePair<string, OperationDetail> operation in operations)
        {
            Console.WriteLine($"{operation.Key}. {operation.Value.Description}");
        }

        Console.WriteLine("0. 終了");
        Console.WriteLine("-------------------------");
        Console.Write("選択 (例: 1-1, 2-1, 0): ");

        string? choice = Console.ReadLine()?.Trim();
        if (choice is null or "0")
        {
            return true;
        }
        if (string.IsNullOrWhiteSpace(choice))
        {
            Console.WriteLine("番号が未入力です。再入力してください。");
            return false;
        }
        if (!operations.TryGetValue(choice, out OperationDetail? operationDetail))
        {
            Console.WriteLine("無効な番号が選択されました。");
            return false;
        }

        await operationDetail.ExecuteAsync();
        return false;
    }

    private sealed record OperationDetail(string Description, Func<Task> ExecuteAsync);
}