@description('Azure region for all resources')
param location string

@description('Resource name prefix')
param prefix string

@description('Environment name')
param environment string

var suffix = uniqueString(resourceGroup().id)
var redisName = '${prefix}-${environment}-redis-${suffix}'

resource redis 'Microsoft.Cache/redis@2023-08-01' = {
  name: redisName
  location: location
  properties: {
    sku: {
      name: 'Standard'
      family: 'C'
      capacity: 1
    }
    enableNonSslPort: false
    minimumTlsVersion: '1.2'
    redisConfiguration: {
      'maxmemory-policy': 'allkeys-lru'
    }
    publicNetworkAccess: 'Enabled'
  }
}

@description('The hostname of the Redis cache')
output redisHostName string = redis.properties.hostName

@description('The connection string for the Redis cache')
output redisConnectionString string = '${redis.properties.hostName}:${redis.properties.sslPort},password=${redis.listKeys().primaryKey},ssl=True,abortConnect=False'
