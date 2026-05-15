<#
.SYNOPSIS
    Publishes TheHostAllicance to Azure App Service (Linux) using a
    self-contained linux-x64 build.

.DESCRIPTION
    1. Runs dotnet publish (Release, linux-x64, self-contained).
    2. Zips the publish output.
    3. Creates an Azure resource group, Linux App Service plan, and Web App
       (idempotent - 'az' commands skip existing resources after the first run).
    4. Configures startup command, port, and app settings.
    5. Deploys the zip via 'az webapp deploy'.

.PARAMETER ResourceGroup
    Azure resource group name. Default: rg-thehostalliance

.PARAMETER Location
    Azure region. Default: southeastasia

.PARAMETER PlanName
    App Service Plan name. Default: asp-thehostalliance

.PARAMETER AppName
    Web App name (must be globally unique). Default: thehostalliance-app

.PARAMETER Sku
    App Service Plan pricing tier. Default: B1 (Basic, ~$13/mo).
    Use F1 for the always-free tier (limited; no Always On, no custom domain TLS).

.PARAMETER ApiBaseUrl
    Value to set as the ApiBaseUrl app setting. Default: empty (skipped if blank).

.EXAMPLE
    ./deploy-azure.ps1
    ./deploy-azure.ps1 -AppName thehostalliance-prod -Sku P1V2 -ApiBaseUrl "https://api.example.com"
#>

param(
    [string]$ResourceGroup = "rg-thehostalliance",
    [string]$Location      = "southeastasia",
    [string]$PlanName      = "asp-thehostalliance",
    [string]$AppName       = "thehostalliance-app",
    [string]$Sku           = "B1",
    [string]$ApiBaseUrl    = "https://sedgeos.io"
)

$ErrorActionPreference = "Stop"
$ProjectRoot = $PSScriptRoot
$PublishDir  = Join-Path $ProjectRoot "bin\Publish\linux-x64"
$ZipPath     = Join-Path $ProjectRoot "bin\Publish\thehostalliance.zip"
$Runtime     = "linux-x64"
$Configuration = "Release"

Write-Host "=== Step 1/5: dotnet publish ($Runtime, self-contained) ===" -ForegroundColor Cyan
if (Test-Path $PublishDir) { Remove-Item -Recurse -Force $PublishDir }
dotnet publish (Join-Path $ProjectRoot "TheHostAllicance.csproj") `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -o $PublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Write-Host "`n=== Step 2/5: Zipping publish output ===" -ForegroundColor Cyan
if (Test-Path $ZipPath) { Remove-Item -Force $ZipPath }
Compress-Archive -Path (Join-Path $PublishDir "*") -DestinationPath $ZipPath
Write-Host "Created $ZipPath ($([math]::Round((Get-Item $ZipPath).Length / 1MB, 2)) MB)"

Write-Host "`n=== Step 3/5: Ensuring Azure resources exist ===" -ForegroundColor Cyan
# Make sure az is logged in
az account show 1>$null 2>&1
if ($LASTEXITCODE -ne 0) {
    Write-Host "Not logged in to Azure. Running 'az login'..." -ForegroundColor Yellow
    az login | Out-Null
}

Write-Host "Resource group: $ResourceGroup ($Location)"
az group create --name $ResourceGroup --location $Location --output none

Write-Host "App Service plan: $PlanName ($Sku, Linux)"
az appservice plan create `
    --name $PlanName `
    --resource-group $ResourceGroup `
    --location $Location `
    --is-linux `
    --sku $Sku `
    --output none

Write-Host "Web App: $AppName"
# Use a recent .NET runtime stack on the platform; our self-contained binary
# brings its own runtime, but the runtime stack still needs to be set.
az webapp create `
    --name $AppName `
    --resource-group $ResourceGroup `
    --plan $PlanName `
    --runtime "DOTNETCORE:9.0" `
    --output none

Write-Host "`n=== Step 4/5: Configuring app settings and startup ===" -ForegroundColor Cyan
# Self-contained binary: make it executable and run it directly. Azure sets
# ASPNETCORE_URLS to http://0.0.0.0:8080 via the WEBSITES_PORT setting below.
$startupCmd = "chmod +x ./TheHostAllicance && ./TheHostAllicance"
az webapp config set `
    --name $AppName `
    --resource-group $ResourceGroup `
    --startup-file $startupCmd `
    --output none

$settings = @("WEBSITES_PORT=8080", "ASPNETCORE_ENVIRONMENT=Production")
if ($ApiBaseUrl) { $settings += "ApiBaseUrl=$ApiBaseUrl" }
az webapp config appsettings set `
    --name $AppName `
    --resource-group $ResourceGroup `
    --settings $settings `
    --output none

Write-Host "`n=== Step 5/5: Deploying zip ===" -ForegroundColor Cyan
az webapp deploy `
    --name $AppName `
    --resource-group $ResourceGroup `
    --src-path $ZipPath `
    --type zip `
    --output none

$url = "https://$AppName.azurewebsites.net"
Write-Host "`nDone. App URL: $url" -ForegroundColor Green
Write-Host "Tail logs with: az webapp log tail -g $ResourceGroup -n $AppName"
if (-not $ApiBaseUrl) {
    Write-Host "`nNote: ApiBaseUrl is not set. Your MarketplaceApiClient will fall back to https://localhost:65096." -ForegroundColor Yellow
    Write-Host "Set it with: az webapp config appsettings set -g $ResourceGroup -n $AppName --settings ApiBaseUrl=https://your-api"
}
