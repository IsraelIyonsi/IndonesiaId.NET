using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace IndonesiaId;

/// <summary>
/// Validates and decodes the Indonesian NIK (Nomor Induk Kependudukan), the 16-digit KTP number.
/// The NIK has no check digit; validation is structural plus province, date and serial checks.
/// </summary>
public static class NikNumber
{
    /// <summary>Returns whether the input is a structurally valid NIK.</summary>
    /// <param name="nik">The 16-digit NIK, digits only, no separators or whitespace.</param>
    /// <returns><see langword="true"/> if valid.</returns>
    public static bool IsValid(string? nik) => Validate(nik) == NikError.None;

    /// <summary>Validates a NIK and reports the first failure found.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <returns><see cref="NikError.None"/> when valid; otherwise the reason.</returns>
    public static NikError Validate(string? nik) => Decode(nik, Today(), out _);

    /// <summary>Tries to decode a NIK using the current UTC date to resolve the century.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <param name="info">The decoded fields when valid.</param>
    /// <returns><see langword="true"/> if valid.</returns>
    public static bool TryParse(string? nik, [NotNullWhen(true)] out NikInfo? info) =>
        Decode(nik, Today(), out info) == NikError.None;

    /// <summary>Tries to decode a NIK using the current UTC date to resolve the century.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <param name="info">The decoded fields when valid.</param>
    /// <param name="error">The failure reason, or <see cref="NikError.None"/>.</param>
    /// <returns><see langword="true"/> if valid.</returns>
    public static bool TryParse(string? nik, [NotNullWhen(true)] out NikInfo? info, out NikError error)
    {
        error = Decode(nik, Today(), out info);
        return error == NikError.None;
    }

    /// <summary>Tries to decode a NIK, resolving the century against an explicit reference date.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <param name="referenceDate">The date treated as today when resolving the two-digit year.</param>
    /// <param name="info">The decoded fields when valid.</param>
    /// <param name="error">The failure reason, or <see cref="NikError.None"/>.</param>
    /// <returns><see langword="true"/> if valid.</returns>
    public static bool TryParse(
        string? nik,
        DateOnly referenceDate,
        [NotNullWhen(true)] out NikInfo? info,
        out NikError error)
    {
        error = Decode(nik, referenceDate, out info);
        return error == NikError.None;
    }

    /// <summary>Decodes a NIK, throwing if it is invalid.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <returns>The decoded fields.</returns>
    /// <exception cref="NikException">The NIK is invalid.</exception>
    public static NikInfo Parse(string? nik) => Parse(nik, Today());

    /// <summary>Decodes a NIK against an explicit reference date, throwing if it is invalid.</summary>
    /// <param name="nik">The 16-digit NIK.</param>
    /// <param name="referenceDate">The date treated as today when resolving the two-digit year.</param>
    /// <returns>The decoded fields.</returns>
    /// <exception cref="NikException">The NIK is invalid.</exception>
    public static NikInfo Parse(string? nik, DateOnly referenceDate)
    {
        var error = Decode(nik, referenceDate, out var info);
        return error == NikError.None ? info! : throw new NikException(error);
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);

    private static NikError Decode(string? nik, DateOnly reference, out NikInfo? info)
    {
        info = null;
        if (nik is null || nik.Length != NikLayout.Length)
        {
            return NikError.InvalidLength;
        }

        foreach (var c in nik)
        {
            if (!char.IsAsciiDigit(c))
            {
                return NikError.NonDigit;
            }
        }

        var provinceCode = nik.Substring(NikLayout.ProvinceStart, NikLayout.CodeWidth);
        if (!NikProvinces.TryGetName(provinceCode, out var provinceName))
        {
            return NikError.InvalidProvince;
        }

        var storedDay = Field(nik, NikLayout.DayStart, NikLayout.CodeWidth);
        var month = Field(nik, NikLayout.MonthStart, NikLayout.CodeWidth);
        var twoDigitYear = Field(nik, NikLayout.YearStart, NikLayout.CodeWidth);
        var sequence = Field(nik, NikLayout.SequenceStart, NikLayout.SequenceWidth);

        Sex sex;
        int day;
        if (storedDay is >= NikLayout.MinDayOfMonth and <= NikLayout.MaxDayOfMonth)
        {
            sex = Sex.Male;
            day = storedDay;
        }
        else if (storedDay > NikLayout.FemaleDayOffset
            && storedDay <= NikLayout.FemaleDayOffset + NikLayout.MaxDayOfMonth)
        {
            sex = Sex.Female;
            day = storedDay - NikLayout.FemaleDayOffset;
        }
        else
        {
            return NikError.InvalidDayCode;
        }

        if (month is < 1 or > NikLayout.MonthsPerYear)
        {
            return NikError.InvalidDate;
        }

        var year = ResolveYear(twoDigitYear, month, day, reference);
        if (day > DateTime.DaysInMonth(year, month))
        {
            return NikError.InvalidDate;
        }

        if (sequence < NikLayout.MinSequence)
        {
            return NikError.InvalidSequence;
        }

        info = new NikInfo
        {
            Nik = nik,
            ProvinceCode = provinceCode,
            ProvinceName = provinceName,
            RegencyCode = nik.Substring(NikLayout.RegencyStart, NikLayout.CodeWidth),
            DistrictCode = nik.Substring(NikLayout.DistrictStart, NikLayout.CodeWidth),
            Sex = sex,
            TwoDigitYear = twoDigitYear,
            DateOfBirth = new DateOnly(year, month, day),
            SequenceNumber = sequence,
        };
        return NikError.None;
    }

    private static int ResolveYear(int twoDigitYear, int month, int day, DateOnly reference)
    {
        var year = (reference.Year / NikLayout.YearsPerCentury * NikLayout.YearsPerCentury) + twoDigitYear;
        var isAfterReference = (year, month, day).CompareTo((reference.Year, reference.Month, reference.Day)) > 0;
        return isAfterReference ? year - NikLayout.YearsPerCentury : year;
    }

    private static int Field(string nik, int start, int width) =>
        int.Parse(nik.AsSpan(start, width), NumberStyles.None, CultureInfo.InvariantCulture);
}
