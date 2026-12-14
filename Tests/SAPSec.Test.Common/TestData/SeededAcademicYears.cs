namespace SAPSec.Test.Common.TestData;

/// <summary>
/// The academic years that the seeded test data represents.
/// </summary>
/// <remarks>
/// Test data (builders and the committed JSON files) stores each value in a
/// Current, Previous or Previous2 slot. These ranges say which academic year each
/// slot is, so tests take their year labels from here instead of hardcoding them.
/// When a new year of data is rolled forward, change the latest year here.
/// </remarks>
public static class SeededAcademicYears
{
    public static readonly AcademicYearRange Ks2 = new(2025);
    public static readonly AcademicYearRange Ks4 = new(2025);
    public static readonly AcademicYearRange Ks4Destinations = new(2023);
    public static readonly AcademicYearRange Attendance = new(2024);
}

/// <summary>
/// Three academic years ending in <see cref="LatestYear"/>, where a year is
/// identified by the calendar year it starts in (2025 is "2025 to 2026").
/// </summary>
public sealed record AcademicYearRange(int LatestYear)
{
    public string Current => Label(LatestYear);
    public string Previous => Label(LatestYear - 1);
    public string Previous2 => Label(LatestYear - 2);

    /// <summary>The three year labels, oldest first, as the year-by-year views show them.</summary>
    public IReadOnlyList<string> YearByYear => [Previous2, Previous, Current];

    public static string Label(int year) => $"{year} to {year + 1}";
}
