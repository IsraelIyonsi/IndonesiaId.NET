using IndonesiaId;

namespace IndonesiaId.Tests;

public sealed record DocCase(
    string Nik, string ProvinceCode, string ProvinceName, string Regency, string District,
    Sex Sex, DateOnly Dob, int Sequence);

public class NikNumberTests
{
    private static readonly DateOnly Reference = new(2026, 10, 14);

    // Documented worked examples (sources in README):
    //  detik.com  : 3171051203980003 male 12 Mar 1998, and the same person as female 3171055203980003
    //  metrotvnews: 3202080504910003 male 5 Apr 1991, Jawa Barat / Sukabumi / Jampangtengah
    //  Business::ID::NIK POD (Perl): 3273000101010001 male, 3273007101010001 female
    public static TheoryData<DocCase> Documented => new()
    {
        new DocCase("3171051203980003", "31", "DKI Jakarta", "71", "05", Sex.Male, new DateOnly(1998, 3, 12), 3),
        new DocCase("3171055203980003", "31", "DKI Jakarta", "71", "05", Sex.Female, new DateOnly(1998, 3, 12), 3),
        new DocCase("3202080504910003", "32", "Jawa Barat", "02", "08", Sex.Male, new DateOnly(1991, 4, 5), 3),
        new DocCase("3273000101010001", "32", "Jawa Barat", "73", "00", Sex.Male, new DateOnly(2001, 1, 1), 1),
        new DocCase("3273007101010001", "32", "Jawa Barat", "73", "00", Sex.Female, new DateOnly(2001, 1, 31), 1),
    };

    [Theory]
    [MemberData(nameof(Documented))]
    public void Decodes_documented_examples(DocCase c)
    {
        Assert.True(NikNumber.TryParse(c.Nik, Reference, out var info, out var error));
        Assert.Equal(NikError.None, error);
        Assert.NotNull(info);
        Assert.Equal(c.Nik, info.Nik);
        Assert.Equal(c.ProvinceCode, info.ProvinceCode);
        Assert.Equal(c.ProvinceName, info.ProvinceName);
        Assert.Equal(c.Regency, info.RegencyCode);
        Assert.Equal(c.District, info.DistrictCode);
        Assert.Equal(c.Sex, info.Sex);
        Assert.Equal(c.Dob, info.DateOfBirth);
        Assert.Equal(c.Dob.Year % 100, info.TwoDigitYear);
        Assert.Equal(c.Sequence, info.SequenceNumber);
    }

    [Fact]
    public void Female_example_matches_male_example_with_day_plus_40()
    {
        var male = NikNumber.Parse("3171051203980003", Reference);
        var female = NikNumber.Parse("3171055203980003", Reference);
        Assert.Equal(male.DateOfBirth, female.DateOfBirth);
        Assert.Equal(Sex.Male, male.Sex);
        Assert.Equal(Sex.Female, female.Sex);
    }

    // Documented day rule: 2 -> 42, 10 -> 50, 18 -> 58 for females (detik.com, metrotvnews).
    [Theory]
    [InlineData("42", 2, Sex.Female)]
    [InlineData("50", 10, Sex.Female)]
    [InlineData("58", 18, Sex.Female)]
    [InlineData("41", 1, Sex.Female)]
    [InlineData("71", 31, Sex.Female)]
    [InlineData("02", 2, Sex.Male)]
    [InlineData("10", 10, Sex.Male)]
    [InlineData("18", 18, Sex.Male)]
    [InlineData("01", 1, Sex.Male)]
    [InlineData("31", 31, Sex.Male)]
    public void Day_field_maps_to_sex_and_day(string storedDay, int day, Sex sex)
    {
        var info = NikNumber.Parse("317105" + storedDay + "019" + "00001", Reference);
        Assert.Equal(sex, info.Sex);
        Assert.Equal(day, info.DateOfBirth.Day);
    }

    public static TheoryData<string, NikError> Invalid => new()
    {
        { "317105120398000", NikError.InvalidLength },
        { "31710512039800031", NikError.InvalidLength },
        { "", NikError.InvalidLength },
        { "317105120398000A", NikError.NonDigit },
        { "3171051203980 03", NikError.NonDigit },
        { " 171051203980003", NikError.NonDigit },
        { "31710512039800" + (char)0x0663 + (char)0x0663, NikError.NonDigit },
        { "9971051203980003", NikError.InvalidProvince },
        { "0071051203980003", NikError.InvalidProvince },
        { "3071051203980003", NikError.InvalidProvince },
        { "9771051203980003", NikError.InvalidProvince },
        { "3171051313980003", NikError.InvalidDate },
        { "3171051200980003", NikError.InvalidDate },
        { "3171053002980003", NikError.InvalidDate },
        { "3171053104980003", NikError.InvalidDate },
        { "3171052902990003", NikError.InvalidDate },
        { "3171057002980003", NikError.InvalidDate },
        { "3171050003980003", NikError.InvalidDayCode },
        { "3171053203980003", NikError.InvalidDayCode },
        { "3171054003980003", NikError.InvalidDayCode },
        { "3171057203980003", NikError.InvalidDayCode },
        { "3171059903980003", NikError.InvalidDayCode },
        { "3171051203980000", NikError.InvalidSequence },
    };

    [Theory]
    [MemberData(nameof(Invalid))]
    public void Rejects_invalid_with_distinct_reason(string nik, NikError expected)
    {
        Assert.False(NikNumber.TryParse(nik, Reference, out var info, out var error));
        Assert.Null(info);
        Assert.Equal(expected, error);
    }

    [Fact]
    public void Null_is_invalid_length()
    {
        Assert.False(NikNumber.IsValid(null));
        Assert.Equal(NikError.InvalidLength, NikNumber.Validate(null));
        Assert.False(NikNumber.TryParse(null, out var info));
        Assert.Null(info);
    }

    [Fact]
    public void IsValid_and_Validate_agree_on_valid_input()
    {
        Assert.True(NikNumber.IsValid("3202080504910003"));
        Assert.Equal(NikError.None, NikNumber.Validate("3202080504910003"));
        Assert.True(NikNumber.TryParse("3202080504910003", out var info));
        Assert.Equal(1991, info.DateOfBirth.Year);
    }

    [Theory]
    [InlineData("3171051203980003", NikError.None)]
    [InlineData("3171051203980000", NikError.InvalidSequence)]
    public void TryParse_with_error_overload_reports_error(string nik, NikError expected)
    {
        Assert.Equal(expected == NikError.None, NikNumber.TryParse(nik, out _, out var error));
        Assert.Equal(expected, error);
    }

    [Theory]
    [InlineData("3171051203980000", NikError.InvalidSequence)]
    [InlineData("3171051313980003", NikError.InvalidDate)]
    [InlineData("short", NikError.InvalidLength)]
    public void Parse_throws_with_error(string nik, NikError expected)
    {
        var ex = Assert.Throws<NikException>(() => NikNumber.Parse(nik));
        Assert.Equal(expected, ex.Error);
        Assert.Contains(expected.ToString(), ex.Message, StringComparison.Ordinal);
        Assert.IsAssignableFrom<FormatException>(ex);
    }

    [Theory]
    [InlineData("0001")]
    [InlineData("0003")]
    [InlineData("9999")]
    public void Accepts_sequence_range(string sequence)
    {
        var info = NikNumber.Parse("317105120398" + sequence, Reference);
        Assert.Equal(int.Parse(sequence, System.Globalization.CultureInfo.InvariantCulture), info.SequenceNumber);
    }

    // Century resolution against reference 2026-10-14: latest year not after the reference date.
    [Theory]
    [InlineData("120398", 1998, 3, 12)]
    [InlineData("050491", 1991, 4, 5)]
    [InlineData("010101", 2001, 1, 1)]
    [InlineData("121026", 2026, 10, 12)]
    [InlineData("141026", 2026, 10, 14)]
    [InlineData("151026", 1926, 10, 15)]
    [InlineData("201226", 1926, 12, 20)]
    [InlineData("010100", 2000, 1, 1)]
    [InlineData("010127", 1927, 1, 1)]
    [InlineData("010199", 1999, 1, 1)]
    public void Resolves_century_against_reference(string ddmmyy, int year, int month, int day)
    {
        var info = NikNumber.Parse("317105" + ddmmyy + "0001", Reference);
        Assert.Equal(new DateOnly(year, month, day), info.DateOfBirth);
    }

    [Theory]
    [InlineData("290200", true, 2000)]
    [InlineData("290204", true, 2004)]
    [InlineData("290201", false, 0)]
    [InlineData("290299", false, 0)]
    [InlineData("290296", true, 1996)]
    public void Leap_day_is_checked_in_resolved_year(string ddmmyy, bool valid, int year)
    {
        var ok = NikNumber.TryParse("317105" + ddmmyy + "0001", Reference, out var info, out _);
        Assert.Equal(valid, ok);
        if (valid)
        {
            Assert.Equal(year, info!.DateOfBirth.Year);
        }
    }

    [Fact]
    public void Default_reference_is_today()
    {
        var info = NikNumber.Parse("3171051203980003");
        Assert.Equal(new DateOnly(1998, 3, 12), info.DateOfBirth);
    }

    [Fact]
    public void Info_has_value_equality()
    {
        Assert.Equal(NikNumber.Parse("3171051203980003", Reference), NikNumber.Parse("3171051203980003", Reference));
    }
}
