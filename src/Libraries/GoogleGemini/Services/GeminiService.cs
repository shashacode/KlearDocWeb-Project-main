using System.Text.Json;
using GoogleGemini.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
#nullable enable
namespace GoogleGemini.Services;

public class GeminiService(IChatCompletionService _chatCompletionService, Kernel _kernel) : IGeminiService
{
    public async Task<string?> CallGeminiAsync(string prompt, string systemPrompt, double temperature = 0.3)
    {

        var history = new ChatHistory();
        // Add a system message that guides the AI to respond in JSON,
        // though ResponseSchema is the primary mechanism.
        history.AddSystemMessage(systemPrompt);
        history.AddUserMessage(prompt);

#pragma warning disable SKEXP0070 // Type is for evaluation purposes only
        var executionSettings = new GeminiPromptExecutionSettings
        {
            Temperature = (float)temperature,
            // MaxTokens = 4096 // Adjust if needed, Gemini Pro 1.5 has large context
        };
#pragma warning restore SKEXP0070

        try
        {
            var result = await _chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings: executionSettings,
                kernel: _kernel);

            if (string.IsNullOrWhiteSpace(result?.Content))
            {
                System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync: Received null or empty content from AI.");
                return null;
            }
            // System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync ({typeof(T).Name}) Raw Response: {result.Content}");
            return result.Content; // Return the raw content as a string
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in CallGeminiWithSchemaAsync: {ex.Message}");
            // Consider re-throwing or specific error handling for critical failures
            // e.g., if (ex.Message.Contains("Content blocked")) throw new Exception("Content blocked by AI.", ex);
            throw new Exception("An error occurred while calling Gemini.", ex);
        }
    }

    public async Task<T?> CallGeminiWithSchemaAsync<T>(string prompt, double temperature = 0.3) where T : class
    {
        var history = new ChatHistory();
        // Add a system message that guides the AI to respond in JSON,
        // though ResponseSchema is the primary mechanism.
        history.AddSystemMessage("You are an AI assistant. Respond STRICTLY in the requested JSON format matching the provided schema.");
        history.AddUserMessage(prompt);

#pragma warning disable SKEXP0070 // Type is for evaluation purposes only
        var executionSettings = new GeminiPromptExecutionSettings
        {
            ResponseSchema = typeof(T),
            ResponseMimeType = "application/json",
            Temperature = (float)temperature,
            // MaxTokens = 4096 // Adjust if needed, Gemini Pro 1.5 has large context
        };
#pragma warning restore SKEXP0070

        try
        {
            var result = await _chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings: executionSettings,
                kernel: _kernel);

            if (string.IsNullOrWhiteSpace(result?.Content))
            {
                System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync ({typeof(T).Name}): Received null or empty content from AI.");
                return null;
            }
            // System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync ({typeof(T).Name}) Raw Response: {result.Content}");
            return JsonSerializer.Deserialize<T>(result.Content /*, _jsonSerializerOptions */); // Use options if defined
        }
        catch (JsonException jsonEx)
        {
            System.Diagnostics.Debug.WriteLine($"JSON Deserialization Error in CallGeminiWithSchemaAsync ({typeof(T).Name}): {jsonEx.Message}");
            // Optionally log result.Content if available
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in CallGeminiWithSchemaAsync ({typeof(T).Name}): {ex.Message}");
            // Consider re-throwing or specific error handling for critical failures
            // e.g., if (ex.Message.Contains("Content blocked")) throw new Exception("Content blocked by AI.", ex);
            throw new Exception("An error occurred while calling Gemini.", ex);
        }
    }

    public async Task<T?> CallGeminiWithSchemaAsync<T>(string prompt, string systemPrompt, double temperature = 0.3) where T : class
    {

        var history = new ChatHistory();
        // Add a system message that guides the AI to respond in JSON,
        // though ResponseSchema is the primary mechanism.
        history.AddSystemMessage(systemPrompt);
        history.AddUserMessage(prompt);

#pragma warning disable SKEXP0070 // Type is for evaluation purposes only
        var executionSettings = new GeminiPromptExecutionSettings
        {
            ResponseSchema = typeof(T),
            ResponseMimeType = "application/json",
            Temperature = (float)temperature,
            // MaxTokens = 4096 // Adjust if needed, Gemini Pro 1.5 has large context
        };
#pragma warning restore SKEXP0070

        try
        {
            var result = await _chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings: executionSettings,
                kernel: _kernel);

            if (string.IsNullOrWhiteSpace(result?.Content))
            {
                System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync ({typeof(T).Name}): Received null or empty content from AI.");
                return null;
            }
            // System.Diagnostics.Debug.WriteLine($"CallGeminiWithSchemaAsync ({typeof(T).Name}) Raw Response: {result.Content}");
            return JsonSerializer.Deserialize<T>(result.Content /*, _jsonSerializerOptions */); // Use options if defined
        }
        catch (JsonException jsonEx)
        {
            System.Diagnostics.Debug.WriteLine($"JSON Deserialization Error in CallGeminiWithSchemaAsync ({typeof(T).Name}): {jsonEx.Message}");
            // Optionally log result.Content if available
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in CallGeminiWithSchemaAsync ({typeof(T).Name}): {ex.Message}");
            // Consider re-throwing or specific error handling for critical failures
            // e.g., if (ex.Message.Contains("Content blocked")) throw new Exception("Content blocked by AI.", ex);
            throw new Exception("An error occurred while calling Gemini.", ex);
        }
    }
}
