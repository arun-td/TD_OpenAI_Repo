using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;

namespace NL2SQL.Service.Agents
{
    internal class ResultParserAgent : BaseAgent
    {
        private readonly IConfiguration _configuration;
        public ResultParserAgent(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }
        protected override string Name() => "QueryResultParserAgent";

        protected override string Instructions() => """
            You will get a REST API response in the below format:
            [
              {
                "name1": "value1",
                "name2": "value2",
              },
              {
                "name1": "value1",
                "name2": "value2",
              }
            ]

             You need to convert this into table format.
             Along with the table also provide a concise 1 line summary of the data in the table based on the objective.
             You should respond in valid markdown format which can be rendered on a chat interface.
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
