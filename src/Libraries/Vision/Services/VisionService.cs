using System;
using Azure;
using Azure.AI.Vision.ImageAnalysis;
using Microsoft.Extensions.Options;
using Vision.Interfaces;
using Vision.Models;

namespace Vision.Services;

public class VisionService(IOptions<VisionSecret> visionSecret) : IVisionService
{
    private readonly ImageAnalysisClient analysisClient = new(new Uri(visionSecret.Value.VisionEndpoint), new AzureKeyCredential(visionSecret.Value.VisionKey));
    public async Task<ImageAnalysisResult> GetTextFromImage(byte[] imageBytes)
    {
        VisualFeatures visualFeatures =
    VisualFeatures.DenseCaptions |
    VisualFeatures.Objects |
    VisualFeatures.Read |
    VisualFeatures.Tags |
    VisualFeatures.People |
    VisualFeatures.SmartCrops;

        ImageAnalysisOptions options = new ImageAnalysisOptions
        {
            GenderNeutralCaption = true,
            Language = "en",
            SmartCropsAspectRatios = [0.9F, 1.33F]
        };
        BinaryData imageData = BinaryData.FromBytes(imageBytes);
        ImageAnalysisResult result = await analysisClient.AnalyzeAsync(imageData, visualFeatures, options);

        return result;
    }
}
