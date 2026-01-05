# Advanced Agent Framework Practice

This project demonstrates advanced Microsoft Agent Framework concepts through three comprehensive, independently runnable practices.

## Prerequisites

- .NET 10.0 SDK or later
- Azure OpenAI resource with a deployed model (e.g., gpt-4o-mini)
- Azure CLI (`az login` for authentication)

## Configuration

The project uses a combination of `appsettings.json` and user secrets for configuration, following .NET best practices.

### 1. appsettings.json (non-sensitive settings)

The `appsettings.json` file contains your Azure OpenAI endpoint and model deployment name:

```json
{
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com",
    "ModelDeployment": "gpt-4o-mini"
  }
}
```

**Update these values to match your Azure OpenAI deployment.**

### 2. User Secrets (optional, for sensitive data)

For production or if you prefer not to commit sensitive information, you can override settings using user secrets:

```bash
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://your-resource.openai.azure.com"
dotnet user-secrets set "AzureOpenAI:ModelDeployment" "gpt-4o-mini"
```

User secrets take precedence over `appsettings.json` values.

### 3. Authentication

The application uses **Azure CLI authentication** (`AzureCliCredential`). Make sure you're logged in:

```bash
az login
```

## Running the Application

### Option 1: DevUI (Recommended for Development)

DevUI provides a beautiful web interface for interacting with your agents, visualizing workflows, and tracing actions in real-time.

```bash
cd AdvancedAgentPractice
dotnet run
```

Then open your browser to **http://localhost:5000/devui/**

**Features:**
- 🎨 **Beautiful web interface** for chatting with agents
- 🔍 **Real-time tracing** of agent actions, tool calls, and events
- 💬 **Multi-turn conversations** with conversation history
- 🛠️ **Function approval UI** for human-in-the-loop scenarios
- 📊 **Structured output visualization** for JSON responses

**Available Agents in DevUI:**
1. **FunctionApprovalsAgent** - Email assistant with approval workflow
2. **StructuredOutputAgent** - HR assistant extracting employee information
3. **AgentCompositionAgent** - Multi-purpose assistant with weather and currency tools

### Option 2: Console Application (Legacy)

The original console menu-driven interface is available in `ConsoleProgram.cs.old` if you prefer terminal-based interaction.

## 🏗️ Project Structure

```
AdvancedAgentPractice/
├── Program.cs                              # Menu-driven main application
├── AdvancedAgentPractice.csproj           # Project configuration
├── Practices/                              # Individual practice modules
│   ├── Practice01_FunctionApprovals.cs    # Human-in-the-loop approvals
│   ├── Practice02_StructuredOutput.cs     # JSON schema structured output
│   └── Practice03_AgentComposition.cs     # Multi-agent orchestration
└── README.md                               # This file
```

## 📚 Topics Covered

### 1. Function Tools with Human-in-the-Loop Approvals ✅
**Tutorial:** [Using function tools with human in the loop approvals](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/function-tools-approvals?pivots=programming-language-csharp)

**What You'll Learn:**
- Creating function tools that require user approval
- Implementing the human-in-the-loop pattern
- Handling `ApprovalRequiredAIFunction` instances
- Processing `FunctionApprovalRequestContent` responses
- Approving or rejecting function executions

**Example Scenario:** Email assistant that requires approval before sending emails

### 2. Structured Output 📋
**Tutorial:** [Producing Structured Output with Agents](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/structured-output?pivots=programming-language-csharp)

**What You'll Learn:**
- Defining output schemas using C# classes
- Creating JSON schemas with `AIJsonUtilities.CreateJsonSchema`
- Configuring agents with `ChatResponseFormat`
- Deserializing agent responses into typed objects
- Handling structured output in streaming scenarios

**Example Scenario:** HR assistant that extracts and structures employee information

### 3. Agent as Function Tool (Agent Composition) 🔄
**Tutorial:** [Using an agent as a function tool](https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/agent-as-function-tool?pivots=programming-language-csharp)

**What You'll Learn:**
- Composing multiple agents together
- Using `.AsAIFunction()` to convert agents to tools
- Building specialized agents for specific tasks
- Creating orchestrator agents that coordinate sub-agents
- Implementing complex multi-agent workflows

**Example Scenario:** Travel assistant that coordinates weather and finance specialist agents

## Prerequisites

- .NET 10.0 SDK
- Azure CLI (authenticated with `az login`)
- Azure OpenAI resource with GPT-4o-mini deployment
- Visual Studio Code or Visual Studio 2022+

## Configuration

Update the Azure OpenAI endpoint in `Program.cs`:

```csharp
private const string AzureOpenAIEndpoint = "https://YOUR-RESOURCE.openai.azure.com";
private const string ModelDeployment = "gpt-4o-mini";
```

If you've deployed the Terraform infrastructure from this repository, use:
- Endpoint: `https://openai-agents-practice-001.openai.azure.com`
- Model: `gpt-4o-mini`

## Running the Practice

```bash
cd AdvancedAgentPractice
dotnet restore
dotnet build
dotnet run
```

**Interactive Menu:**
```
╔═══════════════════════════════════════════════════════════╗
║   Microsoft Agent Framework - Advanced Practice          ║
╚═══════════════════════════════════════════════════════════╝

Select a practice to run:
  1. Function Tools with Human-in-the-Loop Approvals
  2. Structured Output
  3. Agent Composition (Agent as Function Tool)
  4. Run All Practices
  0. Exit

Your choice: 
```

Each practice runs independently, allowing you to focus on one concept at a time.

## What Happens When You Run It

### Practice 1: Function Approvals
1. Agent receives request to send an email
2. System prompts for approval (yes/no)
3. Based on your input, the email is sent or rejected
4. Agent provides confirmation

### Practice 2: Structured Output
1. Agent receives unstructured text about an employee
2. Agent extracts and returns data in a defined schema
3. Output is deserialized into an `EmployeeInfo` object
4. Demonstrates both regular and streaming modes

### Practice 3: Agent Composition
1. Creates specialized agents (WeatherAgent, FinanceAgent)
2. Creates orchestrator agent that uses specialists as tools
3. Handles queries by routing to appropriate specialist
4. Combines results for complex queries requiring multiple agents

## Key Concepts Demonstrated

### Approval-Required Functions
```csharp
AIFunction sendEmailFunction = AIFunctionFactory.Create(SendEmail);
AIFunction approvalRequired = new ApprovalRequiredAIFunction(sendEmailFunction);
```

### Structured Output Schema
```csharp
JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(EmployeeInfo));
ChatOptions chatOptions = new()
{
    ResponseFormat = ChatResponseFormat.ForJsonSchema(schema, "EmployeeInfo", "...")
};
```

### Agent as Tool
```csharp
AIAgent weatherAgent = chatClient.CreateAIAgent(...);
AIAgent mainAgent = chatClient.CreateAIAgent(
    tools: [weatherAgent.AsAIFunction()]
);
```

## Expected Output

```
=== Microsoft Agent Framework - Advanced Practice ===

--- Practice 1: Function Tools with Human-in-the-Loop Approvals ---
User: Send an email to john@example.com...

⚠️  Approval Required: Function 'SendEmail'
Arguments: {"to":"john@example.com","subject":"Meeting Tomorrow",...}

Do you approve this action? (yes/no): yes
✅ Approved

Agent: ✅ Email sent successfully to john@example.com...

--- Practice 2: Structured Output ---
User: Please create a profile for Sarah Johnson...

📋 Structured Output Received:
   Name: Sarah Johnson
   Position: Senior Software Engineer
   Years of Experience: 8
   Department: Engineering

--- Practice 3: Agent Composition (Agent as Function Tool) ---
User: What's the weather like in Paris?
Agent: The weather in Paris is partly cloudy with a high of 18°C...

User: I'm planning a trip to Tokyo. What's the weather like and how much is 100 USD in Japanese Yen?
Agent: Tokyo has sunny weather with 24°C. The exchange rate is 149.50, so 100 USD equals approximately 14,950 JPY...

=== All practices completed successfully! ===
```

## Learning Path

1. **Start with Practice 1:** Understand function tools and the approval pattern
2. **Move to Practice 2:** Learn how to work with structured data
3. **Complete with Practice 3:** Master agent composition and orchestration

## Real-World Applications

- **Approval Pattern:** Financial transactions, data deletion, email campaigns
- **Structured Output:** Data extraction, form filling, API integrations
- **Agent Composition:** Complex workflows, specialized task delegation, multi-domain systems

## Troubleshooting

### Authentication Error
```
Error: Unable to authenticate with Azure
```
**Solution:** Run `az login` to authenticate with Azure CLI

### Model Not Found
```
Error: Deployment 'gpt-4o-mini' not found
```
**Solution:** Update `ModelDeployment` constant to match your deployment name

### Function Not Approved
- This is expected behavior - demonstrates the approval pattern
- Try running again and approve when prompted

## Next Steps

- Explore [Microsoft Agent Framework Documentation](https://learn.microsoft.com/en-us/agent-framework/)
- Try modifying the functions to suit your use cases
- Experiment with different agent compositions
- Add more specialized agents to the orchestrator

## Related Projects

- [AgentFrameworkQuickStart](../AgentFrameworkQuickStart/) - Basic agent introduction
- [terraform/](../terraform/) - Azure OpenAI infrastructure
