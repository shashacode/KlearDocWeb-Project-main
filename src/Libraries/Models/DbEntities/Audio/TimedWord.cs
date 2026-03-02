// AIQAInterviewer/Models/Audio/TimedWord.cs
using System.Text.Json.Serialization;
using System.ComponentModel;

namespace Models.DbEntities.Audio;

public class TimedWord
{
    [Description("The transcribed word.")]
    [JsonPropertyName("word")]
    public required string Word { get; set; }

    // [Description("Estimated start time of the word in seconds from the beginning of the audio.")]
    // [JsonPropertyName("startTime")]
    // public double? StartTime { get; set; }

    // [Description("Estimated end time of the word in seconds from the beginning of the audio.")]
    // [JsonPropertyName("endTime")]
    // public double? EndTime { get; set; }

    [Description("Indicates if the word is identified as a common filler word (e.g., 'um', 'uh').")]
    [JsonPropertyName("isFiller")]
    public bool IsFiller { get; set; }
}