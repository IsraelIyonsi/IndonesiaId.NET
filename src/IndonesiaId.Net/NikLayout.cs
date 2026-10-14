namespace IndonesiaId;

internal static class NikLayout
{
    internal const int Length = 16;
    internal const int CodeWidth = 2;

    internal const int ProvinceStart = 0;
    internal const int RegencyStart = 2;
    internal const int DistrictStart = 4;
    internal const int DayStart = 6;
    internal const int MonthStart = 8;
    internal const int YearStart = 10;
    internal const int SequenceStart = 12;
    internal const int SequenceWidth = 4;

    internal const int FemaleDayOffset = 40;
    internal const int MaxDayOfMonth = 31;
    internal const int MinDayOfMonth = 1;
    internal const int MonthsPerYear = 12;
    internal const int YearsPerCentury = 100;
    internal const int MinSequence = 1;
}
