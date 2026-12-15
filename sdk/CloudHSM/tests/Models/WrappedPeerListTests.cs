using System.ComponentModel.DataAnnotations;
using Microsoft.Kiota.Abstractions.Serialization;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

/// <summary>
/// WrappedPeerListモデルのテスト
/// </summary>
public class WrappedPeerListTests : ModelTestsBase<WrappedPeerList>
{
    [Fact]
    public void Validation_AcceptsEmptyListAndFalseIsOk()
    {
        var model = new WrappedPeerList { IsOk = false, Peers = new() };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true));
    }

    protected override ParsableFactory<WrappedPeerList> Factory => WrappedPeerList.CreateFromDiscriminatorValue;
    protected override string SampleJson => """{"is_ok":false,"Peers":[{"ID":"peer-1","SecretKey":"dummy-secret","Enabled":false,"Description":"first"},{"ID":"peer-2","Enabled":true}]}""";

    [Fact]
    public async Task Deserialize_SetsPeersAndSuccessFlag()
    {
        var model = await Parse(SampleJson);

        Assert.False(model.IsOk);
        Assert.Collection(model.Peers!,
            peer =>
            {
                Assert.Equal("peer-1", peer.ID);
                Assert.Equal("dummy-secret", peer.SecretKey);
                Assert.False(peer.Enabled);
                Assert.Equal("first", peer.Description);
            },
            peer => { Assert.Equal("peer-2", peer.ID); Assert.True(peer.Enabled); });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public async Task IsOk_RoundTrip_UsesApiKey(bool? value)
    {
        var model = await Parse("{\"is_ok\":" + System.Text.Json.JsonSerializer.Serialize(value) + "}");
        Assert.Equal(typeof(bool?), typeof(WrappedPeerList).GetProperty(nameof(model.IsOk))!.PropertyType);
        Assert.Equal(value, model.IsOk);
        using var json = Serialize(model);
        if (value.HasValue)
            Assert.Equal(value.Value, json.RootElement.GetProperty("is_ok").GetBoolean());
        else
            Assert.False(json.RootElement.TryGetProperty("is_ok", out _));
        Assert.False(json.RootElement.TryGetProperty("IsOk", out _));
        Assert.Equal(value, (await Parse(json.RootElement.GetRawText())).IsOk);
    }

    [Fact]
    public async Task PeerList_RoundTripsFourFieldsIncludingFalse()
    {
        var model = await Parse(SampleJson);
        var peer = model.Peers![0];
        Assert.Equal("peer-1", peer.ID);
        Assert.Equal("dummy-secret", peer.SecretKey);
        Assert.False(peer.Enabled);
        Assert.Equal("first", peer.Description);
        using var json = Serialize(model);
        Assert.False(json.RootElement.GetProperty("Peers")[0].GetProperty("Enabled").GetBoolean());
        var restored = await Parse(json.RootElement.GetRawText());
        Assert.False(restored.Peers![0].Enabled);
    }

    [Fact]
    public async Task EmptyPeers_RoundTrip_PreservesEmptyCollection()
    {
        var model = await Parse("""{"Peers":[]}""");

        Assert.NotNull(model.Peers);
        Assert.Empty(model.Peers);
        using var json = Serialize(model);
        Assert.Equal(0, json.RootElement.GetProperty("Peers").GetArrayLength());
    }
}
