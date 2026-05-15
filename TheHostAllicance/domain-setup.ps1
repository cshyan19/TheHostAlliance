<#
.SYNOPSIS
    Binds thehostalliance.com (and www) to the Azure App Service and issues a
    free managed TLS certificate.

.DESCRIPTION
    Two-phase script:
      Phase 1 (default): prints the exact DNS records to add at GoDaddy and exits.
      Phase 2 (-Bind):   adds the hostnames, issues + binds the managed certs,
                         and forces HTTPS. Run this after the DNS has propagated.

.PARAMETER ResourceGroup
    Default: rg-thehostalliance

.PARAMETER AppName
    Default: thehostalliance-app

.PARAMETER Domain
    Apex domain. Default: thehostalliance.com

.PARAMETER Bind
    Switch. Run Phase 2 (bind hostnames + certificates).

.EXAMPLE
    ./domain-setup.ps1            # Phase 1: shows DNS records to add at GoDaddy
    ./domain-setup.ps1 -Bind      # Phase 2: after DNS has propagated
#>

param(
    [string]$ResourceGroup = "rg-thehostalliance",
    [string]$AppName       = "thehostalliance-app",
    [string]$Domain        = "thehostalliance.com",
    [switch]$Bind
)

$ErrorActionPreference = "Stop"

# Make sure az is logged in
az account show 1>$null 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "Not logged in to Azure. Running 'az login'..." -ForegroundColor Yellow
    az login | Out-Null
}

$ip = az webapp show -g $ResourceGroup -n $AppName --query inboundIpAddress -o tsv
$verifyId = az webapp show -g $ResourceGroup -n $AppName --query customDomainVerificationId -o tsv
if (-not $ip -or -not $verifyId) {
    throw "Could not read inboundIpAddress or customDomainVerificationId. Is the web app deployed?"
}

if (-not $Bind) {
    Write-Host "`n=== Phase 1: GoDaddy DNS records to add for $Domain ===`n" -ForegroundColor Cyan
    Write-Host "Log in to GoDaddy, open DNS for $Domain, and add these records." -ForegroundColor White
    Write-Host "(Delete any default 'CNAME www -> @' record GoDaddy created.)`n" -ForegroundColor DarkGray

    $rows = @(
        [pscustomobject]@{ Type='A';     Name='@';         Value=$ip;                                                TTL='1 Hour' }
        [pscustomobject]@{ Type='TXT';   Name='asuid';     Value=$verifyId;                                          TTL='1 Hour' }
        [pscustomobject]@{ Type='CNAME'; Name='www';       Value="$AppName.azurewebsites.net";                       TTL='1 Hour' }
        [pscustomobject]@{ Type='TXT';   Name='asuid.www'; Value=$verifyId;                                          TTL='1 Hour' }
    )
    $rows | Format-Table -AutoSize

    Write-Host "After GoDaddy says the records are saved, verify propagation:" -ForegroundColor Cyan
    Write-Host "  nslookup $Domain"
    Write-Host "  nslookup www.$Domain`n"
    Write-Host "Then re-run with the -Bind switch:" -ForegroundColor Cyan
    Write-Host "  ./domain-setup.ps1 -Bind`n"
    return
}

Write-Host "`n=== Phase 2: Binding hostnames + issuing managed TLS certs ===`n" -ForegroundColor Cyan

foreach ($host in @($Domain, "www.$Domain")) {
    Write-Host "Adding hostname: $host" -ForegroundColor White
    az webapp config hostname add `
        --resource-group $ResourceGroup `
        --webapp-name $AppName `
        --hostname $host `
        --output none
}

foreach ($host in @($Domain, "www.$Domain")) {
    Write-Host "Issuing managed cert for: $host" -ForegroundColor White
    az webapp config ssl create `
        --resource-group $ResourceGroup `
        --name $AppName `
        --hostname $host `
        --output none

    $thumb = az webapp config ssl list `
        --resource-group $ResourceGroup `
        --query "[?subjectName=='$host'].thumbprint | [0]" -o tsv
    if (-not $thumb) { throw "Could not find thumbprint for $host after issuing cert." }

    Write-Host "Binding cert ($thumb) to: $host" -ForegroundColor White
    az webapp config ssl bind `
        --resource-group $ResourceGroup `
        --name $AppName `
        --certificate-thumbprint $thumb `
        --ssl-type SNI `
        --output none
}

Write-Host "Forcing HTTPS only..." -ForegroundColor White
az webapp update -g $ResourceGroup -n $AppName --https-only true --output none

Write-Host "`nDone." -ForegroundColor Green
Write-Host "  https://$Domain"
Write-Host "  https://www.$Domain"
