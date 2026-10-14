using IndonesiaId;

namespace IndonesiaId.Tests;

public class ProvinceTests
{
    // Kepmendagri 300.2.2-2430 of 2025 province set (38 provinces, post-2022 Papua split).
    public static TheoryData<string, string> Expected => new()
    {
        { "11", "Aceh" }, { "12", "Sumatera Utara" }, { "13", "Sumatera Barat" }, { "14", "Riau" },
        { "15", "Jambi" }, { "16", "Sumatera Selatan" }, { "17", "Bengkulu" }, { "18", "Lampung" },
        { "19", "Kepulauan Bangka Belitung" }, { "21", "Kepulauan Riau" }, { "31", "DKI Jakarta" },
        { "32", "Jawa Barat" }, { "33", "Jawa Tengah" }, { "34", "DI Yogyakarta" }, { "35", "Jawa Timur" },
        { "36", "Banten" }, { "51", "Bali" }, { "52", "Nusa Tenggara Barat" }, { "53", "Nusa Tenggara Timur" },
        { "61", "Kalimantan Barat" }, { "62", "Kalimantan Tengah" }, { "63", "Kalimantan Selatan" },
        { "64", "Kalimantan Timur" }, { "65", "Kalimantan Utara" }, { "71", "Sulawesi Utara" },
        { "72", "Sulawesi Tengah" }, { "73", "Sulawesi Selatan" }, { "74", "Sulawesi Tenggara" },
        { "75", "Gorontalo" }, { "76", "Sulawesi Barat" }, { "81", "Maluku" }, { "82", "Maluku Utara" },
        { "91", "Papua" }, { "92", "Papua Barat" }, { "93", "Papua Selatan" }, { "94", "Papua Tengah" },
        { "95", "Papua Pegunungan" }, { "96", "Papua Barat Daya" },
    };

    [Theory]
    [MemberData(nameof(Expected))]
    public void Resolves_every_province(string code, string name)
    {
        Assert.True(NikProvinces.TryGetName(code, out var found));
        Assert.Equal(name, found);

        var info = NikNumber.Parse(code + "7105120398" + "0001", new DateOnly(2026, 10, 14));
        Assert.Equal(name, info.ProvinceName);
    }

    [Fact]
    public void Table_has_38_provinces()
    {
        Assert.Equal(38, NikProvinces.Count);
        Assert.Equal(38, NikProvinces.All.Count);
    }

    [Theory]
    [InlineData("00")]
    [InlineData("10")]
    [InlineData("20")]
    [InlineData("30")]
    [InlineData("37")]
    [InlineData("41")]
    [InlineData("97")]
    [InlineData("99")]
    [InlineData("3")]
    [InlineData("")]
    [InlineData(null)]
    public void Unknown_codes_are_not_found(string? code)
    {
        Assert.False(NikProvinces.TryGetName(code, out var name));
        Assert.Equal(string.Empty, name);
    }
}
