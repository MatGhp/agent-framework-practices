# Contributing to Azure OpenAI Terraform Module

## Prerequisites

- [Terraform](https://www.terraform.io/downloads) >= 1.0
- [Azure CLI](https://docs.microsoft.com/en-us/cli/azure/install-azure-cli)
- Active Azure subscription with appropriate permissions

## Development Workflow

### 1. Clone and Setup

```bash
git clone <repository-url>
cd terraform
cp terraform.tfvars.example terraform.tfvars
```

### 2. Configure Variables

Edit `terraform.tfvars` with your specific values:
- Get your subscription ID: `az account list --output table`
- Choose globally unique names for OpenAI service and Key Vault
- Select your preferred Azure region

### 3. Initialize Terraform

```bash
terraform init
```

### 4. Validate Configuration

```bash
terraform validate
terraform fmt -check
```

### 5. Plan Changes

```bash
terraform plan
```

### 6. Apply Changes

```bash
terraform apply
```

## Code Standards

### Formatting
- Run `terraform fmt` before committing
- Use 2-space indentation
- Keep line length under 120 characters

### Naming Conventions
- Resources: Use descriptive names (e.g., `azurerm_cognitive_account.openai`)
- Variables: Use snake_case (e.g., `openai_service_name`)
- Resource names in Azure: Use kebab-case (e.g., `openai-agents-practice`)

### Documentation
- Add comments for complex logic
- Update README.md for user-facing changes
- Keep terraform.tfvars.example in sync with variables.tf

## File Structure

```
terraform/
├── main.tf                    # Main resource definitions
├── variables.tf               # Input variable declarations
├── outputs.tf                 # Output value declarations
├── .gitignore                 # Git ignore rules
├── terraform.tfvars.example   # Example configuration (commit this)
├── terraform.tfvars           # Actual configuration (DO NOT COMMIT)
├── .terraform.lock.hcl        # Provider version lock (commit this)
└── README.md                  # User documentation
```

## Testing

Before submitting changes:

1. **Syntax Check**: `terraform validate`
2. **Format Check**: `terraform fmt -check -recursive`
3. **Plan Review**: Ensure `terraform plan` shows expected changes
4. **Apply Test**: Test in a dev environment if possible
5. **Destroy Test**: Verify `terraform destroy` works cleanly

## Security Considerations

### Never Commit
- `terraform.tfvars` - Contains subscription IDs and real resource names
- `*.tfstate` - Contains sensitive resource details
- `*.tfstate.backup` - State backup files
- Any files with actual credentials

### Always Commit
- `.terraform.lock.hcl` - Ensures consistent provider versions
- `terraform.tfvars.example` - Template for configuration
- Documentation files

## Submitting Changes

1. Create a feature branch
2. Make your changes
3. Run `terraform fmt`
4. Test thoroughly
5. Update documentation
6. Create a pull request with:
   - Clear description of changes
   - Why the change is needed
   - Any breaking changes noted

## Common Issues

### RBAC Permission Errors
If you encounter "403 Forbidden" errors with Key Vault, the `time_sleep` resource adds a 60-second delay for Azure RBAC propagation.

### Resource Already Exists
If resources are soft-deleted, purge them first:
```bash
az cognitiveservices account purge --name <name> --resource-group <rg> --location <location>
```

### Model Version Deprecated
Update the model version in `variables.tf` to the latest non-deprecated version.

## Resources

- [Terraform Azure Provider Documentation](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- [Azure OpenAI Service](https://learn.microsoft.com/azure/ai-services/openai/)
- [Terraform Best Practices](https://www.terraform.io/docs/language/index.html)
