namespace IndonesiaId;

/// <summary>The sex encoded in the day-of-birth field of a NIK.</summary>
public enum Sex
{
    /// <summary>Stored day of month is 01 to 31.</summary>
    Male = 0,

    /// <summary>Stored day of month is 41 to 71 (actual day plus 40).</summary>
    Female = 1,
}
