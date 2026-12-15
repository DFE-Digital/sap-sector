param([string]$Bin = "C:\Program Files\PostgreSQL\18\bin")
$ErrorActionPreference = "Stop"
$commit = "e136f9f0c6f0a8ef6a14070c59316b77e0b426fd"
$base = "https://raw.githubusercontent.com/DFE-Digital/sap-public/$commit/FCSCP.Infrastructure.EES"
New-Item -ItemType Directory -Force "$PSScriptRoot/upstream" | Out-Null
foreach ($path in "Configuration/EESConstants","Interfaces/IEESClientRepository",
    "Entities/EES/EESInputAttribute","Entities/GeneratedModels/KS4Performance/v2_x/KS4PerformanceEstablishment","Entities/EES/EESMetadataModel","Entities/EES/EESRequestModel",
    "Entities/EES/EESResponseModel","Repositories/EES/EESClientRepository") {
    $name = $path.Split('/')[-1] + ".cs"
    $file = "$PSScriptRoot/upstream/$name"
    Invoke-WebRequest -UseBasicParsing "$base/$path.cs" -OutFile $file
    if ("$((Get-FileHash $file).Hash) $name" -notin (Get-Content "$PSScriptRoot/sources.sha256")) {
        throw "Unexpected source hash for $name"
    }
}
$run = "$PSScriptRoot/runs/$([guid]::NewGuid())"
Push-Location "$PSScriptRoot/../../../../.."
try {
    dotnet run --project "$PSScriptRoot/Spike.csproj" -- "$run"
    if ($LASTEXITCODE) { throw "Retrieval or generation failed" }
    dotnet run --no-build --project "$PSScriptRoot/Spike.csproj" -- direct "$run"
    if ($LASTEXITCODE) { throw "Direct comparison failed" }
    & "$PSScriptRoot/Load.ps1" -Run $run -Bin $Bin
    Write-Output "$run/result.json"
} finally {
    Pop-Location
}
