targetScope = 'resourceGroup'

@description('The azd environment; the resource group must be rg-{environmentName}.')
param environmentName string

@description('Reviewed common Azure region; no region is silently selected.')
param location string

@description('Confirmed human deployment administrator object ID, resolved by the preprovision identity check.')
@minLength(36)
param principalId string

@description('Reuse a verified inherited Owner/Contributor grant instead of adding redundant RG Contributor.')
@allowed(['assign', 'inherited'])
param administratorControlAccess string = 'assign'

@description('Approved model name; inherited from destination configuration or reviewed provisional evidence.')
param modelName string

@description('Approved exact model version.')
param modelVersion string

@description('Approved model deployment SKU.')
param modelDeploymentType string

@description('Model quota capacity units; verify subscription quota and the provider unit mapping.')
@minValue(1)
param modelCapacity int = 30

@description('Stable, unique names within this scenario resource group.')
var uniqueSuffix = uniqueString(resourceGroup().id)

@description('Tags applied to all scenario resources and the resource group.')
var tags = {
  Environment: environmentName
  ManagedBy: 'azd'
  Project: 'universal-03-forecast-accuracy'
  SecurityControl: 'Ignore'
}

@description('The stable named model deployment used by all four prompt agents.')
var deploymentName = 'forecast-analysis'

@description('Keyless Foundry resource name.')
var foundryName = 'ai-forecast-${uniqueSuffix}'

@description('Resource tags for the azd-created scenario resource group.')
resource groupTags 'Microsoft.Resources/tags@2024-03-01' = {
  name: 'default'
  properties: { tags: tags }
}

@description('Full scenario control-plane administration for the human deployment user.')
resource admin 'Microsoft.Authorization/roleAssignments@2022-04-01' = if (administratorControlAccess == 'assign') {
  name: guid(resourceGroup().id, principalId, 'b24988ac-6180-42a0-ab88-20f7382dd24c')
  properties: {
    principalId: principalId
    principalType: 'User'
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions', 'b24988ac-6180-42a0-ab88-20f7382dd24c')
  }
}

module foundry 'br/public:avm/res/cognitive-services/account:0.19.2' = {
  name: 'foundry'
  params: {
    name: foundryName
    kind: 'AIServices'
    sku: 'S0'
    location: location
    tags: tags
    customSubDomainName: foundryName
    allowProjectManagement: true
    disableLocalAuth: true
    publicNetworkAccess: 'Enabled'
    restrictOutboundNetworkAccess: false
    managedIdentities: { systemAssigned: true }
    enableTelemetry: false
    roleAssignments: [{
      principalId: principalId
      principalType: 'User'
      roleDefinitionIdOrName: 'c883944f-8b7b-4483-af10-35834be79c4a'
    }]
    deployments: [{
      name: deploymentName
      model: { format: 'OpenAI', name: modelName, version: modelVersion }
      sku: { name: modelDeploymentType, capacity: modelCapacity }
      versionUpgradeOption: 'NoAutoUpgrade'
    }]
  }
}

@description('Symbolic scope for direct project and project-identity authorization.')
resource account 'Microsoft.CognitiveServices/accounts@2025-06-01' existing = {
  name: foundryName
}

@description('One direct child Foundry project; no standalone project AVM was found in the inspected registry module.')
resource project 'Microsoft.CognitiveServices/accounts/projects@2025-06-01' = {
  parent: account
  name: 'forecast-investigation'
  location: location
  tags: tags
  identity: { type: 'SystemAssigned' }
  properties: {
    displayName: 'Adatum Corporation forecast investigation'
    description: 'Fixed progressive attendance analysis with human-owned model decisions.'
  }
  dependsOn: [foundry]
}

module plan 'br/public:avm/res/web/serverfarm:0.7.1' = {
  name: 'plan'
  params: {
    name: 'asp-forecast-${uniqueSuffix}'
    location: location
    tags: tags
    skuName: 'B1'
    skuCapacity: 1
    kind: 'linux'
    reserved: true
    zoneRedundant: false
    enableTelemetry: false
  }
}

module web 'br/public:avm/res/web/site:0.24.0' = {
  name: 'web'
  params: {
    name: 'app-forecast-${uniqueSuffix}'
    kind: 'app,linux'
    location: location
    tags: union(tags, { 'azd-service-name': 'web' })
    serverFarmResourceId: plan.outputs.resourceId
    managedIdentities: { systemAssigned: true }
    httpsOnly: true
    publicNetworkAccess: 'Enabled'
    enableTelemetry: false
    basicPublishingCredentialsPolicies: [
      { name: 'ftp', allow: false }
      { name: 'scm', allow: false }
    ]
    siteConfig: {
      alwaysOn: true
      linuxFxVersion: 'DOTNETCORE|10.0'
      minTlsVersion: '1.2'
      scmMinTlsVersion: '1.2'
      ftpsState: 'Disabled'
      numberOfWorkers: 1
      appCommandLine: 'dotnet Forecast.Web.dll'
    }
  }
}

@description('Project-scoped project Responses authorization for the application, not administrative access.')
resource appDataAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: project
  name: guid(project.id, 'web', '53ca6127-db72-4b80-b1b0-d745d6d5456d')
  properties: {
    principalId: web.outputs.systemAssignedMIPrincipalId!
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions', '53ca6127-db72-4b80-b1b0-d745d6d5456d')
  }
}

@description('Foundry resource authorization for the project identity, as required by current Foundry guidance.')
resource projectDataAccess 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: account
  name: guid(account.id, project.id, '53ca6127-db72-4b80-b1b0-d745d6d5456d')
  properties: {
    principalId: project.identity.principalId
    principalType: 'ServicePrincipal'
    roleDefinitionId: subscriptionResourceId(
      'Microsoft.Authorization/roleDefinitions', '53ca6127-db72-4b80-b1b0-d745d6d5456d')
  }
}

@description('Foundry resource name for authorized administration and live verification.')
output AZURE_AI_ACCOUNT_NAME string = foundry.outputs.name

@description('Foundry resource ARM ID.')
output AZURE_AI_ACCOUNT_ID string = foundry.outputs.resourceId

@description('Project ARM ID.')
output AZURE_AI_PROJECT_ID string = project.id

@description('Current project endpoint, derived from the documented direct-child endpoint format.')
output AZURE_AI_PROJECT_ENDPOINT string = 'https://${foundryName}.services.ai.azure.com/api/projects/${project.name}'

@description('Model deployment name used during named-agent installation.')
output AZURE_MODEL_DEPLOYMENT_NAME string = deploymentName

@description('App name used by azd publishing and the scoped installation hook.')
output AZURE_WEBAPP_NAME string = 'app-forecast-${uniqueSuffix}'

@description('Application ARM ID.')
output AZURE_WEBAPP_ID string = web.outputs.resourceId

@description('Public HTTPS app URL; it is not evidence that the application has been deployed.')
output SERVICE_WEB_ENDPOINT string = 'https://${web.outputs.defaultHostname}'

@description('Scenario resource group name.')
output AZURE_RESOURCE_GROUP string = resourceGroup().name
