
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Agents;
using System.Text.RegularExpressions;
using NL2SQL.Models;
using Azure;
using NL2SQL.Service.Agents;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using System.Security.AccessControl;
using System;

namespace NL2SQL.Service
{
    public class SemanticKernelService
    {
        //private readonly Kernel _kernel;
        private readonly KernelFunction _sqlFunction;
        private readonly KernelFunction _sqltoNLFunction;
        private readonly IConfiguration _configuration;

        public SemanticKernelService(IConfiguration config)
        {
            _configuration = config;
            //_kernel = Kernel.CreateBuilder()
            //.AddAzureOpenAIChatCompletion(
            //    deploymentName: config["AzureOpenAI:Deployment"],
            //    endpoint: config["AzureOpenAI:Endpoint"],
            //    apiKey: config["AzureOpenAI:ApiKey"])
            //.Build();

            //// Load semantic function from prompt file
            //var plugin = _kernel.CreatePluginFromPromptDirectory("Prompts/sqlgenerate");
            //_sqlFunction = plugin["skprompt"]; // matches file name

            //var nlplugin = _kernel.CreatePluginFromPromptDirectory("Prompts/nlgenerate");
            //_sqltoNLFunction = nlplugin["skprompt"]; // matches file name
        }

        public async Task<string> GenerateSqlFromNLAsync(SQLRequestDTO req)
        {

            var generatedQuery = string.Empty;

            ChatCompletionAgent sqlGeneratorAgent = new SQLGeneratorAgent(_configuration).Create();

            var prompt = NL2SQL.Prompts.NL2SQL.GetNL2SQLPrompt(req.Prompt, req.AppContext);

            ChatHistoryAgentThread agentThread = new();
            var message = new ChatMessageContent(AuthorRole.User, prompt);

            await foreach (ChatMessageContent response in sqlGeneratorAgent.InvokeAsync(message, agentThread))
            {
                generatedQuery = response.Content ?? string.Empty;
                Console.WriteLine($"{response.Content}");
            }

            //generatedQuery = await _kernel.InvokeAsync(_sqlFunction, new KernelArguments
            //{
            //    ["input"] = req.Prompt,
            //    ["appContextDetails"] = req.AppContext
            //});

            var data = generatedQuery.ToString().Trim().SanitizeSql();

            //only select command
            if (!IsSelectQuery(data))
            {
                throw new InvalidOperationException("Only SELECT statements are allowed.");
            }
            return data;


        }

        public async Task<string> GenerateSqlToNLAsync(SQLRequestDTO req,string json)
        {

            var nlResponse = string.Empty;

            ChatCompletionAgent resultParserAgent = new ResultParserAgent(_configuration).Create();

            var prompt = NL2SQL.Prompts.NL2SQL.GetSQL2NLPrompt(req.Prompt, json, req.AppContext);

            ChatHistoryAgentThread agentThread = new();
            var message = new ChatMessageContent(AuthorRole.User, prompt);

            await foreach (ChatMessageContent response in resultParserAgent.InvokeAsync(message, agentThread))
            {
                nlResponse = response.Content ?? string.Empty;
                Console.WriteLine($"{response.Content}");
            }

            //var result = await _kernel.InvokeAsync(_sqltoNLFunction, new KernelArguments
            //{
            //    ["resultJson"] = json,
            //    ["input"] = req.Prompt,
            //    ["appContextDetails"] = req.AppContext
            //});

            var data = nlResponse.ToString().SanitizeMarkdown();
           
            return data;


        }
        private static bool IsSelectQuery(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
                return false;

            if(sql.ToLower().Contains("insert") 
                || sql.ToLower().Contains("update") 
                || sql.ToLower().Contains("delete")
                || sql.ToLower().Contains("truncate")
                || sql.ToLower().Contains("drop")
                || sql.ToLower().Contains("create")
                )
                return false;

            var trimmed = sql.TrimStart().ToUpper();
            return Regex.IsMatch(trimmed, @"^SELECT\b", RegexOptions.IgnoreCase);
        }

    }
}
