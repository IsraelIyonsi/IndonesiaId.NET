using IndonesiaId;

namespace ExternalConsumer.SmokeTests;

public class ConsumerSmoke
{
    [Fact]
    public void Public_api_is_reachable_from_an_external_namespace()
    {
        Assert.True(NikNumber.IsValid("3171051203980003"));
        Assert.False(NikNumber.IsValid("3171051203980000"));
        Assert.True(NikNumber.TryParse("3171055203980003", out var info));
        Assert.Equal(Sex.Female, info.Sex);
        Assert.Equal("DKI Jakarta", info.ProvinceName);
        Assert.Equal(NikError.InvalidSequence, NikNumber.Validate("3171051203980000"));
    }
}
