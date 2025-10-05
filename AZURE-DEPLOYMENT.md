# Azure Deployment Guide for HarryProject.Api

This guide covers multiple deployment options for your .NET 9 Web API to Azure.

## Project Overview

- **Framework**: .NET 9 Web API
- **Database**: SQLite (portable)
- **Container Ready**: Yes (Dockerfile included)
- **CORS Configured**: Yes (for web applications)

## Deployment Options

### Option 1: Azure Container Apps (Recommended)

Azure Container Apps is perfect for containerized applications and offers automatic scaling.

#### Prerequisites
1. Azure CLI installed
2. Docker installed (for local testing)
3. Azure subscription

#### Setup Steps

1. **Create Azure Resources**
   ```bash
   # Login to Azure
   az login
   
   # Create resource group
   az group create --name rg-harryproject --location eastus
   
   # Create Container Apps environment
   az containerapp env create \
     --name harryproject-env \
     --resource-group rg-harryproject \
     --location eastus
   
   # Create Azure Container Registry
   az acr create \
     --resource-group rg-harryproject \
     --name harryprojectacr \
     --sku Basic \
     --admin-enabled true
   ```

2. **Configure GitHub Secrets**
   Go to your GitHub repository → Settings → Secrets and variables → Actions
   
   Add these secrets:
   - `AZURE_CREDENTIALS`: Service principal JSON (see below)
   - `REGISTRY_LOGIN_SERVER`: `harryprojectacr.azurecr.io`
   - `REGISTRY_USERNAME`: From ACR access keys
   - `REGISTRY_PASSWORD`: From ACR access keys
   - `AZURE_RESOURCE_GROUP`: `rg-harryproject`

3. **Create Service Principal**
   ```bash
   az ad sp create-for-rbac \
     --name "harryproject-sp" \
     --role contributor \
     --scopes /subscriptions/{subscription-id}/resourceGroups/rg-harryproject \
     --sdk-auth
   ```

4. **Deploy via GitHub Actions**
   - Push to `main` or `api` branch
   - GitHub Actions will automatically build and deploy
   - Monitor progress in Actions tab

### Option 2: Azure App Service

Traditional web hosting option, simpler setup but less flexible than containers.

#### Setup Steps

1. **Create App Service**
   ```bash
   az webapp create \
     --resource-group rg-harryproject \
     --plan harryproject-plan \
     --name harryproject-api \
     --runtime "DOTNET|9.0"
   ```

2. **Configure GitHub Secrets**
   - `AZURE_APP_SERVICE_NAME`: `harryproject-api`
   - `AZURE_WEBAPP_PUBLISH_PROFILE`: Download from Azure portal

3. **Use App Service Workflow**
   - Rename `azure-app-service-deploy.yml` to `azure-deploy.yml`
   - Push to trigger deployment

### Option 3: Manual Deployment

#### Local Build and Deploy
```bash
# Build the application
cd HarryProject.Api
dotnet publish -c Release -o ./publish

# Deploy using Azure CLI
az webapp deployment source config-zip \
  --resource-group rg-harryproject \
  --name harryproject-api \
  --src ./publish.zip
```

#### Docker Deployment
```bash
# Build image locally
docker build -t harryproject-api ./HarryProject.Api

# Test locally
docker run -p 8080:8080 harryproject-api

# Push to Azure Container Registry
az acr login --name harryprojectacr
docker tag harryproject-api harryprojectacr.azurecr.io/harryproject-api:latest
docker push harryprojectacr.azurecr.io/harryproject-api:latest

# Deploy to Container Apps
az containerapp create \
  --name harry-api \
  --resource-group rg-harryproject \
  --environment harryproject-env \
  --image harryprojectacr.azurecr.io/harryproject-api:latest \
  --target-port 8080 \
  --ingress external
```

## Environment Configuration

### Production Settings
The application uses different configuration files:
- `appsettings.json`: Base configuration
- `appsettings.Production.json`: Production overrides

Key production configurations:
- **Database**: SQLite file stored in `/app/data/`
- **CORS**: Configured for `*.azurecontainerapps.io`
- **Logging**: Optimized for production
- **Port**: 8080 (container) or dynamic (App Service)

### Environment Variables
Set these in Azure:
- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__DefaultConnection=Data Source=/app/data/plantmonitoring.db`

## Monitoring and Troubleshooting

### Check Application Logs
```bash
# Container Apps
az containerapp logs show \
  --name harry-api \
  --resource-group rg-harryproject

# App Service
az webapp log tail \
  --name harryproject-api \
  --resource-group rg-harryproject
```

### Common Issues

1. **Database Issues**: SQLite file permissions in container
2. **CORS Errors**: Update `WebAppUrl` in production config
3. **Port Issues**: Ensure container exposes port 8080

## Testing Deployment

Once deployed, test your API:
```bash
curl https://your-app-url.azurecontainerapps.io/api/health
```

## Cost Optimization

- **Container Apps**: Pay for what you use, automatic scaling
- **App Service**: Fixed cost, good for consistent workloads
- **Database**: SQLite = no additional database costs

## Next Steps

1. Set up custom domain and SSL
2. Configure Application Insights for monitoring
3. Set up staging environments
4. Implement CI/CD pipelines for multiple environments