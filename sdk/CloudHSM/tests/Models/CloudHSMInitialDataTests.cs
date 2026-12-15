using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// CloudHSMInitialDataモデルのテスト
/// </summary>
public class CloudHSMInitialDataTests : ModelTestsBase<CloudHSMInitialData>
{
    protected override ParsableFactory<CloudHSMInitialData> Factory => CloudHSMInitialData.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"Certificate":"dummy-certificate","PartitionID":"partition-id","PartitionName":"partition-name"}""";

    [Fact]
    public async Task Deserialize_SetsAllInitialDataProperties()
    {
        var model = await Parse(SampleJson);

        Assert.Equal("dummy-certificate", model.Certificate);
        Assert.Equal("partition-id", model.PartitionID);
        Assert.Equal("partition-name", model.PartitionName);
    }
}
