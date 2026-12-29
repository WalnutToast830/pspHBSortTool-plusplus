$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$dotnet = (Get-Command dotnet -ErrorAction SilentlyContinue | Select-Object -First 1).Source
if (-not $dotnet) {
    $local = Join-Path $env:USERPROFILE '.dotnet10\dotnet.exe'
    if (Test-Path $local) { $dotnet = $local }
}
if (-not $dotnet) {
    throw 'dotnet SDK not found. Install the .NET 10 SDK (or .NET SDK 8+) and try again.'
}
& $dotnet build (Join-Path $root 'src\pspHBSortTool.csproj') -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force -Path $dist | Out-Null
Copy-Item (Join-Path $root 'src\bin\Release\net48\*') $dist -Force
Copy-Item (Join-Path $root 'readMe.txt'), (Join-Path $root 'instructions.txt') $dist -Force
Write-Host "Built pspHBSortTool++ 1.0.0 -> $dist"
