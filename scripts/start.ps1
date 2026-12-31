#Requires -Version 7.4
param([switch]$SeedCatalog, [switch]$SeedContent)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/common.ps1"
Push-Location "$PSScriptRoot/.."
try {
    docker compose up -d --build --wait
    if ($LASTEXITCODE -ne 0) { throw 'Check Docker Desktop and POSTGRES_PASSWORD in .env.' }
    Wait-WorkoraApi 'http://127.0.0.1:5104'
    if ($SeedCatalog) { Import-WorkoraFixture mockdata }
    if ($SeedContent) { Import-WorkoraFixture mockcontent }
    Write-Host 'Workora API is ready at http://127.0.0.1:5104'
} finally {
    Pop-Location
}
