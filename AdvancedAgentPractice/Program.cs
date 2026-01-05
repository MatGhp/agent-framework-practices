using System.ClientModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI.DevUI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Extensions.AI;
using OpenAI;
using AdvancedAgentPractice;

var builder = WebApplication.CreateBuilder(args);

// Load configuration
var configuration = builder.Configuration;
var settings = new AzureOpenAISettings();
configuration.GetSection("AzureOpenAI").Bind(settings);

// Validate configuration
if (!settings.IsValid())
{
    Console.WriteLine("⚠️  Warning: Azure OpenAI settings are missing or incomplete.");
    Console.WriteLine($"   Endpoint: {(string.IsNullOrWhiteSpace(settings.Endpoint) ? "(not set)" : settings.Endpoint)}");
    Console.WriteLine($"   ModelDeployment: {(string.IsNullOrWhiteSpace(settings.ModelDeployment) ? "(not set)" : settings.ModelDeployment)}");
    Console.WriteLine("   Please configure settings in appsettings.json or user secrets.");
}

// Create Azure OpenAI client using Azure CLI authentication
var credential = new AzureCliCredential();
var openAIClient = new AzureOpenAIClient(new Uri(settings.Endpoint), credential);
var chatClient = openAIClient.GetChatClient(settings.ModelDeployment);

// Register the chat client with dependency injection
builder.Services.AddChatClient(chatClient.AsIChatClient());

// Register AI agents - we'll create three separate agents for each practice
builder.AddAIAgent(
    "FunctionApprovalsAgent",
    "You are a helpful email assistant. When sending emails, you must get approval from the user before proceeding."
);

builder.AddAIAgent(
    "StructuredOutputAgent",
    "You are an HR assistant that extracts structured employee information from natural language descriptions."
);

builder.AddAIAgent(
    "AgentCompositionAgent", 
    "You are a helpful assistant that can check weather and currency exchange rates. Use the appropriate tools to answer user questions."
);

// Add OpenAI responses and conversations support
builder.Services.AddOpenAIResponses();
builder.Services.AddOpenAIConversations();

var app = builder.Build();

// Configure HTTP request pipeline
app.UseHttpsRedirection();

// Map OpenAI-compatible endpoints
app.MapOpenAIResponses();
app.MapOpenAIConversations();

// Map DevUI
app.MapDevUI();

// Redirect root to DevUI
app.MapGet("/", () => Results.Redirect("/devui/"));

app.Logger.LogInformation("🚀 DevUI available at: http://localhost:{Port}/devui/", app.Urls.FirstOrDefault()?.Split(':').Last()?.TrimEnd('/') ?? "5000");
app.Logger.LogInformation("📍 Azure OpenAI Endpoint: {Endpoint}", settings.Endpoint);
app.Logger.LogInformation("🤖 Model Deployment: {Model}", settings.ModelDeployment);

app.Run();
