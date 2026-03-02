using System.Text.Json;
using GoogleGemini.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using Models.DbEntities.Audio;

namespace GoogleGemini.Models;

public class AudioTranscriptionService : IAudioTranscriptionService
{
    private readonly IChatCompletionService _chatCompletionService;
    private readonly Kernel _kernel;
    // It's important to use IHttpClientFactory in production, but for simplicity here, direct HttpClient.
    // If using IHttpClientFactory, inject it and create a named or typed client.
    public AudioTranscriptionService(
        IChatCompletionService chatCompletionService,
        Kernel kernel
     )
    {
        _chatCompletionService = chatCompletionService;
        _kernel = kernel;
    }

    public async Task<RichTranscription?> TranscribeAudioWithRichFeaturesAsync(
        byte[] audioData,
        string mimeType,
        string? contextPrompt = null)
    {
        try
        {
            // uploadedFile = await UploadAudioAsync(audioData, mimeType);
            // if (uploadedFile == null)
            // {
            //     System.Diagnostics.Debug.WriteLine("Audio file upload failed.");
            //     return null;
            // }

            var textPrompt = $$"""
            You are an advanced speech-to-text engine. Your task is to transcribe the provided audio AND extract detailed speech features.
            Provide the output STRICTLY in JSON format matching the defined schema.

            {{(string.IsNullOrWhiteSpace(contextPrompt) ? "" : $"Context for this audio: {contextPrompt}\n")}}
            Output Requirements:
            1.  **fullTranscript**: A clean, human-readable version of the speech.
            2.  **timedWords**: An array of objects, one for each spoken word.
                *   "word": The word itself.
                *   "startTime": Estimated start time of the word in seconds (e.g., 1.23). Ensure this is a number.
                *   "endTime": Estimated end time of the word in seconds (e.g., 1.50). Ensure this is a number.
                *   "isFiller": Boolean, true if the word is a common filler (e.g., "um", "uh", "like", "you know" when used as a filler).
            3.  **speechEvents**: An array for non-lexical events.
                *   "type": One of ["Pause", "HesitationSound", "NonSpeechNoise"].
                *   "startTime": Event start time in seconds. Ensure this is a number.
                *   "endTime": Event end time in seconds. Ensure this is a number.
                *   "duration": Event duration in seconds. Ensure this is a number.
                *   "description" (optional): e.g., "long pause", "short cough".

            Prioritize accuracy for both the transcript and the feature extraction.
            If precise timings are difficult for certain words or events, provide 'null' for startTime/endTime but still include the word/event if identifiable.
            Identify filler words accurately. Mark significant pauses (e.g., > 0.5 seconds) clearly.
            All time values (startTime, endTime, duration) should be numbers representing seconds (e.g., 1.2, 0.75).

            JSON Output:
            """;

            var chatHistory = new ChatHistory();

            // For Gemini, the file data part is often constructed with the URI.
            // Semantic Kernel's Gemini connector should handle conversion of these parts.
            // We add the file URI as a part, and then the text prompt.
            // Option 1: Using specific content types if SK supports them well for Gemini audio.
            // userMessage.Items.Add(new AudioContent(new Uri(uploadedFile.Uri), uploadedFile.MimeType)); // If AudioContent exists and is supported

            // Option 2: Using a generic UriContent or constructing the parts as Gemini expects them if SK doesn't abstract it fully.
            // Gemini typically expects a "parts" array in its direct API call, one for fileData, one for text.
            // With SK, we represent this as a single ChatMessageContent with multiple Items.
            // The Gemini connector for SK needs to translate this list of items into the correct "parts" array.
            // A common way to represent a file is through a special `FileDataPart` or similar.
            // Let's assume UriContent is the way, or the connector can infer from a standard URI.

            // For Gemini API, a `fileData` part is typically:
            // { "fileData": { "mimeType": "...", "fileUri": "..." } }
            // How SK translates KernelContent to this is connector-specific.
            // Let's use a TextContent for the URI, as a simple approach if direct UriContent isn't mapping.
            // This assumes the Gemini SK connector can pick up on the URI in the text and associate it with the previously uploaded file for the model's context.
            // However, the more robust way is that SK has a specific KernelContent type or the Gemini connector directly supports `UriContent` for this.

            // Given the JS example `createFileDataPart(uploadedFile.uri, uploadedFile.mimeType)`,
            // this likely creates a specific object structure.
            // If SK's Gemini connector doesn't automatically form this `FileDataPart` from `UriContent`,
            // we might need a more direct approach or a custom KernelContent type.

            // Let's try adding parts that Semantic Kernel's Gemini connector might understand:
            // A common pattern for multimodal with SK is to use specific content types.
            // If `UriContent` is not directly supported for generic files in the way Gemini needs,
            // we might need to use a specific mechanism provided by the `Microsoft.SemanticKernel.Connectors.Google`
            // package or construct the request more manually.

            // The Gemini SDK itself uses Part.fromGenerativeFile(uri).
            // In SK, this implies the connector should translate a file representation.
            // Let's use `BinaryContent` if we pass bytes directly, or `UriContent` if URI.
            // For pre-uploaded files, `UriContent` is appropriate.
            // Actual support depends on the connector version.
            chatHistory.AddSystemMessage(textPrompt);
            // Create a chat message with the file reference
#pragma warning disable SKEXP0110 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
#pragma warning disable SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            var chatMessage = new ChatMessageContent(
    AuthorRole.User,
    items: [
     new  AudioContent(audioData, mimeType)
    ]
);
#pragma warning restore SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            chatHistory.Add(chatMessage);
#pragma warning restore SKEXP0110 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.




#pragma warning disable SKEXP0070 // Type is for evaluation purposes only
            var executionSettings = new GeminiPromptExecutionSettings
            {
                ResponseSchema = typeof(RichTranscription),
                ResponseMimeType = "application/json",
                Temperature = 0.1f,
                MaxTokens = 4096 // Generous for potentially long transcriptions with rich data
            };
#pragma warning restore SKEXP0070

            var result = await _chatCompletionService.GetChatMessageContentAsync(
                chatHistory,
                executionSettings: executionSettings,
                kernel: _kernel);

            if (string.IsNullOrWhiteSpace(result?.Content))
            {
                System.Diagnostics.Debug.WriteLine("Rich transcription returned empty content.");
                return null;
            }

            try
            {
                //System.Diagnostics.Debug.WriteLine($"Raw Rich Transcription JSON: {result.Content}");
                return JsonSerializer.Deserialize<RichTranscription>(result.Content);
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
                        return JsonSerializer.Deserialize<RichTranscription>(extractedJson);
                    }
                    catch (JsonException innerEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to parse extracted rich transcription JSON: {innerEx.Message}.");
                    }
                }
                return null;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error during rich transcription: {ex.Message}");
            // Log the full exception details in a real application
            return null;
        }

    }
}

// Helper class for JSON extraction (if not already available)
public static class JsonUtils
{
    public static string? ExtractJsonSafely(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        // Find the first '{' and the last '}'
        int firstBrace = text.IndexOf('{');
        int lastBrace = text.LastIndexOf('}');

        if (firstBrace != -1 && lastBrace != -1 && lastBrace > firstBrace)
        {
            return text.Substring(firstBrace, lastBrace - firstBrace + 1);
        }

        // Find the first '[' and the last ']' for arrays
        int firstBracket = text.IndexOf('[');
        int lastBracket = text.LastIndexOf(']');

        if (firstBracket != -1 && lastBracket != -1 && lastBracket > firstBracket)
        {
            return text.Substring(firstBracket, lastBracket - firstBracket + 1);
        }
        return null;
    }
}
