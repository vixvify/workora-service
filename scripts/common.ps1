#Requires -Version 7.4
function Wait-WorkoraApi {
    param([Parameter(Mandatory)][string]$ApiUrl)
    for ($attempt = 0; $attempt -lt 60; $attempt++) {
        try {
            $response = Invoke-RestMethod "$ApiUrl/api/branches" -TimeoutSec 3
            if ($response.success) { return }
        } catch {
            # The container starts before EF Core finishes applying migrations.
        }
        Start-Sleep -Seconds 1
    }
    throw "API did not become ready at $ApiUrl. Check the API and database logs."
}

function Import-WorkoraFixture {
    param(
        [Parameter(Mandatory)][ValidateSet('mockdata','mockcontent')][string]$Name,
        [string[]]$ComposeArgs = @()
    )
    $OutputEncoding = [Text.UTF8Encoding]::new($false)
    Get-Content -Raw -Encoding utf8 "$PSScriptRoot/../docker/postgres/$Name.sql" |
        docker compose @ComposeArgs exec -T db psql -X -v ON_ERROR_STOP=1 -U workora -d workora
    if ($LASTEXITCODE -ne 0) { throw "Failed to load $Name.sql" }
}
