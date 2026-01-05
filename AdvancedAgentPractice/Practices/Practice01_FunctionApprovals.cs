using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.OpenAI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

namespace AdvancedAgentPractice.Practices
{
    /// <summary>
    /// Practice 1: Function Tools with Human-in-the-Loop Approvals
    /// Tutorial: https://learn.microsoft.com/en-us/agent-framework/tutorials/agents/function-tools-approvals
    /// 
    /// Demonstrates:
    /// - Creating approval-required function tools
    /// - Handling FunctionApprovalRequestContent
    /// - Implementing human-in-the-loop pattern
    /// </summary>
    public static class Practice01_FunctionApprovals
    {
        public static async Task RunAsync(string azureOpenAIEndpoint, string modelDeployment)
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("Practice 1: Function Tools with Approvals");
            Console.WriteLine("========================================\n");

            // Initialize Azure OpenAI client
            var client = new Azure.AI.OpenAI.AzureOpenAIClient(
                new Uri(azureOpenAIEndpoint),
                new AzureCliCredential());

            var chatClient = client.GetChatClient(modelDeployment);

            // Create approval-required function tool
            #pragma warning disable MEAI001 // Type is for evaluation purposes only
            AIFunction sendEmailFunction = AIFunctionFactory.Create(SendEmail);
            AIFunction approvalRequiredEmailFunction = new ApprovalRequiredAIFunction(sendEmailFunction);
            #pragma warning restore MEAI001

            // Create agent with approval-required tool
            AIAgent agent = chatClient.CreateAIAgent(
                instructions: "You are a helpful email assistant. Help users compose and send emails.",
                tools: [approvalRequiredEmailFunction]);

            AgentThread thread = agent.GetNewThread();

            // Run agent with a request that requires approval
            Console.WriteLine("User: Send an email to john@example.com with subject 'Meeting Tomorrow' " +
                            "and message 'Let's meet at 10 AM to discuss the project.'");

            AgentRunResponse response = await agent.RunAsync(
                "Send an email to john@example.com with subject 'Meeting Tomorrow' " +
                "and message 'Let's meet at 10 AM to discuss the project.'",
                thread);

            // Check for approval requests
            #pragma warning disable MEAI001 // Type is for evaluation purposes only
            var functionApprovalRequests = response.Messages
                .SelectMany(x => x.Contents)
                .OfType<FunctionApprovalRequestContent>()
                .ToList();
            #pragma warning restore MEAI001

            if (functionApprovalRequests.Any())
            {
                var requestContent = functionApprovalRequests.First();
                Console.WriteLine($"\n⚠️  Approval Required: Function '{requestContent.FunctionCall.Name}'");
                Console.WriteLine($"Arguments: {requestContent.FunctionCall.Arguments}");

                // Get user approval
                Console.Write("\nDo you approve this action? (yes/no): ");
                string? userInput = Console.ReadLine();
                bool approved = userInput?.ToLower() == "yes";

                Console.WriteLine(approved ? "✅ Approved" : "❌ Rejected");

                // Send approval response back to agent
                var approvalMessage = new Microsoft.Extensions.AI.ChatMessage(
                    Microsoft.Extensions.AI.ChatRole.User,
                    [requestContent.CreateResponse(approved)]);

                var finalResponse = await agent.RunAsync(approvalMessage, thread);
                Console.WriteLine($"\nAgent: {finalResponse}");
            }
            else
            {
                Console.WriteLine($"Agent: {response}");
            }

            Console.WriteLine("\n✅ Practice 1 completed!\n");
        }

        [Description("Send an email to the specified recipient.")]
        static string SendEmail(
            [Description("The recipient email address.")] string to,
            [Description("The email subject.")] string subject,
            [Description("The email message body.")] string message)
        {
            // Simulate sending email
            return $"✅ Email sent successfully to {to} with subject '{subject}'";
        }
    }
}
