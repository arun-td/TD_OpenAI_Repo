using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;

namespace NL2SQL.Service.Agents
{
    internal class SQLGeneratorAgent : BaseAgent
    {
        private readonly IConfiguration _configuration;
        public SQLGeneratorAgent(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }
        protected override string Name() => "SQLGeneratorAgent";

        protected override string Instructions() => """
            You are an expert at writing SQL queries for a given Natural Language description of the OBJECTIVE. 
            The output must be a SQL SELECT query that achieves the OBJECTIVE.
            The SQL must be compatible with Azure SQL Database.
            You should use the application context as filter conditions wherever applicable.            
            You only respond in SQL and do not add any other explanation.
            If you are not able to respond based on the provided context then you return empty string.
            """
        ;

        protected override Kernel Kernel()
        {
            IKernelBuilder kernelBuilder = Microsoft.SemanticKernel.Kernel.CreateBuilder();

            kernelBuilder.Services.AddSingleton(_configuration);

            kernelBuilder.AddAzureOpenAIChatCompletion(
                deploymentName: _configuration["AzureOpenAI:Deployment"] ?? string.Empty,
                endpoint: _configuration["AzureOpenAI:Endpoint"] ?? string.Empty,
                apiKey: _configuration["AzureOpenAI:ApiKey"] ?? string.Empty);

            Kernel kernel = kernelBuilder.Build();
            return kernel;
        }

        protected override KernelArguments Arguments()
        => new KernelArguments(
                        new OpenAIPromptExecutionSettings()
                        {
                            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                        });


    }
}
