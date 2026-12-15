using Microsoft.Kiota.Serialization;
using Sacloud.Sdk.AddOn.Models;

namespace Sacloud.Sdk.AddOn.Samples.Samples;

public abstract class AbstractSample(AddOnClient client)
{
    protected readonly AddOnClient _client = client
        ?? throw new ArgumentNullException(nameof(client));

    /// <summary>
    /// ログ可読性を確保するためにレスポンス表示を遅延させる時間の定数
    /// </summary>
    protected const float DELAY_SECONDS = 0.5f;

    /// <summary>
    /// ユーザーのコンソール入力を受け取り前後の空白を除去する
    /// </summary>
    /// <param name="name">入力する項目名</param>
    protected static string ReadRequiredInput(string name)
    {
        Console.Write($"{name}: ");
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{name}を入力してください。");
        }
        return value;
    }

    /// <summary>
    /// ユーザーのコンソール入力を受け取り大文字と小文字を区別せずに列挙値へ変換する
    /// </summary>
    /// <param name="prompt">コンソールに表示するプロンプト</param>
    /// <param name="name">入力する項目名</param>
    protected static TEnum ReadEnumInput<TEnum>(string prompt, string name) where TEnum : struct, Enum
    {
        var input = ReadRequiredInput(prompt);
        if (!Enum.TryParse<TEnum>(input, true, out var value) || !Enum.IsDefined(value))
        {
            throw new ArgumentException($"{name}が無効です。");
        }
        return value;
    }

    /// <summary>
    /// ユーザーのコンソール入力を受け取り整数に変換する
    /// </summary>
    /// <param name="prompt">コンソールに表示するプロンプト</param>
    /// <param name="name">入力する項目名</param>
    protected static int ReadIntInput(string prompt, string name)
    {
        var input = ReadRequiredInput(prompt);
        if (!int.TryParse(input, out var value))
        {
            throw new ArgumentException($"{name}には整数を入力してください。");
        }
        return value;
    }

    /// <summary>
    /// ListResourcesResponseスキーマをコンソールに表示する
    /// </summary>
    /// <param name="response">表示するListResourcesResponseオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    protected static void PrintListResourcesResponse(ListResourcesResponse response, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        if (response.Resources is null)
        {
            Console.WriteLine($"{indent}Resources: (null)");
            return;
        }
        if (response.Resources.Count <= 0)
        {
            Console.WriteLine($"{indent}Resources: (empty)");
            return;
        }
        Console.WriteLine($"{indent}Resources:");
        foreach (var resourceGroupResource in response.Resources)
        {
            if (resourceGroupResource.Id is null)
            {
                Console.WriteLine($"{indent}- Id: (null)");
            }
            else
            {
                Console.WriteLine($"{indent}- Id:");
                PrintResourceIdentifier(resourceGroupResource.Id, indentLevel + 2);
            }

            Console.WriteLine($"{indent}  HasData: {resourceGroupResource.HasData?.ToString() ?? "(null)"}");

            if (resourceGroupResource.Data is null)
            {
                Console.WriteLine($"{indent}  Data: (null)");
                continue;
            }
            else
            {
                Console.WriteLine($"{indent}  Data:");
                PrintResourceGroupData(resourceGroupResource.Data, indentLevel + 2);
            }
        }
    }

    /// <summary>
    /// ResourceIdentifierスキーマをコンソールに表示する
    /// </summary>
    /// <param name="resourceIdentifier">表示するResourceIdentifierオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    private static void PrintResourceIdentifier(ResourceIdentifier resourceIdentifier, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        if (resourceIdentifier.ResourceType is null)
        {
            Console.WriteLine($"{indent}ResourceType: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}ResourceType:");
            PrintResourceType(resourceIdentifier.ResourceType, indentLevel + 1);
        }

        Console.WriteLine($"{indent}Name: {resourceIdentifier.Name ?? "(null)"}");

        if (resourceIdentifier.Parent is null)
        {
            Console.WriteLine($"{indent}Parent: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}Parent:");
            PrintResourceIdentifier(resourceIdentifier.Parent, indentLevel + 1);
        }

        Console.WriteLine($"{indent}SubscriptionId: {resourceIdentifier.SubscriptionId ?? "(null)"}");
        Console.WriteLine($"{indent}Provider: {resourceIdentifier.Provider ?? "(null)"}");

        if(resourceIdentifier.Location is null)
        {
            Console.WriteLine($"{indent}Location: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}Location:");
            PrintAzureLocation(resourceIdentifier.Location, indentLevel + 1);
        }

        Console.WriteLine($"{indent}ResourceGroupName: {resourceIdentifier.ResourceGroupName ?? "(null)"}");
    }

    /// <summary>
    /// ResourceGroupDataスキーマをコンソールに表示する
    /// </summary>
    /// <param name="resourceGroupData">表示するResourceGroupDataオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    private static void PrintResourceGroupData(ResourceGroupData resourceGroupData, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        if(resourceGroupData.Id is null)
        {
            Console.WriteLine($"{indent}Id: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}Id:");
            PrintResourceIdentifier(resourceGroupData.Id, indentLevel + 1);
        }

        Console.WriteLine($"{indent}Name: {resourceGroupData.Name ?? "(null)"}");

        if(resourceGroupData.ResourceType is null)
        {
            Console.WriteLine($"{indent}ResourceType: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}ResourceType:");
            PrintResourceType(resourceGroupData.ResourceType, indentLevel + 1);
        }

        Console.WriteLine($"{indent}SystemData:");
        Console.WriteLine($"{indent}  CreatedBy: {resourceGroupData.SystemData?.CreatedBy ?? "(null)"}");
        Console.WriteLine($"{indent}  CreatedOn: {resourceGroupData.SystemData?.CreatedOn?.ToString() ?? "(null)"}");
        Console.WriteLine($"{indent}  LastModifiedBy: {resourceGroupData.SystemData?.LastModifiedBy ?? "(null)"}");
        Console.WriteLine($"{indent}  LastModifiedOn: {resourceGroupData.SystemData?.LastModifiedOn?.ToString() ?? "(null)"}");

        var tags = resourceGroupData.Tags?.AdditionalData;
        if (tags is not null && tags.Any())
        {
            Console.WriteLine($"{indent}Tags:");
            foreach (var tag in tags)
            {
                Console.WriteLine($"{indent}  {tag.Key}: {tag.Value?.ToString() ?? "(null)"}");
            }
        }
        else
        {
            Console.WriteLine($"{indent}Tags: (null)");
        }

        if (resourceGroupData.Location is null)
        {
            Console.WriteLine($"{indent}Location: (null)");
        }
        else
        {
            Console.WriteLine($"{indent}Location:");
            PrintAzureLocation(resourceGroupData.Location, indentLevel + 1);
        }

        Console.WriteLine($"{indent}ResourceGroupProvisioningState: {resourceGroupData.ResourceGroupProvisioningState ?? "(null)"}");

        Console.WriteLine($"{indent}ManagedBy: {resourceGroupData.ManagedBy ?? "(null)"}");
    }

    /// <summary>
    /// ResourceTypeスキーマをコンソールに表示する
    /// </summary>
    /// <param name="resourceType">表示するResourceTypeオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    private static void PrintResourceType(ResourceType resourceType, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        Console.WriteLine($"{indent}NameSpace: {resourceType.Namespace}");
        Console.WriteLine($"{indent}Type: {resourceType.Type}");
    }

    /// <summary>
    /// AzureLocationスキーマをコンソールに表示する
    /// </summary>
    /// <param name="location">表示するAzureLocationオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    private static void PrintAzureLocation(AzureLocation location, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);
        
        Console.WriteLine($"{indent}Name: {location.Name ?? "(null)"}");
        Console.WriteLine($"{indent}DisplayName: {location.DisplayName ?? "(null)"}");
    }

    /// <summary>
    /// GetResourceResponseスキーマをコンソールに非同期で表示する
    /// </summary>
    /// <param name="getResourceResponse">表示するGetResourceResponseオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    protected static async Task PrintGetResourceResponseAsync(GetResourceResponse getResourceResponse, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        var data = await getResourceResponse.Data.SerializeAsStringAsync("application/json");
        Console.WriteLine($"{indent}Data: {data}");

        Console.WriteLine($"{indent}Url: {getResourceResponse.Url}");

        Console.WriteLine($"{indent}ResourceGroup:");
        Console.WriteLine($"{indent}  Name: {getResourceResponse.ResourceGroup?.Name ?? "(null)"}");
        Console.WriteLine($"{indent}  Location: {getResourceResponse.ResourceGroup?.Location ?? "(null)"}");
    }

    /// <summary>
    /// PostDeploymentResponseスキーマをコンソールに表示する
    /// </summary>
    /// <param name="postDeploymentResponse">表示するPostDeploymentResponseオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    protected static void PrintPostDeploymentResponse(PostDeploymentResponse postDeploymentResponse, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        Console.WriteLine($"{indent}ResourceGroupName: {postDeploymentResponse.ResourceGroupName ?? "(null)"}");
        Console.WriteLine($"{indent}DeploymentName: {postDeploymentResponse.DeploymentName ?? "(null)"}");
    }

    /// <summary>
    /// DeploymentStatusスキーマをコンソールに表示する
    /// </summary>
    /// <param name="deploymentStatus">表示するDeploymentStatusオブジェクト</param>
    /// <param name="indentLevel">インデントレベル</param>
    protected static void PrintDeploymentStatus(DeploymentStatus deploymentStatus, int indentLevel = 0)
    {
        string indent = new(' ', indentLevel * 2);

        Console.WriteLine($"{indent}Id: {deploymentStatus.Id}");
        Console.WriteLine($"{indent}Name: {deploymentStatus.Name}");
        Console.WriteLine($"{indent}Type: {deploymentStatus.Type}");

        Console.WriteLine($"{indent}Properties:");
        Console.WriteLine($"{indent}  ProvisioningState: {deploymentStatus.Properties?.ProvisioningState ?? "(null)"}");
        Console.WriteLine($"{indent}  Timestamp: {deploymentStatus.Properties?.Timestamp?.ToString() ?? "(null)"}");
    }
}
