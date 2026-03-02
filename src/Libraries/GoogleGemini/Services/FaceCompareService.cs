using System.ComponentModel;
using System.Text.Json;
using GoogleGemini.Interfaces;
using GoogleGemini.Models;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
#pragma warning disable SKEXP0070

namespace GoogleGemini.Services;

public class FaceCompareService : IFaceCompareService
{
    private readonly IChatCompletionService _chatCompletionService;
    private readonly Kernel _kernel;

    public FaceCompareService(IOptions<GeminiSecrete> geminiSecrete)
    {
        var builder = Kernel.CreateBuilder();
        builder.AddGoogleAIGeminiChatCompletion(
            geminiSecrete.Value.ApiModel,
            geminiSecrete.Value.ApiKey
        );
        // Add builder configuration and services

        _kernel = builder.Build();
        _chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();

    }

    public async Task<double> CompareFacesAsync(byte[] croppedImage, byte[] cameraImage)
    {
        try
        {
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage("Compare the faces in the images and determine if they are the same person.");
            var chatMessage = new ChatMessageContent(
        AuthorRole.User,
        items: [
         new  ImageContent(cameraImage, "image/jpeg"),
     new  ImageContent(croppedImage, "image/png"),
        ]
    );
            chatHistory.Add(chatMessage);
            // Type is for evaluation purposes only
            var executionSettings = new GeminiPromptExecutionSettings
            {
                ResponseSchema = typeof(ImageCompareResult),
                ResponseMimeType = "application/json",
                Temperature = 0.1f,
                MaxTokens = 4096 // Generous for potentially long transcriptions with rich data
            };

            var result = await _chatCompletionService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings: executionSettings,
                kernel: _kernel);

            if (string.IsNullOrWhiteSpace(result?.Content))
            {
                System.Diagnostics.Debug.WriteLine("Received null or empty content from AI.");
                return 0;
            }

            try
            {
                //System.Diagnostics.Debug.WriteLine($"Raw Rich Transcription JSON: {result.Content}");
                var imageCompareResult = JsonSerializer.Deserialize<ImageCompareResult>(result.Content);
                return imageCompareResult.Similarity;
            }
            catch (JsonException jsonEx)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to parse rich transcription JSON: {jsonEx.Message}. Raw content: {result.Content.Substring(0, Math.Min(500, result.Content.Length))}");
                // Attempt to extract JSON if malformed (e.g., extra text before/after)
                var extractedJson = JsonUtils.ExtractJsonSafely(result.Content);
                if (!string.IsNullOrWhiteSpace(extractedJson))
                {
                    try
                    {
                        var imageCompareResult = JsonSerializer.Deserialize<ImageCompareResult>(extractedJson);
                        return imageCompareResult.Similarity;
                    }
                    catch (JsonException innerEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to parse extracted rich transcription JSON: {innerEx.Message}.");
                    }
                }
                return 0;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during rich transcription: {ex.Message}");
            // Log the full exception details in a real application
            return 0;
        }


    }

}
public class ImageCompareResult
{
    [Description("The similarity score between the two images. Result ranges from 0 to 1. The higher the score, the more similar the images are.")]
    public double Similarity { get; set; }
}