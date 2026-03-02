// AIQAInterviewer/Models/Audio/GeminiFileApiResponse.cs
// Represents the full API response when a file is uploaded.
using System.Text.Json.Serialization;

namespace Models.DbEntities.Audio;

public class GeminiFileApiResponse
{
    [JsonPropertyName("file")]
    public required GeminiFileDetail File { get; set; }
}