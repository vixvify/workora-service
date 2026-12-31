#Requires -Version 7.4
param([string]$PortalPath)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/common.ps1"

if ($PortalPath) {
    $portal = (Resolve-Path -LiteralPath $PortalPath).Path
    if (!(Test-Path "$portal/scripts/test-integration.mjs") -or !(Test-Path "$portal/.next/BUILD_ID")) {
        throw 'Run npm run check in Workora Portal before running the combined tests.'
    }
}

$project = 'workora-test-' + [guid]::NewGuid().ToString('N')
$compose = @('-p', $project, '-f', "$PSScriptRoot/../tests/integration/compose.yaml")
$previousPassword = $env:WORKORA_TEMP_PASSWORD
$env:WORKORA_TEMP_PASSWORD = [guid]::NewGuid().ToString('N')
try {
    docker compose @compose up -d --build --wait
    if ($LASTEXITCODE -ne 0) { throw 'Failed to start the isolated stack.' }
    $address = docker compose @compose port api 8080
    if ($LASTEXITCODE -ne 0 -or $address -notmatch '^127\.0\.0\.1:[0-9]+$') {
        throw 'Missing loopback address for the isolated API.'
    }
    $api = "http://$address"
    Wait-WorkoraApi $api
    Import-WorkoraFixture mockdata $compose
    Import-WorkoraFixture mockcontent $compose

    $bangkok = [TimeZoneInfo]::FindSystemTimeZoneById('Asia/Bangkok')
    $date = [TimeZoneInfo]::ConvertTimeFromUtc([DateTime]::UtcNow, $bangkok).AddDays(5).ToString('yyyy-MM-dd')
    & "$PSScriptRoot/../tests/integration/booking.ps1" -ApiUrl $api -Date $date

    if ($PortalPath) {
        $email = "$project@example.invalid"
        $password = [guid]::NewGuid().ToString()
        $body = @{ email = $email; password = $password; name = 'Portal Test' } | ConvertTo-Json
        Invoke-RestMethod "$api/api/auth/register" -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 15 | Out-Null
        docker compose @compose exec -T api dotnet Workora.Api.dll --bootstrap-admin $email | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Test admin setup failed.' }

        # Pass only temporary test credentials through stdin. Do not change the caller's configuration.
        @{ api = $api; date = $date; email = $email; password = $password } |
            ConvertTo-Json -Compress | node "$portal/scripts/test-integration.mjs"
        if ($LASTEXITCODE -ne 0) { throw 'Portal integration checks failed.' }
    }
} finally {
    try {
        docker compose @compose down --rmi local --timeout 5
        if ($LASTEXITCODE -ne 0) { Write-Warning "Check temporary Docker project $project." }
    } finally {
        $env:WORKORA_TEMP_PASSWORD = $previousPassword
    }
}
