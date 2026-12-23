targetScope = 'resourceGroup'

@description('Explicit team azd environment; its resource group must be rg-{environmentName}.')
param environmentName string

@description('Tag the isolated learner resource group without creating completed workload resources.')
resource groupTags 'Microsoft.Resources/tags@2024-03-01' = {
  name: 'default'
  properties: {
    tags: {
      Environment: environmentName
      ManagedBy: 'azd'
      Project: 'universal-03-forecast-accuracy'
      SecurityControl: 'Ignore'
    }
  }
}

@description('Isolation boundary only; no application or agent is configured.')
output AZURE_RESOURCE_GROUP string = resourceGroup().name
