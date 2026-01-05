using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.OpenAI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace AdvancedAgentPractice.Practices
{
    /// <summary>
    /// Practice 2: Structured Output
    /// Tutorial: https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/structured-output
    /// 
    /// Demonstrates:
    /// - Creating JSON schemas from C# classes
    /// - Configuring agents with ChatResponseFormat
    /// - Deserializing agent responses into typed objects
    /// - Handling structured output in streaming scenarios
    /// </summary>
    public static class Practice02_StructuredOutput
    {
        public static async Task RunAsync(string azureOpenAIEndpoint, string modelDeployment)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("Practice 2: Structured Output");
            Console.WriteLine("========================================\n");

            // Initialize Azure OpenAI client
            var client = new Azure.AI.OpenAI.AzureOpenAIClient(
                new Uri(azureOpenAIEndpoint),
                new AzureCliCredential());

            var chatClient = client.GetChatClient(modelDeployment);

            // Define the output schema using a class
            JsonElement schema = AIJsonUtilities.CreateJsonSchema(typeof(EmployeeInfo));

            // Create chat options with structured output
            Microsoft.Extensions.AI.ChatOptions chatOptions = new()
            {
                ResponseFormat = Microsoft.Extensions.AI.ChatResponseFormat.ForJsonSchema(
                    schema: schema,
                    schemaName: "EmployeeInfo",
                    schemaDescription: "Information about an employee including name, position, years of experience, and department")
            };

            // Create agent with structured output configuration
            AIAgent agent = chatClient.CreateAIAgent(
                instructions: "You are an HR assistant that extracts and structures employee information.",
                name: "HRAssistant");

            // Request structured data
            string userMessage = "Please create a profile for Sarah Johnson, who is a Senior Software Engineer " +
                               "with 8 years of experience working in the Engineering department.";

            Console.WriteLine($"User: {userMessage}");

            var response = await agent.RunAsync(userMessage);

            // Deserialize the structured output
            var employeeInfo = response.Deserialize<EmployeeInfo>(JsonSerializerOptions.Web);

            Console.WriteLine("\n📋 Structured Output Received:");
            Console.WriteLine($"   Name: {employeeInfo.Name}");
            Console.WriteLine($"   Position: {employeeInfo.Position}");
            Console.WriteLine($"   Years of Experience: {employeeInfo.YearsOfExperience}");
            Console.WriteLine($"   Department: {employeeInfo.Department}");

            // Demonstrate streaming with structured output
            Console.WriteLine("\n--- Testing Streaming with Structured Output ---");
            Console.Write("Streaming response...");

            var updates = agent.RunStreamingAsync(
                "Create a profile for Michael Chen, Lead Data Scientist with 10 years experience in the AI Research department.");

            var streamedResponse = await updates.ToAgentRunResponseAsync();
            var streamedEmployee = streamedResponse.Deserialize<EmployeeInfo>(JsonSerializerOptions.Web);

            Console.WriteLine(" Done!\n");
            Console.WriteLine($"📋 Streamed Structured Output:");
            Console.WriteLine($"   Name: {streamedEmployee.Name}");
            Console.WriteLine($"   Position: {streamedEmployee.Position}");
            Console.WriteLine($"   Years of Experience: {streamedEmployee.YearsOfExperience}");
            Console.WriteLine($"   Department: {streamedEmployee.Department}");

            Console.WriteLine("\n✅ Practice 2 completed!\n");
        }

        /// <summary>
        /// Defines the structure for employee information output.
        /// </summary>
        public class EmployeeInfo
        {
            [JsonPropertyName("name")]
            public string? Name { get; set; }

            [JsonPropertyName("position")]
            public string? Position { get; set; }

            [JsonPropertyName("years_of_experience")]
            public int? YearsOfExperience { get; set; }

            [JsonPropertyName("department")]
            public string? Department { get; set; }
        }
    }
}
