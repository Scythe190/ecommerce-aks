targetScope = 'resourceGroup'

@description('Azure region for all resources')
param location string = 'westeurope'

@description('Resource name prefix')
param prefix string = 'eshop'

@description('Environment name (dev, staging, prod)')
@allowed([
  'dev'
  'staging'
  'prod'
])
param environment string = 'dev'

@description('SQL Server administrator login')
@secure()
param sqlAdminLogin string

@description('SQL Server administrator password')
@secure()
param sqlAdminPassword string

// ──────────────────────────────────────────────
// Monitoring (deployed first, needed by AKS)
// ──────────────────────────────────────────────
module monitoring 'modules/monitoring.bicep' = {
  name: 'monitoring-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Networking
// ──────────────────────────────────────────────
module networking 'modules/networking.bicep' = {
  name: 'networking-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Azure Container Registry
// ──────────────────────────────────────────────
module acr 'modules/acr.bicep' = {
  name: 'acr-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// AKS Cluster
// ──────────────────────────────────────────────
module aks 'modules/aks.bicep' = {
  name: 'aks-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
    vnetSubnetId: networking.outputs.aksSubnetId
    logAnalyticsWorkspaceId: monitoring.outputs.logAnalyticsWorkspaceId
    acrId: acr.outputs.acrId
  }
}

// ──────────────────────────────────────────────
// Azure SQL
// ──────────────────────────────────────────────
module sql 'modules/sql.bicep' = {
  name: 'sql-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
    sqlAdminLogin: sqlAdminLogin
    sqlAdminPassword: sqlAdminPassword
  }
}

// ──────────────────────────────────────────────
// Cosmos DB
// ──────────────────────────────────────────────
module cosmosdb 'modules/cosmosdb.bicep' = {
  name: 'cosmosdb-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Redis Cache
// ──────────────────────────────────────────────
module redis 'modules/redis.bicep' = {
  name: 'redis-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Service Bus
// ──────────────────────────────────────────────
module servicebus 'modules/servicebus.bicep' = {
  name: 'servicebus-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Key Vault (depends on services producing secrets)
// ──────────────────────────────────────────────
module keyvault 'modules/keyvault.bicep' = {
  name: 'keyvault-deployment'
  params: {
    location: location
    prefix: prefix
    environment: environment
    sqlOrdersConnectionString: sql.outputs.ordersConnectionString
    sqlPaymentsConnectionString: sql.outputs.paymentsConnectionString
    sqlInventoryConnectionString: sql.outputs.inventoryConnectionString
    redisConnectionString: redis.outputs.redisConnectionString
    cosmosEndpoint: cosmosdb.outputs.cosmosAccountEndpoint
    serviceBusConnectionString: servicebus.outputs.serviceBusConnectionString
  }
}

// ──────────────────────────────────────────────
// Front Door
// ──────────────────────────────────────────────
module frontdoor 'modules/frontdoor.bicep' = {
  name: 'frontdoor-deployment'
  params: {
    prefix: prefix
    environment: environment
  }
}

// ──────────────────────────────────────────────
// Outputs
// ──────────────────────────────────────────────
output aksClusterName string = aks.outputs.aksClusterName
output aksClusterId string = aks.outputs.aksClusterId
output acrLoginServer string = acr.outputs.acrLoginServer
output sqlServerFqdn string = sql.outputs.sqlServerFqdn
output cosmosAccountEndpoint string = cosmosdb.outputs.cosmosAccountEndpoint
output redisHostName string = redis.outputs.redisHostName
output serviceBusNamespace string = servicebus.outputs.serviceBusNamespace
output keyVaultUri string = keyvault.outputs.keyVaultUri
output logAnalyticsWorkspaceId string = monitoring.outputs.logAnalyticsWorkspaceId
output appInsightsConnectionString string = monitoring.outputs.appInsightsConnectionString
output frontDoorEndpointHostname string = frontdoor.outputs.frontDoorEndpointHostname
output oidcIssuerUrl string = aks.outputs.oidcIssuerUrl
