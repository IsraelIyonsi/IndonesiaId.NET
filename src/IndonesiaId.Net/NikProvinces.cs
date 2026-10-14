using System.Collections.ObjectModel;

namespace IndonesiaId;

/// <summary>The Indonesian province code table used in digits 1-2 of a NIK.</summary>
public static class NikProvinces
{
    private static readonly Dictionary<string, string> Table = new(StringComparer.Ordinal)
    {
        ["11"] = "Aceh",
        ["12"] = "Sumatera Utara",
        ["13"] = "Sumatera Barat",
        ["14"] = "Riau",
        ["15"] = "Jambi",
        ["16"] = "Sumatera Selatan",
        ["17"] = "Bengkulu",
        ["18"] = "Lampung",
        ["19"] = "Kepulauan Bangka Belitung",
        ["21"] = "Kepulauan Riau",
        ["31"] = "DKI Jakarta",
        ["32"] = "Jawa Barat",
        ["33"] = "Jawa Tengah",
        ["34"] = "DI Yogyakarta",
        ["35"] = "Jawa Timur",
        ["36"] = "Banten",
        ["51"] = "Bali",
        ["52"] = "Nusa Tenggara Barat",
        ["53"] = "Nusa Tenggara Timur",
        ["61"] = "Kalimantan Barat",
        ["62"] = "Kalimantan Tengah",
        ["63"] = "Kalimantan Selatan",
        ["64"] = "Kalimantan Timur",
        ["65"] = "Kalimantan Utara",
        ["71"] = "Sulawesi Utara",
        ["72"] = "Sulawesi Tengah",
        ["73"] = "Sulawesi Selatan",
        ["74"] = "Sulawesi Tenggara",
        ["75"] = "Gorontalo",
        ["76"] = "Sulawesi Barat",
        ["81"] = "Maluku",
        ["82"] = "Maluku Utara",
        ["91"] = "Papua",
        ["92"] = "Papua Barat",
        ["93"] = "Papua Selatan",
        ["94"] = "Papua Tengah",
        ["95"] = "Papua Pegunungan",
        ["96"] = "Papua Barat Daya",
    };

    /// <summary>Gets the number of provinces in the table (38).</summary>
    public static int Count => Table.Count;

    /// <summary>Gets every province code and name.</summary>
    public static IReadOnlyDictionary<string, string> All { get; } = new ReadOnlyDictionary<string, string>(Table);

    /// <summary>Looks up a province name by its two-digit code.</summary>
    /// <param name="code">The two-digit province code, for example "31".</param>
    /// <param name="name">The province name when found.</param>
    /// <returns><see langword="true"/> if the code is a known province code.</returns>
    public static bool TryGetName(string? code, out string name)
    {
        if (code is not null && Table.TryGetValue(code, out var found))
        {
            name = found;
            return true;
        }

        name = string.Empty;
        return false;
    }
}
