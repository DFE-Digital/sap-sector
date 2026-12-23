using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FCSCP.Infrastructure.EES.Entities.EES;
using FCSCP.Infrastructure.EES.Repositories.EES;
using Microsoft.Extensions.Logging.Abstractions;
using SAPData;

var dir = Path.GetFullPath(args.Last());
Directory.CreateDirectory(dir);
var clean = Directory.CreateDirectory(Path.Combine(dir, "clean")).FullName;
var source = JsonNode.Parse(File.ReadAllText("SAPData/raw_sources.json"))!.AsArray()
    .Single(x => x!["Subtype"]?.ToString() == "Performance_2" && x["SourceOrg"]?.ToString() == "EES")!;
var id = Guid.Parse(source["DataSetId"]!.ToString());
const string version = "2.0.2";
const int size = 5000;
var key = $"{source["Type"]}_{source["Subtype"]}_{source["Year"]}".ToLowerInvariant();
var name = $"{key}_v{version}";
if (args.First() == "direct") { await Direct.Check(dir, id, version, name); return; }
var audit = new PageAudit(size);
using var http = new HttpClient(audit);
var client = new EESClientRepository(http, NullLogger<EESClientRepository>.Instance);
http.Timeout = TimeSpan.FromSeconds(60);
var result = await client.GetDataQuery(id, version, new EESRequestModel { PageSize = size });
var rows = result.Results ?? throw new InvalidDataException("Missing results");
if (result.Warnings?.Length > 0 || rows.Length != audit.Total || audit.Pages.Count < 2)
    throw new InvalidDataException("Incomplete or warned query");
var keys = new HashSet<string>();
foreach (var row in rows)
{
    var keyJson = JsonSerializer.Serialize(new
    {
        row.TimePeriod,
        row.GeographicLevel,
        Locations = row.Locations!.OrderBy(x => x.Key),
        Filters = row.Filters!.OrderBy(x => x.Key)
    });
    if (!keys.Add(keyJson)) throw new InvalidDataException("Duplicate business key");
}
using (var csv = File.Create(Path.Combine(dir, name + ".csv")))
using (var input = await http.GetStreamAsync($"/statistics/v1/data-sets/{id}/csv?dataSetVersion={version}"))
    await input.CopyToAsync(csv);
File.WriteAllText(Path.Combine(dir, "versions.json"), JsonSerializer.Serialize(
    new Dictionary<string, object> { [key] = new { eesLatestVersion = version } }));
var map = Path.Combine(dir, "tablemapping.csv");
new GenerateRawTables(dir, clean, dir, map, [], rebuildAllRawTables: true).Run();
var table = GenerateRawTables.GenerateShortTableName(name);
if (!File.ReadLines(map).Contains($"{source["FileName"]},{table}"))
    throw new InvalidDataException("Missing Sector alias");
var cleaned = File.ReadLines(Path.Combine(clean, name + ".clean.csv")).Skip(1).Count();
if (cleaned != keys.Count) throw new InvalidDataException("CSV mismatch");
File.WriteAllText(Path.Combine(dir, "query.json"), JsonSerializer.Serialize(new
{
    id,
    version,
    size,
    audit.Pages,
    audit.Total,
    unique = keys.Count,
    cleaned,
    table,
    alias = source["FileName"]!.ToString()
}));

// Observe wire totals before Public's client replaces them with its aggregate count.
sealed class PageAudit(int size) : DelegatingHandler(new HttpClientHandler
{
    AutomaticDecompression = DecompressionMethods.All
})
{
    public int Total { get; private set; }
    public List<int> Pages { get; } = [];

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        if (request.Method != HttpMethod.Post) return await base.SendAsync(request, ct);
        var body = JsonNode.Parse(await request.Content!.ReadAsStringAsync(ct))!;
        string[] fields = ["timePeriod","geographicLevel","location|LA","location|SCH",
            "filter|pPmSo","filter|IzpBz","filter|ibG6X","filter|ETvqF","filter|LZ6Wj"];
        body["sorts"] = JsonSerializer.SerializeToNode(fields.Select(field => new { field, direction = "Asc" }));
        request.Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        var response = await base.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode) return response;
        using var doc = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(ct));
        var root = doc.RootElement;
        var paging = root.GetProperty("paging");
        int Read(string field) => paging.GetProperty(field).GetInt32();
        if (Pages.Count == 0) Total = Read("totalResults");
        int count = root.GetProperty("results").GetArrayLength();
        if (Read("page") != Pages.Count + 1 || Read("pageSize") != size ||
            Read("totalResults") != Total || Read("totalPages") != (Total + size - 1) / size ||
            count != Math.Min(size, Total - Pages.Count * size) || root.GetProperty("warnings").GetArrayLength() != 0)
            throw new InvalidDataException("Page failed reconciliation");
        Pages.Add(count);
        Console.WriteLine($"Page {Pages.Count}: {count} of {Total}");
        return response;
    }
}
