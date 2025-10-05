# PowerShell script to prepare Azure deployment
Write-Host "Preparing Harry Project for Azure deployment..." -ForegroundColor Green

# Create deployment directory
$deployDir = ".\deployment"
if (Test-Path $deployDir) { Remove-Item $deployDir -Recurse -Force }
New-Item -ItemType Directory -Path $deployDir

# Publish API project
Write-Host "Publishing API project..." -ForegroundColor Yellow
dotnet publish .\src\HarryProject.Api\HarryProject.Api.csproj -c Release -o "$deployDir\api"

# Publish Web project  
Write-Host "Publishing Web project..." -ForegroundColor Yellow
dotnet publish .\src\HarryProject.Web\HarryProject.Web.csproj -c Release -o "$deployDir\web"

# Create zip files for deployment
Write-Host "Creating deployment packages..." -ForegroundColor Yellow
Compress-Archive -Path "$deployDir\api\*" -DestinationPath "$deployDir\harry-api.zip" -Force
Compress-Archive -Path "$deployDir\web\*" -DestinationPath "$deployDir\harry-web.zip" -Force

Write-Host "Deployment packages created:" -ForegroundColor Green
Write-Host "  API: $deployDir\harry-api.zip" -ForegroundColor Cyan
Write-Host "  Web: $deployDir\harry-web.zip" -ForegroundColor Cyan
Write-Host ""
Write-Host "Next: Upload these to Azure App Services via the portal" -ForegroundColor Green