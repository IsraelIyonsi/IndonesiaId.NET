namespace IndonesiaId;

/// <summary>The fields decoded from a valid NIK.</summary>
public sealed record NikInfo
{
    /// <summary>Gets the original 16-digit NIK.</summary>
    public required string Nik { get; init; }

    /// <summary>Gets the two-digit province code (digits 1-2).</summary>
    public required string ProvinceCode { get; init; }

    /// <summary>Gets the province name for <see cref="ProvinceCode"/>.</summary>
    public required string ProvinceName { get; init; }

    /// <summary>Gets the two-digit regency or city code (digits 3-4), unresolved to a name.</summary>
    public required string RegencyCode { get; init; }

    /// <summary>Gets the two-digit district code (digits 5-6), unresolved to a name.</summary>
    public required string DistrictCode { get; init; }

    /// <summary>Gets the sex, derived from the +40 day offset.</summary>
    public required Sex Sex { get; init; }

    /// <summary>Gets the two-digit year exactly as stored (digits 11-12), 0 to 99.</summary>
    public required int TwoDigitYear { get; init; }

    /// <summary>
    /// Gets the date of birth with the century resolved against the reference date: the latest
    /// year ending in <see cref="TwoDigitYear"/> that does not put the birth date after the reference date.
    /// </summary>
    public required DateOnly DateOfBirth { get; init; }

    /// <summary>Gets the serial number (digits 13-16), 1 to 9999.</summary>
    public required int SequenceNumber { get; init; }
}
