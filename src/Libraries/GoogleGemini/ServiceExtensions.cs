
using GoogleGemini.Interfaces;
using GoogleGemini.Models;
using GoogleGemini.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.SemanticKernel;

namespace GoogleGemini
{
    public static class ServiceExtensions
    {
        public static void AddGeminiServices(this IServiceCollection services, IConfiguration config)
        {

            #region Services
            services.AddTransient<IFaceCompareService, FaceCompareService>();
            #endregion
            var geminiSecreteFromConfig = config.GetSection("GeminiSecrete").Get<GeminiSecrete>();
            var geminiSecrete = new GeminiSecrete
            {
                ApiKey = geminiSecreteFromConfig?.ApiKey ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY"),
                ApiModel = geminiSecreteFromConfig?.ApiModel ?? Environment.GetEnvironmentVariable("GEMINI_API_MODEL")
            };

            if (geminiSecrete.ApiKey == null || geminiSecrete.ApiModel == null)
            {
                throw new Exception("Gemini API key or model is not set. Please set the GEMINI_API_KEY and GEMINI_API_MODEL environment variables.");
            }
            services.Configure<GeminiSecrete>(options =>
            {
                options.ApiKey = geminiSecrete.ApiKey;
                options.ApiModel = geminiSecrete.ApiModel;
            });

        }
    }
}
