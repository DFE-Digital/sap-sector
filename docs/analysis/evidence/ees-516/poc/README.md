# SIP1SECTOR-516 local ingestion

From the Sector repository root in PowerShell with .NET 10, PostgreSQL 18 binaries and internet access, run

```powershell
./docs/analysis/evidence/ees-516/poc/Run.ps1
```

Pass `-Bin` with your PostgreSQL bin directory if it differs from the Windows default. Allow several GB of free memory and disk. Each run retains its isolated database, CSVs, SQL and evidence in an ignored `runs/<guid>` directory. The single-user backend opens no network listener and exits after the count. No Azure credentials or existing database are used.

1. The runner downloads eight files from Public PR #774 at the recorded commit and checks their SHA-256 hashes. The project compiles them with Sector's existing GenerateRawTables.cs.
2. Public's client retrieves every schools 2.0.2 page by POST. A handler adds deterministic sorts and checks the original EES totals, lengths, page numbers and warnings. The client still aggregates in memory. The timeout is raised to 60 seconds.
3. The same dataset and exact version are downloaded as CSV. Sector generates the clean CSV, alias map and raw SQL using a local versions.json. PostgreSQL executes the generated CREATE and COPY statements. A separate count must equal the EES total.

[Recorded run](result.json) on 15 December 2026 used 27 full pages and 2,975 rows on page 28. All 137,975 query keys were distinct. Both the cleaned CSV and PostgreSQL contained 137,975 rows. For this bulk control the CSV is the ingestion source. The POST results are the independent comparison. Equal counts cannot prove equal field values.

For review, record the reviewer, date, decision and any required changes on [SIP1SECTOR-516](https://dfedigital.atlassian.net/browse/SIP1SECTOR-516). See the [spike](../../../003-ees-api-spike.md) for review questions.

## Direct measure test

Run.ps1 also runs [Direct.cs](Direct.cs) against the same pinned release and writes [direct.json](direct.json) alongside result.json. The repository uses EES only. The test harness uses the downloaded CSV as a reference. The group comes from the local generated secondary group file. Public's generated constants and attribute definitions are compiled directly. The generator itself is not executed.

To repeat only this check from the repository root after a full run, replace RUN_ID with the directory printed by the runner.

```powershell
$d = "docs/analysis/evidence/ees-516/poc"
dotnet run --project "$d/Spike.csproj" -- direct "$d/runs/RUN_ID"
```

The test checks single, pair and group values for both filters and checks that missing school rows agree with the CSV. Results depend on the neighbour list. The recorded group comes from main at 60110c81. It uses Sector's MeasureHelper on peers only. The implementation omits historic and benchmark properties and has no application registration. Do not deploy it as a complete repository.
