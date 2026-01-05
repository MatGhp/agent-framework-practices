using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.OpenAI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace AdvancedAgentPractice.Practices
{
    /// <summary>
    /// Practice 3: Agent Composition (Agent as Function Tool)
    /// Tutorial: https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/agent-as-function-tool
    /// 
    /// Demonstrates:
    /// - Creating specialized agents with specific capabilities
    /// - Using .AsAIFunction() to convert agents to tools
    /// - Building orchestrator agents that coordinate sub-agents
    /// - Implementing multi-agent workflows
    /// </summary>
    public static class Practice03_AgentComposition
    {
        public static async Task RunAsync(string azureOpenAIEndpoint, string modelDeployment)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("Practice 3: Agent Composition");
            Console.WriteLine("========================================\n");

            // Initialize Azure OpenAI client
            var client = new Azure.AI.OpenAI.AzureOpenAIClient(
                new Uri(azureOpenAIEndpoint),
                new AzureCliCredential());

            var chatClient = client.GetChatClient(modelDeployment);

            // Create a specialized weather agent with function tools
            AIAgent weatherAgent = chatClient.CreateAIAgent(
                instructions: "You answer questions about the weather. Always provide temperature in Celsius.",
                name: "WeatherAgent",
                description: "A specialized agent that answers questions about the weather.",
                tools: [AIFunctionFactory.Create(GetWeather)]);

            // Create a specialized finance agent with function tools
            AIAgent financeAgent = chatClient.CreateAIAgent(
                instructions: "You answer questions about currency exchange rates and financial calculations.",
                name: "FinanceAgent",
                description: "A specialized agent that handles financial queries and currency conversions.",
                tools: [AIFunctionFactory.Create(GetExchangeRate)]);

            // Create a main orchestrator agent that uses specialized agents as tools
            AIAgent mainAgent = chatClient.CreateAIAgent(
                instructions: "You are a helpful travel assistant that provides weather and financial information. " +
                            "Use the WeatherAgent for weather queries and FinanceAgent for currency questions. " +
                            "Provide comprehensive travel advice.",
                tools: [weatherAgent.AsAIFunction(), financeAgent.AsAIFunction()]);

            // Test the orchestrator with queries requiring multiple agents
            string[] queries = [
                "What's the weather like in Paris?",
                "What's the exchange rate from USD to EUR?",
                "I'm planning a trip to Tokyo. What's the weather like and how much is 100 USD in Japanese Yen?"
            ];

            foreach (var query in queries)
            {
                Console.WriteLine($"\nUser: {query}");
                var response = await mainAgent.RunAsync(query);
                Console.WriteLine($"Agent: {response}");
            }

            Console.WriteLine("\n✅ Practice 3 completed!\n");
        }

        [Description("Get the current weather for a given location.")]
        static string GetWeather([Description("The location to get the weather for.")] string location)
        {
            // Simulate weather API
            var weatherData = new Dictionary<string, string>
            {
                ["Paris"] = "partly cloudy with a high of 18°C and light winds",
                ["Tokyo"] = "sunny with a high of 24°C and clear skies",
                ["London"] = "rainy with a high of 12°C and heavy fog",
                ["New York"] = "clear with a high of 20°C and moderate winds"
            };

            return weatherData.ContainsKey(location)
                ? $"The weather in {location} is {weatherData[location]}."
                : $"The weather in {location} is partly cloudy with a high of 15°C.";
        }

        [Description("Get the current exchange rate between two currencies.")]
        static string GetExchangeRate(
            [Description("The source currency code (e.g., USD).")] string fromCurrency,
            [Description("The target currency code (e.g., EUR).")] string toCurrency)
        {
            // Simulate exchange rate API
            var rates = new Dictionary<string, double>
            {
                ["USD-EUR"] = 0.92,
                ["USD-JPY"] = 149.50,
                ["USD-GBP"] = 0.79,
                ["EUR-USD"] = 1.09,
                ["EUR-JPY"] = 162.50,
                ["GBP-USD"] = 1.27
            };

            string key = $"{fromCurrency}-{toCurrency}";
            if (rates.ContainsKey(key))
            {
                return $"The current exchange rate from {fromCurrency} to {toCurrency} is {rates[key]:F2}.";
            }

            return $"Exchange rate not available for {fromCurrency} to {toCurrency}.";
        }
    }
}
