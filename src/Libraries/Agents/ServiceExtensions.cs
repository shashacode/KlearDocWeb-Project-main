using System.Text.Json;
using Agents.Interfaces;
using Agents.Models;
using Agents.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace GoogleGemini
{
    public static class ServiceExtensions
    {
        public static void AddAgentServices(this IServiceCollection services, IConfiguration config)
        {

            var key = Environment.GetEnvironmentVariable("OpenAIKey");

            var openAISecreteFromConfig = config.GetSection("OpenAI").Get<OpenAiSecret>();
            if (openAISecreteFromConfig == null || openAISecreteFromConfig.ApiModel == null || openAISecreteFromConfig.ApiEndpoint == null)
            {
                throw new Exception("OpenAI API key or model is not set. Please set the OPENAI_API_KEY and OPENAI_API_MODEL environment variables.");
            }
            openAISecreteFromConfig.ApiKey = key ?? openAISecreteFromConfig.ApiKey;

            services.AddAzureOpenAIChatCompletion(openAISecreteFromConfig.ApiModel, openAISecreteFromConfig.ApiEndpoint, openAISecreteFromConfig.ApiKey);
            // Finally, create the Kernel service with the service provider and plugin collection
            services.AddTransient((serviceProvider) =>
            {
                // KernelPluginCollection pluginCollection = serviceProvider.GetRequiredService<KernelPluginCollection>();
                return new Kernel(serviceProvider);
            });
            services.AddScoped<IDocumentVerificationAgentService, DocumentVerificationAgentService>();
            services.AddScoped<IImageUploadService, ImageUploadService>();
        }
    }
}
