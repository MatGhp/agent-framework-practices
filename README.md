# Agent Framework Practice

A practice repository for learning and experimenting with Microsoft Agent Framework and Azure OpenAI.

## Project Structure

```
agent-framework-practices/
├── AgentFrameworkQuickStart/       # C# Quick Start application
│   ├── Program.cs                  # Basic agent with joke-telling
│   └── AgentFrameworkQuickStart.csproj
│
├── AdvancedAgentPractice/          # Advanced Agent Framework practices
│   ├── Program.cs                  # Function tools, structured output, agent composition
│   ├── README.md                   # Detailed practice documentation
│   └── AdvancedAgentPractice.csproj
│
└── terraform/                      # Azure OpenAI infrastructure
    ├── main.tf                     # Core infrastructure definition
    ├── variables.tf                # Configuration variables
    ├── outputs.tf                  # Resource outputs
    ├── README.md                   # Terraform usage guide
    ├── CONTRIBUTING.md             # Development guidelines
    └── terraform.tfvars.example    # Configuration template
```

## Components

### 1. Agent Framework Quick Start
A simple C# console application demonstrating Microsoft Agent Framework basics with Azure OpenAI integration.

**Features:**
- Azure OpenAI client configuration with Azure CLI authentication
- AI agent creation with custom instructions
- Chat completion using GPT-4o-mini model

**Requirements:**
- .NET 10.0 SDK
- Azure CLI (authenticated)
- Azure OpenAI resource with deployed models

**Quick Start:**
```bash
cd AgentFrameworkQuickStart
dotnet restore
dotnet run
```

### 2. Advanced Agent Practice
Comprehensive demonstrations of advanced Agent Framework concepts with three complete practices.

**Topics Covered:**
- ✅ **Function Tools with Approvals** - Human-in-the-loop pattern for sensitive operations
- 📋 **Structured Output** - Returning data in defined JSON schemas
- 🔄 **Agent Composition** - Using agents as tools to build multi-agent workflows

**Tutorials Implemented:**
- [Function tools with human in the loop approvals](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/function-tools-approvals?pivots=programming-language-csharp)
- [Producing Structured Output with Agents](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/structured-output?pivots=programming-language-csharp)
- [Using an agent as a function tool](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/agent-as-function-tool?pivots=programming-language-csharp)

**Quick Start:**
```bash
cd AdvancedAgentPractice
dotnet restore
dotnet run
```

See [AdvancedAgentPractice/README.md](AdvancedAgentPractice/README.md) for detailed documentation.

### 3. Azure OpenAI Infrastructure (Terraform)
Complete Terraform module for provisioning Azure OpenAI resources optimized for agent development.

**Features:**
- Azure OpenAI Service with 3 model deployments:
  - GPT-4o (2024-11-20) - Advanced reasoning
  - GPT-4o-mini (2024-07-18) - Fast responses
  - text-embedding-ada-002 - Vector embeddings
- RBAC configuration for secure access
- Cost-optimized for practice/learning
- Optional Azure Key Vault integration

**Quick Start:**
```bash
cd terraform
terraform init
terraform plan
terraform apply
```

For detailed Terraform documentation, see [terraform/README.md](terraform/README.md).

## Prerequisites

- **Azure Subscription**: Active Azure account ([free trial available](https://azure.microsoft.com/free/))
- **Azure CLI**: [Install](https://learn.microsoft.com/cli/azure/install-azure-cli) and authenticate with `az login`
- **.NET 10.0 SDK**: [Download](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Terraform**: Version >= 1.0 ([Install](https://developer.hashicorp.com/terraform/install))

## Getting Started

### Step 1: Deploy Azure Infrastructure
```bash
# Navigate to terraform directory
cd terraform

# Copy example configuration
cp terraform.tfvars.example terraform.tfvars

# Edit terraform.tfvars with your settings
# - Set your Azure subscription_id
# - Choose a unique openai_service_name
# - Adjust region if needed (default: swedencentral)

# Initialize and apply
terraform init
terraform apply
```

### Step 2: Configure C# Application
Update [AgentFrameworkQuickStart/Program.cs](AgentFrameworkQuickStart/Program.cs) with your Azure OpenAI endpoint:

```csharp
AIAgent agent = new AzureOpenAIClient(
  new Uri("https://your-openai-resource.openai.azure.com/"),  // From terraform output
  new AzureCliCredential())
    .GetChatClient("gpt-4o-mini")
    .CreateAIAgent(instructions: "You are good at telling jokes.");
```

### Step 3: Run the Application
```bash
cd AgentFrameworkQuickStart
dotnet restore
dotnet build
dotnet run
```

## Configuration

### Terraform Variables
Key configuration options (see [terraform/variables.tf](terraform/variables.tf)):
- `subscription_id` - Your Azure subscription ID
- `location` - Azure region (default: swedencentral)
- `openai_service_name` - Unique name for OpenAI resource
- `create_key_vault` - Enable/disable Key Vault creation (default: false)
- Model capacities - TPM limits for cost control

### C# Application
- **Authentication**: Uses Azure CLI credentials (`AzureCliCredential`)
- **Model**: Configured for `gpt-4o-mini` deployment
- **Instructions**: Customize agent behavior via `instructions` parameter

## Cost Optimization

This configuration is optimized for learning/practice with minimal costs:
- **GPT-4o**: 1K TPM capacity
- **GPT-4o-mini**: 5K TPM capacity  
- **Embeddings**: 3K TPM capacity
- **Region**: Sweden Central (good OpenAI model availability in Europe)

For production workloads, increase capacities in [terraform/variables.tf](terraform/variables.tf).

## Security Best Practices

✅ **DO:**
- Use Azure CLI authentication for local development
- Keep `terraform.tfvars` out of version control (git-ignored)
- Use RBAC roles for production access control
- Review security configurations before deploying

❌ **DON'T:**
- Commit API keys or connection strings
- Use hardcoded credentials in code
- Share `terraform.tfstate` files (contain sensitive data)

## Troubleshooting

### Common Issues

**Issue**: `az login` required
```bash
az login
az account set --subscription "your-subscription-id"
```

**Issue**: Model not available in region
- Sweden Central recommended for best OpenAI model support in Europe
- See [terraform/README.md](terraform/README.md) for region guidance

**Issue**: RBAC permissions delay
- Azure role assignments take 30-60 seconds to propagate
- Terraform includes `time_sleep` resource to handle this

**Issue**: Soft-deleted resource conflict
```bash
az cognitiveservices account purge --name <resource-name> --resource-group <rg-name> --location <location>
```

For more troubleshooting, see [terraform/README.md](terraform/README.md) and [terraform/CONTRIBUTING.md](terraform/CONTRIBUTING.md).

## Learning Resources

- [Microsoft Agent Framework Documentation](https://learn.microsoft.com/azure/ai-services/openai/how-to/agent-framework)
- [Azure OpenAI Service](https://learn.microsoft.com/azure/ai-services/openai/)
- [Terraform Azure Provider](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)

## Contributing

See [terraform/CONTRIBUTING.md](terraform/CONTRIBUTING.md) for development workflow and code standards.

## License

This is a personal learning/practice repository.
