@description('Azure region for all resources')
param location string

@description('Resource name prefix')
param prefix string

@description('Environment name')
param environment string

@description('Resource ID of the AKS subnet')
param vnetSubnetId string

@description('Resource ID of the Log Analytics workspace')
param logAnalyticsWorkspaceId string

@description('Resource ID of the Azure Container Registry')
param acrId string

var aksClusterName = '${prefix}-${environment}-aks'

resource aksCluster 'Microsoft.ContainerService/managedClusters@2024-01-01' = {
  name: aksClusterName
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    dnsPrefix: '${prefix}-${environment}'
    kubernetesVersion: '1.29'
    enableRBAC: true
    aadProfile: {
      managed: true
      enableAzureRBAC: true
    }
    oidcIssuerProfile: {
      enabled: true
    }
    securityProfile: {
      workloadIdentity: {
        enabled: true
      }
    }
    networkProfile: {
      networkPlugin: 'azure'
      networkPolicy: 'azure'
      serviceCidr: '10.1.0.0/16'
      dnsServiceIP: '10.1.0.10'
    }
    agentPoolProfiles: [
      {
        name: 'system'
        count: 1
        minCount: 1
        maxCount: 3
        enableAutoScaling: true
        vmSize: 'Standard_D2s_v3'
        osType: 'Linux'
        osSKU: 'AzureLinux'
        mode: 'System'
        vnetSubnetID: vnetSubnetId
        availabilityZones: [
          '1'
          '2'
          '3'
        ]
      }
      {
        name: 'workload'
        count: 1
        minCount: 1
        maxCount: 5
        enableAutoScaling: true
        vmSize: 'Standard_D4s_v3'
        osType: 'Linux'
        osSKU: 'AzureLinux'
        mode: 'User'
        vnetSubnetID: vnetSubnetId
        nodeLabels: {
          workload: 'apps'
        }
        availabilityZones: [
          '1'
          '2'
          '3'
        ]
      }
    ]
    addonProfiles: {
      omsagent: {
        enabled: true
        config: {
          logAnalyticsWorkspaceResourceID: logAnalyticsWorkspaceId
        }
      }
    }
  }
}

// ACR Pull role assignment for AKS kubelet identity
var acrPullRoleDefinitionId = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '7f951dda-4ed3-4680-a7ca-43fe172d538d')

resource acrPullRoleAssignment 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  name: guid(aksCluster.id, acrId, acrPullRoleDefinitionId)
  scope: acr
  properties: {
    roleDefinitionId: acrPullRoleDefinitionId
    principalId: aksCluster.properties.identityProfile.kubeletidentity.objectId
    principalType: 'ServicePrincipal'
  }
}

// Reference existing ACR for scoping the role assignment
resource acr 'Microsoft.ContainerRegistry/registries@2023-11-01-preview' existing = {
  name: last(split(acrId, '/'))
}

@description('The name of the AKS cluster')
output aksClusterName string = aksCluster.name

@description('The resource ID of the AKS cluster')
output aksClusterId string = aksCluster.id

@description('The object ID of the kubelet managed identity')
output kubeletIdentityObjectId string = aksCluster.properties.identityProfile.kubeletidentity.objectId

@description('The OIDC issuer URL of the AKS cluster')
output oidcIssuerUrl string = aksCluster.properties.oidcIssuerProfile.issuerURL
