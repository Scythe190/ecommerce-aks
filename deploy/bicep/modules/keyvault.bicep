@description('Azure region for all resources')
param location string

@description('Resource name prefix')
param prefix string

@description('Environment name')
param environment string

@description('Tenant ID for the Key Vault')
param tenantId string = subscription().tenantId

@description('SQL orders database connection string')
@secure()
param sqlOrdersConnectionString string

@description('SQL payments database connection string')
@secure()
param sqlPaymentsConnectionString string

@description('SQL inventory database connection string')
@secure()
param sqlInventoryConnectionString string

@description('Redis connection string')
@secure()
param redisConnectionString string

@description('Cosmos DB account endpoint')
param cosmosEndpoint string

@description('Service Bus connection string')
@secure()
param serviceBusConnectionString string

var keyVaultName = '${prefix}-${environment}-kv'

resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: keyVaultName
  location: location
  properties: {
    sku: {
      family: 'A'
      name: 'standard'
    }
    tenantId: tenantId
    enableRbacAuthorization: true
    enableSoftDelete: true
    softDeleteRetentionInDays: 90
    enablePurgeProtection: true
    publicNetworkAccess: 'Enabled'
  }
}

resource sqlOrdersSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'sql-orders-connection-string'
  properties: {
    value: sqlOrdersConnectionString
  }
}

resource sqlPaymentsSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'sql-payments-connection-string'
  properties: {
    value: sqlPaymentsConnectionString
  }
}

resource sqlInventorySecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'sql-inventory-connection-string'
  properties: {
    value: sqlInventoryConnectionString
  }
}

resource redisSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'redis-connection-string'
  properties: {
    value: redisConnectionString
  }
}

resource cosmosEndpointSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'cosmos-endpoint'
  properties: {
    value: cosmosEndpoint
  }
}

resource serviceBusSecret 'Microsoft.KeyVault/vaults/secrets@2023-07-01' = {
  parent: keyVault
  name: 'servicebus-connection-string'
  properties: {
    value: serviceBusConnectionString
  }
}

@description('The URI of the Key Vault')
output keyVaultUri string = keyVault.properties.vaultUri

@description('The resource ID of the Key Vault')
output keyVaultId string = keyVault.id
