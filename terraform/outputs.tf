output "resource_group_name" {
  description = "Name of the created resource group"
  value       = azurerm_resource_group.rg.name
}

output "resource_group_id" {
  description = "ID of the created resource group"
  value       = azurerm_resource_group.rg.id
}

output "openai_service_name" {
  description = "Name of the Azure OpenAI service"
  value       = azurerm_cognitive_account.openai.name
}

output "openai_endpoint" {
  description = "Endpoint URL for the Azure OpenAI service"
  value       = azurerm_cognitive_account.openai.endpoint
}

output "openai_primary_key" {
  description = "Primary access key for Azure OpenAI (sensitive)"
  value       = azurerm_cognitive_account.openai.primary_access_key
  sensitive   = true
}

output "openai_id" {
  description = "Resource ID of the Azure OpenAI service"
  value       = azurerm_cognitive_account.openai.id
}

output "gpt4_deployment_name" {
  description = "Name of the GPT-4 deployment"
  value       = azurerm_cognitive_deployment.gpt4.name
}

output "gpt4o_mini_deployment_name" {
  description = "Name of the GPT-4o-mini deployment"
  value       = azurerm_cognitive_deployment.gpt4o_mini.name
}

output "embedding_deployment_name" {
  description = "Name of the text embedding deployment"
  value       = azurerm_cognitive_deployment.embedding.name
}

output "key_vault_name" {
  description = "Name of the Azure Key Vault (if created)"
  value       = var.create_key_vault ? azurerm_key_vault.kv[0].name : null
}

output "key_vault_uri" {
  description = "URI of the Azure Key Vault (if created)"
  value       = var.create_key_vault ? azurerm_key_vault.kv[0].vault_uri : null
}

output "connection_details" {
  description = "Connection details for your application"
  value = {
    endpoint              = azurerm_cognitive_account.openai.endpoint
    gpt4_deployment       = azurerm_cognitive_deployment.gpt4.name
    gpt4o_mini_deployment = azurerm_cognitive_deployment.gpt4o_mini.name
    embedding_deployment  = azurerm_cognitive_deployment.embedding.name
    key_vault_uri         = var.create_key_vault ? azurerm_key_vault.kv[0].vault_uri : null
  }
}
