# Deploy TheHostAllicance to Azure App Service

Target: **Azure App Service (Linux), Southeast Asia**, .NET 10 self-contained.

## Prerequisites

- Azure CLI signed in: `az login`
- .NET 10 SDK installed locally (you already have this — `net10.0` builds work)
- An active Azure subscription: `az account show`

## One-shot deploy

From the project folder (`TheHostAllicance/`):

```powershell
./deploy-azure.ps1
```

That's it. Defaults: resource group `rg-thehostalliance`, plan `asp-thehostalliance` (B1 Linux), app name `thehostalliance-app`, region `southeastasia`. The script publishes self-contained linux-x64, zips, ensures the Azure resources exist, sets the startup command, and deploys.

When it finishes, your app is at `https://thehostalliance-app.azurewebsites.net`.

### Backend API URL

The script sets `ApiBaseUrl=https://sedgeos.io` by default (used by `MarketplaceApiClient` in `Program.cs`). To override:

```powershell
./deploy-azure.ps1 -ApiBaseUrl "https://api.sedgeos.io"
```

## What the script does (manual equivalent)

If you'd rather run the steps yourself:

```powershell
# 1. Publish self-contained for Linux
dotnet publish TheHostAllicance.csproj -c Release -r linux-x64 --self-contained true -o bin\Publish\linux-x64

# 2. Zip it
Compress-Archive -Path bin\Publish\linux-x64\* -DestinationPath bin\Publish\thehostalliance.zip -Force

# 3. Create Azure resources
az group create -n rg-thehostalliance -l southeastasia
az appservice plan create -g rg-thehostalliance -n asp-thehostalliance --is-linux --sku B1
az webapp create -g rg-thehostalliance -p asp-thehostalliance -n thehostalliance-app --runtime "DOTNETCORE:9.0"

# 4. Configure (self-contained binary needs to be made executable then run directly)
az webapp config set -g rg-thehostalliance -n thehostalliance-app `
    --startup-file "chmod +x ./TheHostAllicance && ./TheHostAllicance"

az webapp config appsettings set -g rg-thehostalliance -n thehostalliance-app `
    --settings WEBSITES_PORT=8080 ASPNETCORE_ENVIRONMENT=Production ApiBaseUrl=https://sedgeos.io

# 5. Deploy
az webapp deploy -g rg-thehostalliance -n thehostalliance-app `
    --src-path bin\Publish\thehostalliance.zip --type zip
```

## Useful follow-ups

```powershell
# Stream logs
az webapp log tail -g rg-thehostalliance -n thehostalliance-app

# Open in browser
az webapp browse -g rg-thehostalliance -n thehostalliance-app

# Restart after a config change
az webapp restart -g rg-thehostalliance -n thehostalliance-app

# Change ApiBaseUrl later
az webapp config appsettings set -g rg-thehostalliance -n thehostalliance-app `
    --settings ApiBaseUrl=https://sedgeos.io
```

## Custom domain: thehostalliance.com (GoDaddy)

You'll point both `thehostalliance.com` (apex) and `www.thehostalliance.com` to the App Service, then bind a free managed TLS certificate.

### Step 1 — Get the values you need from Azure

Run these and copy the outputs:

```powershell
# Inbound IP address (use this for the apex A record)
az webapp show -g rg-thehostalliance -n thehostalliance-app `
    --query inboundIpAddress -o tsv

# Custom domain verification ID (use this for the TXT records)
az webapp show -g rg-thehostalliance -n thehostalliance-app `
    --query customDomainVerificationId -o tsv
```

### Step 2 — Add the DNS records in GoDaddy

In GoDaddy: **My Products → DNS** for `thehostalliance.com`, then add four records.

| Type  | Name                | Value                                       | TTL    |
| ----- | ------------------- | ------------------------------------------- | ------ |
| A     | `@`                 | *(inbound IP from Step 1)*                  | 1 Hour |
| TXT   | `asuid`             | *(verification ID from Step 1)*             | 1 Hour |
| CNAME | `www`               | `thehostalliance-app.azurewebsites.net`     | 1 Hour |
| TXT   | `asuid.www`         | *(verification ID from Step 1)*             | 1 Hour |

GoDaddy may already have a default `CNAME www → @` — delete or change it to the value above. DNS usually propagates in a few minutes; you can verify with `nslookup thehostalliance.com` and `nslookup www.thehostalliance.com`.

### Step 3 — Bind both hostnames in Azure

```powershell
az webapp config hostname add -g rg-thehostalliance --webapp-name thehostalliance-app `
    --hostname thehostalliance.com

az webapp config hostname add -g rg-thehostalliance --webapp-name thehostalliance-app `
    --hostname www.thehostalliance.com
```

If you get a verification error, the DNS hasn't propagated yet — wait a few minutes and retry.

### Step 4 — Free managed TLS certificate (HTTPS)

```powershell
# Issue + bind cert for apex
az webapp config ssl create -g rg-thehostalliance --name thehostalliance-app `
    --hostname thehostalliance.com

az webapp config ssl bind -g rg-thehostalliance --name thehostalliance-app `
    --certificate-thumbprint (az webapp config ssl list -g rg-thehostalliance `
        --query "[?subjectName=='thehostalliance.com'].thumbprint | [0]" -o tsv) `
    --ssl-type SNI

# Same for www
az webapp config ssl create -g rg-thehostalliance --name thehostalliance-app `
    --hostname www.thehostalliance.com

az webapp config ssl bind -g rg-thehostalliance --name thehostalliance-app `
    --certificate-thumbprint (az webapp config ssl list -g rg-thehostalliance `
        --query "[?subjectName=='www.thehostalliance.com'].thumbprint | [0]" -o tsv) `
    --ssl-type SNI
```

The free App Service Managed Certificate auto-renews. Note: it requires the **Basic (B1) or higher** plan — F1 doesn't qualify. You're already on B1.

### Step 5 — Force HTTPS

```powershell
az webapp update -g rg-thehostalliance -n thehostalliance-app --https-only true
```

You should now reach the app at `https://thehostalliance.com` and `https://www.thehostalliance.com`.

## Notes

- **Self-contained vs runtime stack**: the published binary brings its own .NET 10 runtime, so the `DOTNETCORE:9.0` runtime stack on the App Service is just used to give us a Linux container with the right glue — our binary runs directly. The startup command is what makes that work.
- **Blazor Server + WebSockets**: App Service Linux supports WebSockets out of the box; no extra config needed. If circuits drop, check `az webapp log tail` for ARR affinity issues.
- **B1 cost**: ~$13/mo. Switch to F1 (free) for testing with `-Sku F1` — but F1 has no Always On, so the app will sleep.
- **Cleanup**: `az group delete -n rg-thehostalliance --yes` removes everything.
