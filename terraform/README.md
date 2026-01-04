# Azure OpenAI Terraform Module for Agent Development

This Terraform module creates all the necessary Azure resources to run AI agents with Azure OpenAI.

## Resources Created

- **Azure Resource Group**: Container for all resources
- **Azure OpenAI Service**: Cognitive Services account for OpenAI
- **Model Deployments**:
  - GPT-4: For advanced reasoning and complex tasks
  - GPT-4o-mini: For cost-effective agent operations (used in your code)
  - Text Embedding Ada-002: For vector embeddings and semantic search
- **Azure Key Vault** (optional): Secure storage for API keys and endpoints
- **RBAC Role Assignments**: Proper permissions for Azure Identity authentication

## Prerequisites

1. **Azure CLI**: Ensure you're logged in
   ```bash
   az login
   ```

2. **Terraform**: Install Terraform if not already installed
   ```bash
   winget install Hashicorp.Terraform
   ```

3. **Azure Subscription**: You need an active Azure subscription with permissions to create resources

## Usage

### 1. Create a terraform.tfvars file

Create a `terraform.tfvars` file in the terraform directory with your specific values:

```hcl
openai_service_name = "openai-your-unique-name"  # Must be globally unique
key_vault_name      = "kv-your-unique-name"      # Must be globally unique (3-24 chars)
location            = "germanywestcentral"       # Germany region
resource_group_name = "rg-agents-practice"

# Cost-optimized capacities for practice projects
gpt4_capacity       = 1
gpt4o_mini_capacity = 5
embedding_capacity  = 3

tags = {
  Environment = "Practice"
  Project     = "AgentFramework"
  ManagedBy   = "Terraform"
}
```

### 2. Initialize Terraform

```bash
cd terraform
terraform init
```

### 3. Validate Configuration

```bash
terraform validate
```

### 4. Plan Deployment

```bash
terraform plan
```

### 5. Apply Configuration

```bash
terraform apply
```

Or with auto-approval:

```bash
terraform apply -auto-approve
```

### 6. View Outputs

After deployment, view the connection details:

```bash
terraform output
```

To see sensitive values (like API keys):

```bash
terraform output openai_primary_key
```

## Updating Your Application

After deployment, update your [Program.cs](../AgentFrameworkQuickStart/Program.cs) with the Azure OpenAI endpoint:

```csharp
AIAgent agent = new AzureOpenAIClient(
  new Uri("https://your-openai-service-name.openai.azure.com/"),
  new AzureCliCredential())
    .GetChatClient("gpt-4o-mini")
    .CreateAIAgent(instructions: "You are good at telling jokes.");
```

Replace `your-openai-service-name` with the value from:
```bash
terraform output openai_endpoint
```

## Cost Optimization

This configuration is optimized for practice projects in Germany:
- **GPT-4o-mini** (5K TPM): Lower cost, faster responses, ideal for learning
- **GPT-4** (1K TPM): Minimal allocation, use only when needed
- **Embeddings** (3K TPM): Sufficient for small-scale testing
- **Germany West Central**: Cost-effective EU region

For production, increase capacities in `terraform.tfvars` based on your traffic needs.

## Security Best Practices

1. **Use Azure Identity**: The module configures RBAC for passwordless authentication
2. **Key Vault**: Secrets are stored in Key Vault (enabled by default)
3. **Network Access**: Public access is enabled by default; set `public_network_access_enabled = false` for private access

## Clean Up

To delete all resources:

```bash
terraform destroy
```

## Variables Reference

| Variable | Description | Default |
|----------|-------------|---------|
| `resource_group_name` | Resource group name | `rg-agents-openai` |
| `location` | Azure region | `germanywestcentral` |
| `openai_service_name` | OpenAI service name (globally unique) | Required |
| `key_vault_name` | Key Vault name (globally unique) | Required |
| `gpt4_capacity` | GPT-4 capacity (TPM in thousands) | `1` |
| `gpt4o_mini_capacity` | GPT-4o-mini capacity | `5` |
| `embedding_capacity` | Embedding model capacity | `3` |
| `create_key_vault` | Create Key Vault | `true` |

## Outputs

| Output | Description |
|--------|-------------|
| `openai_endpoint` | Azure OpenAI endpoint URL |
| `gpt4o_mini_deployment_name` | GPT-4o-mini deployment name |
| `key_vault_uri` | Key Vault URI (if created) |
| `connection_details` | All connection details in one object |

## Troubleshooting

### Region Availability
Not all Azure regions support all OpenAI models. For Germany:
- `germanywestcentral` (recommended, default)
- `westeurope` (alternative)

If deployment fails, these regions have good OpenAI support:
- `eastus`
- `westeurope`
- `southcentralus`

### Cost Optimization for Practice Projects
The default settings are optimized for minimal cost in Germany:
- **Low Capacity**: Minimal TPM allocations (1-5K)
- **Germany West Central**: Cost-effective region
- **GPT-4o-mini**: Primary model for agents (cheaper than GPT-4)
- You can scale up capacity as needed in `terraform.tfvars`

### GitHub Safety
⚠️ **IMPORTANT**: Never commit your actual `terraform.tfvars` file!
- The `.gitignore` is configured to exclude `*.tfvars` files
- Only commit `terraform.tfvars.example` as a template
- Your actual configuration with real names stays local

### Quota Limits
If you hit quota limits, request an increase through Azure Portal:
1. Navigate to your Azure OpenAI resource
2. Go to "Quotas"
3. Request increase for specific models

## Next Steps

1. Run your agent application: `dotnet run`
2. Add more model deployments as needed
3. Implement monitoring with Application Insights
4. Set up CI/CD pipeline for your agents

## Additional Resources

- [Azure OpenAI Documentation](https://learn.microsoft.com/azure/ai-services/openai/)
- [Terraform AzureRM Provider](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- [Microsoft Agent Framework](https://github.com/microsoft/azure-openai-agents)
