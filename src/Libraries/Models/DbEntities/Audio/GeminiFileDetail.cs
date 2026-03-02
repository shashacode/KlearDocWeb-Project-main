// AIQAInterviewer/Models/Audio/GeminiFileDetail.cs
// Represents the 'file' object in the Gemini API response for file uploads.
#nullable enable
using System.Text.Json.Serialization;

namespace Models.DbEntities.Audio;

public class GeminiFileDetail
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("mimeType")]
    public string MimeType { get; set; } = string.Empty;

    [JsonPropertyName("sizeBytes")]
    public string? SizeBytes { get; set; } // API returns as string

    [JsonPropertyName("createTime")]
    public string? CreateTime { get; set; } // Timestamp string

    [JsonPropertyName("updateTime")]
    public string? UpdateTime { get; set; } // Timestamp string

    [JsonPropertyName("expirationTime")]
    public string? ExpirationTime { get; set; } // Timestamp string

    [JsonPropertyName("sha256Hash")]
    public string? Sha256Hash { get; set; }

    [JsonPropertyName("uri")]
    public string Uri { get; set; } = string.Empty;
}