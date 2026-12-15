using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// LocalRouterモデルのテスト
/// </summary>
public class LocalRouterTests : ModelTestsBase<LocalRouter>
{
    protected override ParsableFactory<LocalRouter> Factory => LocalRouter.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"ResourceID":"router-id","SecretKey":"dummy-secret"}""";

    [Fact]
    public async Task Deserialize_SetsAllRouterProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("router-id", model.ResourceID);
        Assert.Equal("dummy-secret", model.SecretKey);
    }
}
