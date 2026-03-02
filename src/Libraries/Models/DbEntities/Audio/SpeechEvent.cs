#nullable enable
// AIQAInterviewer/Models/Audio/SpeechEvent.cs
using System.Text.Json.Serialization;
using System.ComponentModel;

namespace Models.DbEntities.Audio;

public class SpeechEvent
{
    [Description("Type of speech event.")]
    [JsonPropertyName("type")]
    public required SpeechEventType Type { get; set; }

    [Description("Start time of the event in seconds.")]
    [JsonPropertyName("startTime")]
    public required double StartTime { get; set; }

    [Description("End time of the event in seconds.")]
    [JsonPropertyName("endTime")]
    public required double EndTime { get; set; }

    [Description("Duration of the event in seconds.")]
    [JsonPropertyName("duration")]
    public required double Duration { get; set; }

    [Description("Optional description of the event (e.g., 'long pause', 'cough').")]
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}