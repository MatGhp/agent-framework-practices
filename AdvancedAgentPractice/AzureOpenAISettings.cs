namespace AdvancedAgentPractice
{
    /// <summary>
    /// Configuration settings for Azure OpenAI
    /// </summary>
    public class AzureOpenAISettings
    {
        /// <summary>
        /// Azure OpenAI endpoint (e.g., https://your-resource.openai.azure.com)
        /// </summary>
        public string Endpoint { get; set; } = string.Empty;

        /// <summary>
        /// Model deployment name (e.g., gpt-4o-mini)
        /// </summary>
        public string ModelDeployment { get; set; } = string.Empty;

        /// <summary>
        /// Validates that all required settings are configured
        /// </summary>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Endpoint) &&
                   !string.IsNullOrWhiteSpace(ModelDeployment);
        }
    }
}
