# Agent Framework Practice Codebase Instructions

## Architecture Overview

This is a learning repository for **Microsoft Agent Framework** with Azure OpenAI. It contains two C# projects plus Terraform infrastructure:

- **AgentFrameworkQuickStart/**: Basic joke-telling agent demonstrating fundamentals
- **AdvancedAgentPractice/**: DevUI-enabled web app with three progressive practices
- **terraform/**: Azure OpenAI resource provisioning with 3 model deployments

All projects use **Azure CLI authentication** (`AzureCliCredential`) - no API keys in code. User must run `az login` before execution.

## Critical Configuration Pattern

**Two-layer configuration strategy** (see [AdvancedAgentPractice/appsettings.json](AdvancedAgentPractice/appsettings.json)):
1. `appsettings.json` - Non-sensitive defaults (endpoint URL, model name)
2. User Secrets - Optional override for sensitive data (set via `dotnet user-secrets set`)

```csharp
// Binding pattern used throughout:
var settings = new AzureOpenAISettings();
configuration.GetSection("AzureOpenAI").Bind(settings);
```

Required settings: `AzureOpenAI:Endpoint` and `AzureOpenAI:ModelDeployment`. The code validates these on startup.

## Agent Framework Patterns

### 1. Function Tools with Approvals (Practice01)
Human-in-the-loop pattern using `ApprovalRequiredAIFunction`:

```csharp
AIFunction sendEmailFunction = AIFunctionFactory.Create(SendEmail);
AIFunction approvalRequiredEmailFunction = new ApprovalRequiredAIFunction(sendEmailFunction);
```

Handle approvals by checking for `FunctionApprovalRequestContent` in response messages, then send approval back with `response.WithFunctionApprovalResponse()`.

### 2. Structured Output (Practice02)
Return typed JSON using `ChatResponseFormat.ForJsonSchema`:

```csharp
JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(EmployeeInfo));
ChatOptions chatOptions = new() {
    ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, schemaName: "EmployeeInfo", ...)
};
```

Deserialize responses: `response.Deserialize<EmployeeInfo>(JsonSerializerOptions.Web)`

### 3. Agent Composition (Practice03)
Convert agents to function tools with `.AsAIFunction()`:

```csharp
AIAgent weatherAgent = chatClient.CreateAIAgent(instructions: "...", tools: [AIFunctionFactory.Create(GetWeather)]);
AIAgent orchestrator = chatClient.CreateAIAgent(tools: [weatherAgent.AsAIFunction()]);
```

## DevUI Web Application

[AdvancedAgentPractice/Program.cs](AdvancedAgentPractice/Program.cs) uses **Microsoft.Agents.AI.DevUI** (preview package) for a web-based agent UI at `http://localhost:5000/devui/`. 

Key setup:
```csharp
builder.AddAIAgent("FunctionApprovalsAgent", "..."); // Register named agents
builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();
app.MapDevUI();
```

Each practice has a separate named agent: `FunctionApprovalsAgent`, `StructuredOutputAgent`, `AgentCompositionAgent`.

## Running & Debugging

**Build & Run:**
```bash
cd AdvancedAgentPractice
dotnet build    # Builds entire solution (MicrosoftAgentFramework.sln)
dotnet run      # Launches DevUI at http://localhost:5000/devui/
```

**Authentication Check:**
```bash
az login
az account show  # Verify correct subscription
```

**DevUI is preferred** for development - provides tracing, approval UI, and conversation history. Console version exists in `ConsoleProgram.cs.old` (legacy).

## Terraform Infrastructure

Provisions Azure OpenAI with 3 model deployments:
- **gpt-4o** (2024-11-20) - Advanced reasoning
- **gpt-4o-mini** (2024-07-18) - Fast/cheap, used by code
- **text-embedding-ada-002** - Embeddings

**Usage:**
```bash
cd terraform
terraform init
terraform plan
terraform apply
```

Outputs include `openai_endpoint` and `openai_deployment_name` - copy these to `appsettings.json`.

## Key Dependencies

- **Microsoft.Agents.AI.OpenAI** (preview) - Agent Framework core
- **Microsoft.Agents.AI.DevUI** (preview) - Web UI for agents
- **Azure.AI.OpenAI** (2.8.0-beta.1) - Azure OpenAI SDK
- **Azure.Identity** - Azure CLI authentication

All packages are preview/beta - expect API changes. The code uses `#pragma warning disable MEAI001` to suppress evaluation warnings.

## Project Conventions

- **Practices/** folder contains independent, runnable examples
- Each practice file has tutorial link in header comments
- `AzureOpenAISettings.cs` helper class validates configuration
- No API keys committed - always use Azure CLI auth
- .NET 10.0 target framework
- User Secrets ID: `agent-framework-practice-2026`

## Common Operations

**Add a new agent:**
```csharp
builder.AddAIAgent("MyAgentName", "System instructions here");
```

**Create function tools:**
```csharp
[Description("Tool description for the agent")]
static string MyTool(string param) => "result";
var tool = AIFunctionFactory.Create(MyTool);
```

**Handle streaming responses:**
```csharp
var updates = agent.RunStreamingAsync("message");
await foreach (var update in updates) { /* process */ }
```

## Adding New Practice Files

**Naming Convention:** Follow `Practice##_FeatureName.cs` pattern (e.g., `Practice04_MultiModal.cs`)

**Template structure:**
```csharp
namespace AdvancedAgentPractice.Practices
{
    /// <summary>
    /// Practice N: Feature Name
    /// Tutorial: https://learn.microsoft.com/...
    /// 
    /// Demonstrates:
    /// - Key concept 1
    /// - Key concept 2
    /// </summary>
    public static class Practice0N_FeatureName
    {
        public static async Task RunAsync(string azureOpenAIEndpoint, string modelDeployment)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("Practice N: Feature Name");
            Console.WriteLine("========================================\n");

            var client = new Azure.AI.OpenAI.AzureOpenAIClient(
                new Uri(azureOpenAIEndpoint),
                new AzureCliCredential());

            var chatClient = client.GetChatClient(modelDeployment);
            
            // Practice implementation here
        }
    }
}
```

**Register in Program.cs:**
```csharp
builder.AddAIAgent("FeatureNameAgent", "System instructions...");
```

## Error Handling Patterns

**Azure OpenAI transient failures** (rate limits, timeouts):
```csharp
using Azure;

try
{
    var response = await agent.RunAsync(message, thread);
}
catch (RequestFailedException ex) when (ex.Status == 429)
{
    // Rate limit - wait and retry with exponential backoff
    await Task.Delay(TimeSpan.FromSeconds(2));
}
catch (RequestFailedException ex) when (ex.Status >= 500)
{
    // Server error - retry with backoff
}
```

**Configuration validation** (already implemented in `AzureOpenAISettings.cs`):
```csharp
if (!settings.IsValid())
{
    throw new InvalidOperationException(
        "Azure OpenAI settings missing. Configure in appsettings.json or user secrets.");
}
```

**Authentication failures:**
```csharp
try
{
    var credential = new AzureCliCredential();
    var client = new AzureOpenAIClient(endpoint, credential);
}
catch (AuthenticationFailedException)
{
    Console.WriteLine("❌ Azure CLI authentication failed. Run 'az login'");
    throw;
}
```

## Terraform Cost Optimization

**Adjust model capacities** in `terraform.tfvars`:
```hcl
# Development (minimal cost)
gpt4_capacity       = 1   # 1K TPM
gpt4o_mini_capacity = 5   # 5K TPM (code uses this)
embedding_capacity  = 3   # 3K TPM

# Production (higher throughput)
gpt4_capacity       = 10  # 10K TPM
gpt4o_mini_capacity = 50  # 50K TPM
embedding_capacity  = 10  # 10K TPM
```

**Choose cheaper regions:**
```hcl
location = "swedencentral"      # Often lowest cost
# Or: "eastus", "westus", "northeurope"
```

**Disable Key Vault** if not needed:
```hcl
enable_key_vault = false  # Saves ~$5/month
```

**Monitor costs:** Use Azure CLI to check usage:
```bash
az monitor metrics list --resource <openai-resource-id> --metric TokensGenerated
```

## Testing Guidance

**Testing practices in isolation:**
```csharp
// In test project, mock the chat client
var mockChatClient = new Mock<IChatClient>();
mockChatClient.Setup(x => x.CompleteAsync(...)).ReturnsAsync(...);

// Test function tools independently
var result = Practice01_FunctionApprovals.SendEmail("to", "subject", "body");
Assert.Equal("✅ Email sent successfully", result);
```

**Integration testing with emulator:**
- Use local Azure OpenAI emulator for CI/CD
- Set `AZURE_OPENAI_ENDPOINT=http://localhost:8080` in tests

**DevUI testing:**
```bash
# Launch app, test via HTTP endpoints
dotnet run &
curl http://localhost:5000/openai/v1/chat/completions -X POST ...
```

**Validate structured output schemas:**
```csharp
var schema = AIJsonUtilities.CreateJsonSchema(typeof(EmployeeInfo));
Assert.NotNull(schema.GetProperty("properties"));
```
