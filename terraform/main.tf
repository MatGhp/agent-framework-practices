terraform {
  required_version = ">= 1.0"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
    time = {
      source  = "hashicorp/time"
      version = "~> 0.9"
    }
  }
}

provider "azurerm" {
  features {}
  subscription_id = var.subscription_id
}

# Data source for current client configuration
data "azurerm_client_config" "current" {}

# Resource Group
resource "azurerm_resource_group" "rg" {
  name     = var.resource_group_name
  location = var.location
  tags     = var.tags
}

# Azure OpenAI Service
resource "azurerm_cognitive_account" "openai" {
  name                = var.openai_service_name
  location            = azurerm_resource_group.rg.location
  resource_group_name = azurerm_resource_group.rg.name
  kind                = "OpenAI"
  sku_name            = var.openai_sku_name

  custom_subdomain_name = var.openai_service_name

  public_network_access_enabled = var.public_network_access_enabled

  tags = var.tags
}

# GPT-4 Model Deployment
resource "azurerm_cognitive_deployment" "gpt4" {
  name                 = var.gpt4_deployment_name
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = var.gpt4_model_name
    version = var.gpt4_model_version
  }

  sku {
    name     = "Standard"
    capacity = var.gpt4_capacity
  }
}

# GPT-4o-mini Model Deployment
resource "azurerm_cognitive_deployment" "gpt4o_mini" {
  name                 = var.gpt4o_mini_deployment_name
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = var.gpt4o_mini_model_name
    version = var.gpt4o_mini_model_version
  }

  sku {
    name     = "Standard"
    capacity = var.gpt4o_mini_capacity
  }
}

# Text Embedding Model Deployment
resource "azurerm_cognitive_deployment" "embedding" {
  name                 = var.embedding_deployment_name
  cognitive_account_id = azurerm_cognitive_account.openai.id

  model {
    format  = "OpenAI"
    name    = var.embedding_model_name
    version = var.embedding_model_version
  }

  sku {
    name     = "Standard"
    capacity = var.embedding_capacity
  }
}

# Azure Key Vault for storing OpenAI keys securely
resource "azurerm_key_vault" "kv" {
  count                      = var.create_key_vault ? 1 : 0
  name                       = var.key_vault_name
  location                   = azurerm_resource_group.rg.location
  resource_group_name        = azurerm_resource_group.rg.name
  tenant_id                  = data.azurerm_client_config.current.tenant_id
  sku_name                   = "standard"
  soft_delete_retention_days = 7
  purge_protection_enabled   = false

  tags = var.tags
}

# Store OpenAI Key in Key Vault
resource "azurerm_key_vault_secret" "openai_key" {
  count        = var.create_key_vault ? 1 : 0
  name         = "openai-api-key"
  value        = azurerm_cognitive_account.openai.primary_access_key
  key_vault_id = azurerm_key_vault.kv[0].id

  depends_on = [
    time_sleep.wait_for_rbac
  ]
}

# Store OpenAI Endpoint in Key Vault
resource "azurerm_key_vault_secret" "openai_endpoint" {
  count        = var.create_key_vault ? 1 : 0
  name         = "openai-endpoint"
  value        = azurerm_cognitive_account.openai.endpoint
  key_vault_id = azurerm_key_vault.kv[0].id

  depends_on = [
    time_sleep.wait_for_rbac
  ]
}

# Role assignment for Key Vault Secrets Officer
resource "azurerm_role_assignment" "kv_secrets_officer" {
  count                = var.create_key_vault ? 1 : 0
  scope                = azurerm_key_vault.kv[0].id
  role_definition_name = "Key Vault Secrets Officer"
  principal_id         = data.azurerm_client_config.current.object_id
}

# Wait for RBAC propagation
resource "time_sleep" "wait_for_rbac" {
  count           = var.create_key_vault ? 1 : 0
  depends_on      = [azurerm_role_assignment.kv_secrets_officer]
  create_duration = "60s"
}

# Cognitive Services OpenAI User role assignment (for Azure Identity)
resource "azurerm_role_assignment" "openai_user" {
  scope                = azurerm_cognitive_account.openai.id
  role_definition_name = "Cognitive Services OpenAI User"
  principal_id         = data.azurerm_client_config.current.object_id
}
