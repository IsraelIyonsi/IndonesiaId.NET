namespace IndonesiaId;

/// <summary>The reason a NIK failed validation.</summary>
public enum NikError
{
    /// <summary>The NIK is valid.</summary>
    None = 0,

    /// <summary>The input is null or is not exactly 16 characters long.</summary>
    InvalidLength = 1,

    /// <summary>The input contains a character that is not an ASCII digit 0-9.</summary>
    NonDigit = 2,

    /// <summary>The first two digits are not a known province code.</summary>
    InvalidProvince = 3,

    /// <summary>The stored day field is neither a male value (01-31) nor a female value (41-71).</summary>
    InvalidDayCode = 4,

    /// <summary>The month is not 01-12, or the day does not exist in that month and year.</summary>
    InvalidDate = 5,

    /// <summary>The serial number is 0000; serials start at 0001.</summary>
    InvalidSequence = 6,
}
