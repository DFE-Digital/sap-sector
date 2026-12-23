using System.Globalization;
using System.Reflection;
using System.Text.Json;
using CsvHelper;
using SAPSec.Core.Features.Measures;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Repositories.EES;
using Microsoft.Extensions.Logging.Abstractions;
using SAPSec.Data.Dto.KS4.Performance;
using SAPSec.Data.Repositories;
using static FCSCP.Infrastructure.EES.Entities.GeneratedModels.KS4Performance.v2_x.KS4PerformanceEstablishment;

// Spike only. Only the current school Attainment 8 fields are populated.
sealed class Direct(EESClientRepository client, Guid id, string version,
    Dictionary<string, string> schoolIds) : IKs4PerformanceRepository
{
    const string Period = "2025/2026";
    const string Score = Identifiers.AverageAttainment8Score;
    sealed class Mapping
    {
        [EESInputAttribute(Score, Period, Filters.Sex.Total, Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total, Filters.MobilityStatus.Total, Filters.PriorAttainment.Total)]
        public string Total => "Total";

        [EESInputAttribute(Score, Period, Filters.Sex.Boys, Filters.DisadvantagedStatus.Total,
            Filters.FirstLanguage.Total, Filters.MobilityStatus.Total, Filters.PriorAttainment.Total)]
        public string Boys => "Boys";
    }

    public async Task<Ks4PerformanceData?> GetByUrnAsync(string urn) =>
        (await GetByUrnsAsync([urn])).SingleOrDefault();

    public async Task<IReadOnlyCollection<Ks4PerformanceData>> GetByUrnsAsync(IEnumerable<string> urns)
    {
        var requested = urns.Distinct().ToArray();
        var ids = schoolIds.Where(x => requested.Contains(x.Value)).ToDictionary();
        if (requested.Length == 0) return [];
        if (ids.Values.Distinct().Count() != requested.Length) throw new InvalidDataException("Missing school");
        var response = await client.GetDataQuery(id, version, new EESRequestModel
        {
            Indicators = [Score],
            Criteria = new()
            {
                CriteriaAnd = [
                new() { Locations = new() { In = ids.Keys.Select(key => new EESRequestLocation { Id = key, Level = "SCH" }) } },
                new() { TimePeriods = new() { Equal = new() { Code = "AY", Period = Period } } }
            ]
            }
        });
        if (response.Results is null || response.Warnings?.Length > 0 || response.Paging is null)
            throw new InvalidDataException("Invalid EES response");
        var groups = response.Results.ToLookup(row => ids[row.Locations!["SCH"]]);
        string Value(string urn, string field)
        {
            var map = typeof(Mapping).GetProperty(field)!.GetCustomAttribute<EESInputAttribute>()!;
            var row = groups[urn].SingleOrDefault(r => r.TimePeriod!.Period == map.TimePeriod &&
                r.Filters!.Values.ToHashSet().SetEquals(map.Filters));
            return row is null ? "" : row.Values![map.IndicatorId];
        }
        return requested.Select(urn => new Ks4PerformanceData(urn, !groups.Contains(urn) ? null :
            new EstablishmentPerformance
            {
                Id = urn,
                Attainment8_Tot_Est_Current_Num = Value(urn, nameof(Mapping.Total)),
                Attainment8_Boy_Est_Current_Num = Value(urn, nameof(Mapping.Boys))
            }, null, null)).ToArray();
    }

    public static async Task Check(string dir, Guid id, string version, string name)
    {
        const string current = "100457";
        using var file = File.OpenRead("SAPSec.Infrastructure/Data/Files/Generated/SimilarSchoolsSecondaryGroupsEntry.json");
        using var json = JsonDocument.Parse(file);
        var neighbours = json.RootElement.EnumerateArray().Where(g => g.GetProperty("URN").GetString() == current)
            .Select(g => g.GetProperty("NeighbourURN").GetString()!).Distinct().ToArray();
        if (neighbours.Length == 0) throw new InvalidDataException("Empty group");
        string[] urns = [current, .. neighbours];
        using var http = new HttpClient(new HttpClientHandler { AutomaticDecompression = System.Net.DecompressionMethods.All });
        var client = new EESClientRepository(http, NullLogger<EESClientRepository>.Instance);
        http.Timeout = TimeSpan.FromSeconds(60);
        var meta = await client.GetMetadata(id, version);
        var schools = meta.Locations!.Single(l => l.Level!.Code == "SCH").Options!
            .Where(o => urns.Contains(o.URN)).ToDictionary(o => o.Id!, o => o.URN!);
        var repo = new Direct(client, id, version, schools);
        var one = await repo.GetByUrnAsync(current);
        var pair = await repo.GetByUrnsAsync(urns.Take(2));
        var group = await repo.GetByUrnsAsync(urns);
        var expected = new Dictionary<(string, string), string>();
        using var csv = new CsvReader(File.OpenText(Path.Combine(dir, name + ".csv")), CultureInfo.InvariantCulture);
        csv.Read();
        csv.ReadHeader();
        while (csv.Read())
        {
            var urn = csv.GetField("school_urn")!;
            var filter = csv.GetField("breakdown")!;
            if (urns.Contains(urn) && csv.GetField("time_period") == "202526" && filter is "Total" or "Boys")
                expected.Add((urn, filter), csv.GetField("attainment8_average")!);
        }
        if (expected.Count == 0 || one?.EstablishmentPerformance is null || pair.Count != 2 || group.Count != urns.Length ||
            !expected.ContainsKey((current, "Total"))) throw new InvalidDataException("Insufficient coverage");
        foreach (var row in group.Concat(pair).Append(one))
        {
            foreach (var filter in new[] { "Total", "Boys" })
            {
                var actual = filter == "Total" ? row.EstablishmentPerformance?.Attainment8_Tot_Est_Current_Num
                    : row.EstablishmentPerformance?.Attainment8_Boy_Est_Current_Num;
                if (expected.TryGetValue((row.Urn, filter), out var value) ? actual != value : row.EstablishmentPerformance != null)
                    throw new InvalidDataException($"Mismatch {row.Urn} {filter}: {actual} vs {expected.GetValueOrDefault((row.Urn, filter))}");
            }
        }
        var averages = new Dictionary<string, decimal?>();
        foreach (var filter in new[] { "Total", "Boys" })
        {
            var values = group.Where(x => x.Urn != current).Select(x => filter == "Total"
                ? x.EstablishmentPerformance?.Attainment8_Tot_Est_Current_Num
                : x.EstablishmentPerformance?.Attainment8_Boy_Est_Current_Num).ToArray();
            var average = MeasureHelper.Average(values);
            if (average is null || average != MeasureHelper.Average(neighbours.Select(u => expected.GetValueOrDefault((u, filter)))))
                throw new InvalidDataException("Peer average mismatch");
            averages[filter] = average;
        }
        var evidence = JsonSerializer.Serialize(new
        {
            id,
            version,
            current,
            Period,
            Score,
            comparator = neighbours.First(),
            pair = pair.Count,
            group = group.Count,
            locations = schools.Count,
            mapped = schools.Values.Distinct().Count(),
            missing = urns.SelectMany(u => new[] { "Total", "Boys" }.Where(f => !expected.ContainsKey((u, f))).Select(f => new { urn = u, filter = f })),
            averages,
            csvMatches = expected.Count,
            absent = urns.Length * 2 - expected.Count,
            total = one.EstablishmentPerformance.Attainment8_Tot_Est_Current_Num,
            boys = one.EstablishmentPerformance.Attainment8_Boy_Est_Current_Num,
            completedUtc = DateTime.UtcNow
        }, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(evidence);
        File.WriteAllText(Path.Combine(dir, "direct.json"), evidence);
    }
}
