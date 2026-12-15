using Sacloud.Sdk.SecretManager;
using Sacloud.Sdk.SecretManager.Models;

namespace Sacloud.sdk.SecretManager.Samples;

/// <summary>
/// SecretManagerの各種操作を実装するクラス
/// </summary>
public class SecretManagerOperations(SecretManagerClient client)
{
    private readonly SecretManagerClient _client = client;

    private readonly float DELAY_SECONDS = 0.5f;

    /// <summary>
    /// ユーザーからの入力を読み取る
    /// </summary>
    private string? ReadUserInput(string variableName)
    {
        Console.Write($"{variableName}: ");
        string? value = Console.ReadLine()?.Trim();
        return value;
    }

    /// <summary>
    /// タグを表示用文字列に変換する
    /// </summary>
    private string FormatTags(List<string>? tags)
    {
        if (tags is null)
        {
            return "(null)";
        }

        return string.Join(", ", tags);
    }

    /// <summary>
    /// ユーザーに操作メニューを表示し、選択された操作を実行する
    /// </summary>
    /// <returns>ゾーン選択に戻る場合は true、それ以外は false。</returns>
    public async Task<bool> RunInteractiveMenuAsync()
    {
        Console.WriteLine("\n実行する操作を選択してください:");
        Console.WriteLine("1. Vaultを作成");
        Console.WriteLine("2. Vault一覧を取得");
        Console.WriteLine("3. Vault詳細を取得");
        Console.WriteLine("4. Vaultを更新");
        Console.WriteLine("5. Vaultを削除");
        Console.WriteLine("6. Secretを作成");
        Console.WriteLine("7. Secret一覧を取得");
        Console.WriteLine("8. Secretを削除");
        Console.WriteLine("9. Secretをアンベール");
        Console.WriteLine("0. ゾーン選択に戻る");
        Console.WriteLine("---------------------");
        string? choice = ReadUserInput("選択 (0 ~ 9 から入力)");

        switch (choice)
        {
            case "0":
                return true;
            case "1":
                await CreateVaultAsync();
                break;
            case "2":
                await ListVaultsAsync();
                break;
            case "3":
                await GetVaultDetailsAsync();
                break;
            case "4":
                await UpdateVaultAsync();
                break;
            case "5":
                await DeleteVaultAsync();
                break;
            case "6":
                await CreateSecretAsync();
                break;
            case "7":
                await ListSecretsAsync();
                break;
            case "8":
                await DeleteSecretAsync();
                break;
            case "9":
                await UnveilSecretAsync();
                break;
            default:
                Console.WriteLine("無効な番号が選択されました。");
                break;
        }

        return false;
    }

    /// <summary>
    /// Vault一覧を取得する
    /// </summary>
    private async Task ListVaultsAsync()
    {
        PaginatedVaultList? response = await _client.Secretmanager.Vaults.GetAsync(
        x =>
        {
            x.QueryParameters.Count = 10;
            x.QueryParameters.From = 0;
        });

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"Count: {response.Count}");
        Console.WriteLine($"From: {response.From}");
        Console.WriteLine($"Total: {response.Total}");
        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Vaults:");
        if (response?.Vaults == null || response.Vaults.Count == 0)
        {
            Console.WriteLine("- (null)");
            return;
        }

        foreach (Vault vault in response.Vaults)
        {
            Console.WriteLine($"- ID: {vault.ID}");
            Console.WriteLine($"  Name: {vault.Name}");
            Console.WriteLine($"  Description: {vault.Description}");
            Console.WriteLine($"  KmsKeyID: {vault.KmsKeyID}");
            Console.WriteLine($"  CreatedAt: {vault.CreatedAt}");
            Console.WriteLine($"  ModifiedAt: {vault.ModifiedAt}");
            Console.WriteLine($"  Tags: {FormatTags(vault.Tags)}");
        }
    }

    /// <summary>
    /// Vaultを作成する
    /// </summary>
    private async Task CreateVaultAsync()
    {
        string? kmsKeyId = ReadUserInput("KMS Key IDを入力してください");
        string? vaultName = ReadUserInput("Vault 名を入力してください");
        string? vaultDescription = ReadUserInput("Vault 説明を入力してください");

        WrappedCreateVaultRequest body = new WrappedCreateVaultRequest
        {
            Vault = new CreateVaultRequest
            {
                Name = vaultName,
                Description = vaultDescription,
                KmsKeyID = kmsKeyId,
                Tags = new List<string> { "sample" }
            }
        };

        WrappedCreateVault? response = await _client.Secretmanager.Vaults.PostAsync(body);
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Vault:");
        Console.WriteLine($"  ID: {response.Vault.ID}");
        Console.WriteLine($"  Name: {response.Vault.Name}");
        Console.WriteLine($"  Description: {response.Vault.Description}");
        Console.WriteLine($"  KmsKeyID: {response.Vault.KmsKeyID}");
        Console.WriteLine($"  CreatedAt: {response.Vault.CreatedAt}");
        Console.WriteLine($"  ModifiedAt: {response.Vault.ModifiedAt}");
        Console.WriteLine($"  Tags: {FormatTags(response.Vault.Tags)}");
    }

    /// <summary>
    /// Vaultの詳細を取得する
    /// </summary>
    private async Task GetVaultDetailsAsync()
    {
        string? vaultId = ReadUserInput("詳細を取得するVault IDを入力してください");

        WrappedVault? response = await _client.Secretmanager.Vaults[vaultId].GetAsync();
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Vault:");
        Console.WriteLine($"  ID: {response.Vault.ID}");
        Console.WriteLine($"  Name: {response.Vault.Name}");
        Console.WriteLine($"  Description: {response.Vault.Description}");
        Console.WriteLine($"  KmsKeyID: {response.Vault.KmsKeyID}");
        Console.WriteLine($"  CreatedAt: {response.Vault.CreatedAt}");
        Console.WriteLine($"  ModifiedAt: {response.Vault.ModifiedAt}");
        Console.WriteLine($"  Tags: {FormatTags(response.Vault.Tags)}");
    }

    /// <summary>
    /// Vaultを更新する
    /// </summary>
    private async Task UpdateVaultAsync()
    {
        string? vaultId = ReadUserInput("更新するVault IDを入力してください");
        string? vaultName = ReadUserInput("更新後のVault 名を入力してください");
        string? vaultDescription = ReadUserInput("更新後のVault 説明を入力してください");

        WrappedVaultRequest body = new WrappedVaultRequest
        {
            Vault = new VaultRequest
            {
                Name = vaultName,
                Description = vaultDescription,
                Tags = new List<string> { "updated" }
            }
        };
        WrappedVault? response = await _client.Secretmanager.Vaults[vaultId].PutAsync(body);
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Vault:");
        Console.WriteLine($"  ID: {response.Vault.ID}");
        Console.WriteLine($"  Name: {response.Vault.Name}");
        Console.WriteLine($"  Description: {response.Vault.Description}");
        Console.WriteLine($"  KmsKeyID: {response.Vault.KmsKeyID}");
        Console.WriteLine($"  CreatedAt: {response.Vault.CreatedAt}");
        Console.WriteLine($"  ModifiedAt: {response.Vault.ModifiedAt}");
        Console.WriteLine($"  Tags: {FormatTags(response.Vault.Tags)}");
    }

    /// <summary>
    /// Vaultを削除する
    /// </summary>
    private async Task DeleteVaultAsync()
    {
        string? vaultId = ReadUserInput("削除するVault IDを入力してください");

        await _client.Secretmanager.Vaults[vaultId].DeleteAsync();
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine("Vaultを削除しました。(レスポンスボディ無し)");
    }

    /// <summary>
    /// Secret一覧を取得する
    /// </summary>
    private async Task ListSecretsAsync()
    {
        string? vaultId = ReadUserInput("Secret一覧を取得するVault IDを入力してください");

        PaginatedSecretResponseList? response = await _client.Secretmanager.Vaults[vaultId].Secrets.GetAsync(
            x =>
            {
                x.QueryParameters.Count = 10;
                x.QueryParameters.From = 0;
            });

        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"Count: {response.Count}");
        Console.WriteLine($"From: {response.From}");
        Console.WriteLine($"Total: {response.Total}");
        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Secrets:");
        if (response?.Secrets == null || response.Secrets.Count == 0)
        {
            Console.WriteLine("- (null)");
            return;
        }

        foreach (SecretResponse secret in response.Secrets)
        {
            Console.WriteLine($"- Name: {secret.Name}");
            Console.WriteLine($"  LatestVersion: {secret.LatestVersion}");
        }
    }

    /// <summary>
    /// Secretを作成する
    /// </summary>
    private async Task CreateSecretAsync()
    {
        string? vaultId = ReadUserInput("Secretを作成するVault IDを入力してください");
        string? secretName = ReadUserInput("作成するSecret名を入力してください");
        string? secretValue = ReadUserInput("作成するSecret値を入力してください");

        WrappedCreateSecretRequest body = new WrappedCreateSecretRequest
        {
            Secret = new CreateSecretRequest
            {
                Name = secretName,
                Value = secretValue
            }
        };

        WrappedCreateSecretResponse? response = await _client.Secretmanager.Vaults[vaultId].Secrets.PostAsync(body);
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Secret:");
        Console.WriteLine($"  Name: {response?.Secret?.Name}");
        Console.WriteLine($"  LatestVersion: {response?.Secret?.LatestVersion}");
    }

    /// <summary>
    /// Secretを削除する
    /// </summary>
    private async Task DeleteSecretAsync()
    {
        string? vaultId = ReadUserInput("Secretを削除するVault IDを入力してください");
        string? secretName = ReadUserInput("削除するSecret名を入力してください");

        WrappedDeleteSecretRequest body = new WrappedDeleteSecretRequest
        {
            Secret = new WrappedDeleteSecretRequest_Secret
            {
                Name = secretName
            }
        };

        await _client.Secretmanager.Vaults[vaultId].Secrets.DeleteAsync(body);
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine("Secretを削除しました。(レスポンスボディ無し)");
    }

    /// <summary>
    /// Secretをアンベールする
    /// </summary>
    private async Task UnveilSecretAsync()
    {
        string? vaultId = ReadUserInput("SecretをアンベールするVault IDを入力してください");
        string? secretName = ReadUserInput("アンベールするSecret名を入力してください");
        string? versionInput = ReadUserInput("バージョンを入力してください (省略可)");
        int? version = null;
        if (int.TryParse(versionInput, out int parsedVersion))
        {
            version = parsedVersion;
        }

        WrappedUnveilRequest body = new WrappedUnveilRequest
        {
            Secret = new UnveilRequest
            {
                Name = secretName,
                Version = version
            }
        };

        WrappedUnveilResponse? response = await _client.Secretmanager.Vaults[vaultId].Secrets.Unveil.PostAsync(body);
        await Task.Delay(TimeSpan.FromSeconds(DELAY_SECONDS)); // ログの可読性のため少し待機
        Console.WriteLine();

        Console.WriteLine($"IsOk: {response.IsOk}");
        Console.WriteLine($"Secret:");
        Console.WriteLine($"  Name: {response.Secret.Name}");
        Console.WriteLine($"  Value: {response.Secret.Value}");
        Console.WriteLine($"  Version: {response.Secret.Version}");
    }
}
