using SAPSec.Core.Collections;
using SAPSec.Core.Filtering;
using SAPSec.Core.Text;
using System.Reflection;
using SAPSec.Data.Dto.KS2.Performance;
using SAPSec.Data.Repositories;
using static SAPSec.Core.Features.Measures.Measures.Primary;

namespace SAPSec.Core.Features.Measures.Primary;

/// <summary>
/// KS2 progress scores in reading, writing and maths, filtered by subject (default reading) and
/// pupil characteristic (default all pupils). Scores can be positive or negative; England is always around 0.
/// </summary>
internal static class Ks2ProgressScores
{
    // Same latest year as the other KS2 measures (2025 to 2026).
    private const int Year = 2025;

    public static Measure ForSchool(
        SchoolMeasureData<Ks2PerformanceData> currentSchool,
        IEnumerable<SchoolMeasureData<Ks2PerformanceData>> similarSchools,
        CaseInsensitiveDictionary<string> filters)
    {
        var (availableFilters, fieldSelector) = ResolveFilters(filters);

        return Measure.ForSchool(
            Ks2Progress.Key,
            Ks2Progress.Name,
            Year,
            MeasureDataType.ProgressScore,
            availableFilters,
            currentSchool,
            similarSchools,
            fieldSelector);
    }

    public static Measure ForSchoolComparison(
        SchoolMeasureData<Ks2PerformanceData> currentSchool,
        SchoolMeasureData<Ks2PerformanceData> similarSchool,
        CaseInsensitiveDictionary<string> filters)
    {
        var (availableFilters, fieldSelector) = ResolveFilters(filters);

        return Measure.ForSchoolComparison(
            Ks2Progress.Key,
            Ks2Progress.Name,
            Year,
            MeasureDataType.ProgressScore,
            availableFilters,
            currentSchool,
            similarSchool,
            fieldSelector);
    }

    /// <summary>
    /// The 'Number of pupils' figures for a school and the selected subject: eligible pupils (the same for
    /// every subject) and the proportion of pupils included in that subject's progress measure.
    /// Only 'all pupils' figures for now; the pupil characteristic filter is a separate ticket.
    /// </summary>
    public static SchoolPupilNumbers PupilNumbers(string urn, Ks2PerformanceData? data, CaseInsensitiveDictionary<string> filters)
    {
        var school = data?.EstablishmentPerformance;
        var subject = SelectedSubject(filters);
        var characteristic = SelectedCharacteristic(filters);
        var eligible = ProgressFields.EligiblePupils(characteristic);

        // The proportion of pupils included is only published for all pupils, so any other characteristic
        // shows 'No available data'.
        var included = !characteristic.EqualsCaseInsensitive(Ks2Progress.Filters.PupilCharacteristic.Values.AllPupils)
            ? (null, null, null)
            : subject switch
            {
                _ when subject.EqualsCaseInsensitive(Ks2Progress.Filters.Subject.Values.Writing) => (
                    school?.WritingIncluded_Tot_Cohort_Est_Previous2_Num,
                    school?.WritingIncluded_Tot_Cohort_Est_Previous_Num,
                    school?.WritingIncluded_Tot_Cohort_Est_Current_Num),
                _ when subject.EqualsCaseInsensitive(Ks2Progress.Filters.Subject.Values.Maths) => (
                    school?.MathsIncluded_Tot_Cohort_Est_Previous2_Num,
                    school?.MathsIncluded_Tot_Cohort_Est_Previous_Num,
                    school?.MathsIncluded_Tot_Cohort_Est_Current_Num),
                _ => (
                    school?.ReadingIncluded_Tot_Cohort_Est_Previous2_Num,
                    school?.ReadingIncluded_Tot_Cohort_Est_Previous_Num,
                    school?.ReadingIncluded_Tot_Cohort_Est_Current_Num)
            };

        return new SchoolPupilNumbers(
            urn,
            new PupilNumbersYears<int>(
                ParseCount(eligible.Previous2(school)),
                ParseCount(eligible.Previous(school)),
                ParseCount(eligible.Current(school))),
            new PupilNumbersYears<decimal>(
                MeasureHelper.ParseNullableDecimal(included.Item1),
                MeasureHelper.ParseNullableDecimal(included.Item2),
                MeasureHelper.ParseNullableDecimal(included.Item3)));
    }

    private static string SelectedSubject(CaseInsensitiveDictionary<string> filters) =>
        filters.ContainsKey(Ks2Progress.Filters.Subject.Key)
        && Ks2Progress.Filters.Subject.Values.AllValues.Any(v => v.Value.EqualsCaseInsensitive(filters[Ks2Progress.Filters.Subject.Key]))
            ? filters[Ks2Progress.Filters.Subject.Key]
            : Ks2Progress.Filters.Subject.Values.Reading;

    private static int? ParseCount(string? value)
    {
        var parsed = MeasureHelper.ParseNullableDecimal(value);
        return parsed.HasValue ? (int)Math.Round(parsed.Value, MidpointRounding.AwayFromZero) : null;
    }

    private static string SelectedCharacteristic(CaseInsensitiveDictionary<string> filters) =>
        filters.ContainsKey(Ks2Progress.Filters.PupilCharacteristic.Key)
        && Ks2Progress.Filters.PupilCharacteristic.Values.AllValues.Any(v => v.Value.EqualsCaseInsensitive(filters[Ks2Progress.Filters.PupilCharacteristic.Key]))
            ? filters[Ks2Progress.Filters.PupilCharacteristic.Key]
            : Ks2Progress.Filters.PupilCharacteristic.Values.AllPupils;

    private static (IEnumerable<MeasureAvailableFilter> AvailableFilters, MeasureFieldSelector<Ks2PerformanceData> FieldSelector) ResolveFilters(
        CaseInsensitiveDictionary<string> filters)
    {
        var subject = SelectedSubject(filters);
        var characteristic = SelectedCharacteristic(filters);

        IEnumerable<MeasureAvailableFilter> availableFilters = [
            new MeasureAvailableFilter(
                Ks2Progress.Filters.Subject.Key,
                Ks2Progress.Filters.Subject.Name,
                Ks2Progress.Filters.Subject.Values.AllValues.Select(f =>
                    new FilterOption(f.Value, f.Name, f.Value.EqualsCaseInsensitive(subject)))
                .ToList()),
            new MeasureAvailableFilter(
                Ks2Progress.Filters.PupilCharacteristic.Key,
                Ks2Progress.Filters.PupilCharacteristic.Name,
                Ks2Progress.Filters.PupilCharacteristic.Values.AllValues.Select(f =>
                    new FilterOption(f.Value, f.Name, f.Value.EqualsCaseInsensitive(characteristic)))
                .ToList())
        ];

        return (availableFilters, ProgressFields.For(subject, characteristic));
    }

    /// <summary>
    /// The progress score fields for a subject and pupil characteristic. They all follow the pattern
    /// {Subject}Progress_{Characteristic}_Cohort_{Est|LA|Eng}_{Current|Previous|Previous2}_Num, so they are
    /// looked up by name once, rather than written out for every subject and characteristic (270 fields).
    /// A missing field fails here at startup instead of quietly showing 'No available data'.
    /// </summary>
    internal static class ProgressFields
    {
        private static readonly Dictionary<string, string> SubjectNames = new(StringComparer.OrdinalIgnoreCase)
        {
            [Ks2Progress.Filters.Subject.Values.Reading] = "Reading",
            [Ks2Progress.Filters.Subject.Values.Writing] = "Writing",
            [Ks2Progress.Filters.Subject.Values.Maths] = "Maths",
        };

        private static readonly Dictionary<string, string> CharacteristicCodes = new(StringComparer.OrdinalIgnoreCase)
        {
            [Ks2Progress.Filters.PupilCharacteristic.Values.AllPupils] = "Tot",
            [Ks2Progress.Filters.PupilCharacteristic.Values.Boys] = "Boy",
            [Ks2Progress.Filters.PupilCharacteristic.Values.Girls] = "Grl",
            [Ks2Progress.Filters.PupilCharacteristic.Values.Disadvantaged] = "Dis",
            [Ks2Progress.Filters.PupilCharacteristic.Values.NonDisadvantaged] = "NDi",
            [Ks2Progress.Filters.PupilCharacteristic.Values.Eal] = "EAL",
            [Ks2Progress.Filters.PupilCharacteristic.Values.NonMobile] = "NMo",
            [Ks2Progress.Filters.PupilCharacteristic.Values.HighPriorAttainment] = "HPA",
            [Ks2Progress.Filters.PupilCharacteristic.Values.MediumPriorAttainment] = "MPA",
            [Ks2Progress.Filters.PupilCharacteristic.Values.LowPriorAttainment] = "LPA",
        };

        private static readonly Dictionary<(string Subject, string Characteristic), MeasureFieldSelector<Ks2PerformanceData>> Selectors =
            SubjectNames.Keys
                .SelectMany(subject => CharacteristicCodes.Keys.Select(characteristic => (subject, characteristic)))
                .ToDictionary(x => x, x => Build(x.subject, x.characteristic));

        private static readonly Dictionary<string, (Func<EstablishmentPerformance?, string?> Current, Func<EstablishmentPerformance?, string?> Previous, Func<EstablishmentPerformance?, string?> Previous2)> EligiblePupilsFields =
            CharacteristicCodes.ToDictionary(
                x => x.Key,
                x => Years<EstablishmentPerformance>($"EligiblePupils_{x.Value}_Cohort_Est"),
                StringComparer.OrdinalIgnoreCase);

        public static MeasureFieldSelector<Ks2PerformanceData> For(string subject, string characteristic) =>
            Selectors[(subject.ToLowerInvariant(), characteristic.ToLowerInvariant())];

        /// <summary>The school's eligible pupils for a pupil characteristic (the same for every subject).</summary>
        public static (Func<EstablishmentPerformance?, string?> Current, Func<EstablishmentPerformance?, string?> Previous, Func<EstablishmentPerformance?, string?> Previous2) EligiblePupils(string characteristic) =>
            EligiblePupilsFields[characteristic];

        private static MeasureFieldSelector<Ks2PerformanceData> Build(string subject, string characteristic)
        {
            var prefix = $"{SubjectNames[subject]}Progress_{CharacteristicCodes[characteristic]}_Cohort";

            var school = Years<EstablishmentPerformance>($"{prefix}_Est");

            // Mobility only applies to schools, so there are no non-mobile figures for local authorities or England.
            if (characteristic.EqualsCaseInsensitive(Ks2Progress.Filters.PupilCharacteristic.Values.NonMobile))
            {
                Func<Ks2PerformanceData?, string?> none = _ => null;
                return new(
                    x => school.Current(x?.EstablishmentPerformance),
                    x => school.Previous(x?.EstablishmentPerformance),
                    x => school.Previous2(x?.EstablishmentPerformance),
                    none, none, none,
                    none, none, none);
            }

            var la = Years<LAPerformance>($"{prefix}_LA");
            var england = Years<EnglandPerformance>($"{prefix}_Eng");

            return new(
                x => school.Current(x?.EstablishmentPerformance),
                x => school.Previous(x?.EstablishmentPerformance),
                x => school.Previous2(x?.EstablishmentPerformance),
                x => la.Current(x?.LocalAuthorityPerformance),
                x => la.Previous(x?.LocalAuthorityPerformance),
                x => la.Previous2(x?.LocalAuthorityPerformance),
                x => england.Current(x?.EnglandPerformance),
                x => england.Previous(x?.EnglandPerformance),
                x => england.Previous2(x?.EnglandPerformance));
        }

        private static (Func<T?, string?> Current, Func<T?, string?> Previous, Func<T?, string?> Previous2) Years<T>(string prefix)
            where T : class =>
            (Field<T>($"{prefix}_Current_Num"), Field<T>($"{prefix}_Previous_Num"), Field<T>($"{prefix}_Previous2_Num"));

        private static Func<T?, string?> Field<T>(string name) where T : class
        {
            var property = typeof(T).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
                ?? throw new InvalidOperationException($"{typeof(T).Name} has no field '{name}'.");
            var getter = property.GetGetMethod()!.CreateDelegate<Func<T, string?>>();

            return x => x is null ? null : getter(x);
        }
    }
}
