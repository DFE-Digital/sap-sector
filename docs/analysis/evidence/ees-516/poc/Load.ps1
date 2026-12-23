param([string]$Run, [string]$Bin = "C:\Program Files\PostgreSQL\18\bin")
$ErrorActionPreference = "Stop"
$runPath = (Resolve-Path $Run).Path
$stats = Get-Content "$runPath/query.json" -Raw | ConvertFrom-Json
$db = Join-Path $runPath "pg"
# Single-user mode never starts a network listener or connects to an existing server.
[Guid]::NewGuid().ToString() | Set-Content "$runPath/password.txt" -Encoding ascii
& "$Bin/initdb.exe" -D $db -E UTF8 --locale=C --auth=scram-sha-256 --pwfile="$runPath/password.txt"
if ($LASTEXITCODE) { throw "initdb failed" }
$create = Get-Content "$runPath/01_create_raw_tables.sql" -Raw
$copy = Get-Content "$runPath/02_copy_into_raw.sql" -Raw
$out = "$runPath/count.txt".Replace('\','/')
$sql = @($create.Trim(), $copy.Trim(), "COPY (SELECT count(*) FROM $($stats.table)) TO '$out';") -join "`n`n"
$sql + "`n`n" | & "$Bin/postgres.exe" --single -D $db -j -E postgres
if ($LASTEXITCODE) { throw "postgres failed" }
$count = [int](Get-Content "$runPath/count.txt")
if ($count -ne $stats.Total) { throw "PostgreSQL count mismatch" }
$stats | Add-Member postgresRows $count
$stats | Add-Member completedUtc ([DateTime]::UtcNow.ToString("o"))
$stats | Add-Member publicCommit "e136f9f0c6f0a8ef6a14070c59316b77e0b426fd"
$stats | ConvertTo-Json | Set-Content "$runPath/result.json" -Encoding UTF8
Write-Output "Verified $count PostgreSQL rows"
