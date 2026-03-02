namespace GoogleGemini.Interfaces;

public interface IGeminiService
{
    Task<T?> CallGeminiWithSchemaAsync<T>(string prompt, double temperature = 0.3) where T : class;
    Task<T?> CallGeminiWithSchemaAsync<T>(string prompt, string systemPrompt, double temperature = 0.3) where T : class;
    Task<string?> CallGeminiAsync(string prompt, string systemPrompt, double temperature = 0.3);
}
