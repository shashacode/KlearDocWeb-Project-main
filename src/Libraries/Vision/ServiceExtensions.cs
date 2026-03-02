

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vision.Interfaces;
using Vision.Models;
using Vision.Services;

namespace GoogleGemini
{
    public static class ServiceExtensions
    {
        public static void AddVisionServices(this IServiceCollection services, IConfiguration config)
        {
            var key = Environment.GetEnvironmentVariable("VisionKey");
            var visionFromConfig = config.GetSection("Vision").Get<VisionSecret>();


            services.Configure<VisionSecret>(options =>
            {
                options.VisionKey = key ?? visionFromConfig.VisionKey;
                options.VisionEndpoint = visionFromConfig.VisionEndpoint;
            });
            services.AddScoped<IVisionService, VisionService>();
        }
    }
}
