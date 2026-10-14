# IndonesiaId.Net

Validate and decode the Indonesian **NIK** (Nomor Induk Kependudukan), the 16-digit number printed on the KTP identity card. Zero dependencies, AOT-compatible, .NET 8.

There was no NIK validator on NuGet. KYC and fintech onboarding flows for Indonesia need one: reject malformed NIKs early, and pull province, date of birth and sex out of the number without calling an external service.

## Install

```
dotnet add package IndonesiaId.Net
```

## Usage

```csharp
using IndonesiaId;

NikNumber.IsValid("3171051203980003");          // true

if (NikNumber.TryParse("3171055203980003", out var info, out var error))
{
    info.ProvinceCode;   // "31"
    info.ProvinceName;   // "DKI Jakarta"
    info.RegencyCode;    // "71"
    info.DistrictCode;   // "05"
    info.Sex;            // Sex.Female
    info.DateOfBirth;    // 1998-03-12 (DateOnly)
    info.TwoDigitYear;   // 98
    info.SequenceNumber; // 3
}

NikNumber.Validate("3171051203980000");         // NikError.InvalidSequence
NikNumber.Parse("not a nik");                   // throws NikException (.Error = InvalidLength)
```

Input must be exactly 16 ASCII digits. Whitespace and separators are not stripped.

## Structure of a NIK

```
PP KK CC DDMMYY SSSS
```

| Digits | Meaning |
|--------|---------|
| 1-2 | Province code (kode provinsi) |
| 3-4 | Regency or city code (kabupaten/kota) |
| 5-6 | District code (kecamatan) |
| 7-12 | Date of birth `DDMMYY` |
| 13-16 | Serial number, starting at `0001` |

### The female +40 rule

For women, **40 is added to the day of birth**. A stored day of `01`-`31` means male; `41`-`71` means female and the real day is `stored - 40`. So a woman born on the 12th is stored as `52`: `3171051203980003` (male) and `3171055203980003` (female) are the same birth date, 12 March 1998. Any other day value (`00`, `32`-`40`, `72`-`99`) is rejected as `InvalidDayCode`.

### No check digit

The NIK has no checksum. Nothing in this package pretends otherwise: validation is structural (length, digits), province code, a real calendar date, and a non-zero serial. A NIK that passes is *well-formed*, not proof that the person exists. Verify identity with Dukcapil or a licensed provider.

### Two-digit year

The year is stored as two digits, so the century is ambiguous. `DateOfBirth` uses the latest year ending in `TwoDigitYear` that does not put the birth date after the reference date (today, UTC, unless you pass one). On 2026-10-14, `98` resolves to 1998 and `26` resolves to 2026 up to that date, 1926 after it. Pass an explicit `DateOnly referenceDate` for deterministic results. Anyone aged 100 or more is therefore resolved one century late; use `TwoDigitYear` if you have other evidence.

### Province-only decode (scope)

The package decodes the **province name** from a built-in table of the **38 provinces** in force since the 2022-2023 Papua split (including Papua Selatan 93, Papua Tengah 94, Papua Pegunungan 95, Papua Barat Daya 96). Regency and district codes are returned as raw two-digit strings. Resolving them to names needs the large Kemendagri administrative-code table and is out of scope. A NIK issued before a province was created can carry an older code (for example a Papua region under `91`); that remains valid.

## Errors

`NikError`: `None`, `InvalidLength`, `NonDigit`, `InvalidProvince`, `InvalidDayCode`, `InvalidDate` (month not 01-12, or day not in that month), `InvalidSequence` (`0000`).

## Sources

- detik.com, worked example `31 71 05 120398 0003` and its female form `520398`: https://news.detik.com/berita/d-8191210/mengenal-struktur-nik-ktp-dan-arti-di-balik-16-digit-kodenya/amp
- Metro TV, worked example `3202080504910003`, structure and +40 rule: https://www.metrotvnews.com/read/NP6CLWPj-bukan-nomor-acak-ini-arti-16-digit-nik-pada-ktp-dan-cara-membacanya
- detik.com Jatim, structure and +40 examples: https://www.detik.com/jatim/berita/d-6949598/arti-16-digit-nik-di-ktp
- NU Online, structure (SIAK serial): https://nu.or.id/nasional/tahukah-anda-arti-16-digit-nomor-ktp-yoXKi
- Business::ID::NIK (Perl), independent decoder, test NIKs and century logic: https://metacpan.org/pod/Business::ID::NIK
- Province codes, per Kepmendagri 300.2.2-2430 of 2025: https://github.com/cahyadsn/wilayah ; new Papua codes 93-96: Permendagri on Papua provinces (UU 14, 15, 16 of 2022) https://www.pajak.com/ekonomi/mendagri-resmikan-tiga-provinsi-baru-di-papua/
- UU 24/2013 (Administrasi Kependudukan), Pasal 1 angka 12, definition of NIK.

## License

MIT
