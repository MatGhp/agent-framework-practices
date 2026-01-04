variable "resource_group_name" {
  description = "Name of the Azure Resource Group"
  type        = string
  default     = "rg-agents-openai"
}

variable "subscription_id" {
  description = "Azure subscription ID"
  type        = string
  default     = null
}

variable "location" {
  description = "Azure region for resources"
  type        = string
  default     = "swedencentral"
}

variable "openai_service_name" {
  description = "Name of the Azure OpenAI service (must be globally unique)"
  type        = string
}

variable "openai_sku_name" {
  description = "SKU name for Azure OpenAI service"
  type        = string
  default     = "S0"
}

variable "public_network_access_enabled" {
  description = "Enable public network access to Azure OpenAI"
  type        = bool
  default     = true
}

# GPT-4 Configuration
variable "gpt4_deployment_name" {
  description = "Name of the GPT-4 deployment"
  type        = string
  default     = "gpt-4"
}

variable "gpt4_model_name" {
  description = "Model name for GPT-4"
  type        = string
  default     = "gpt-4o"
}

variable "gpt4_model_version" {
  description = "Model version for GPT-4"
  type        = string
  default     = "2024-11-20"
}

variable "gpt4_capacity" {
  description = "Capacity (TPM in thousands) for GPT-4 deployment"
  type        = number
  default     = 1
}

# GPT-4o-mini Configuration
variable "gpt4o_mini_deployment_name" {
  description = "Name of the GPT-4o-mini deployment"
  type        = string
  default     = "gpt-4o-mini"
}

variable "gpt4o_mini_model_name" {
  description = "Model name for GPT-4o-mini"
  type        = string
  default     = "gpt-4o-mini"
}

variable "gpt4o_mini_model_version" {
  description = "Model version for GPT-4o-mini"
  type        = string
  default     = "2024-07-18"
}

variable "gpt4o_mini_capacity" {
  description = "Capacity (TPM in thousands) for GPT-4o-mini deployment"
  type        = number
  default     = 5
}

# Embedding Model Configuration
variable "embedding_deployment_name" {
  description = "Name of the text embedding deployment"
  type        = string
  default     = "text-embedding-ada-002"
}

variable "embedding_model_name" {
  description = "Model name for text embeddings"
  type        = string
  default     = "text-embedding-ada-002"
}

variable "embedding_model_version" {
  description = "Model version for text embeddings"
  type        = string
  default     = "2"
}

variable "embedding_capacity" {
  description = "Capacity (TPM in thousands) for embedding deployment"
  type        = number
  default     = 3
}

# Key Vault Configuration
variable "create_key_vault" {
  description = "Whether to create an Azure Key Vault for storing secrets"
  type        = bool
  default     = true
}

variable "key_vault_name" {
  description = "Name of the Azure Key Vault (must be globally unique)"
  type        = string
  default     = ""
}

variable "tags" {
  description = "Tags to apply to all resources"
  type        = map(string)
  default = {
    Environment = "Development"
    ManagedBy   = "Terraform"
    Purpose     = "Agent-Development"
  }
}
