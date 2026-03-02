#nullable enable
// AIQAInterviewer/Models/Audio/RichTranscription.cs
using System.Text.Json.Serialization;
using System.ComponentModel;
using System.Collections.Generic;

namespace Models.DbEntities.Audio;

public class RichTranscription
{
    [Description("The clean, human-readable full transcript of the audio.")]
    [JsonPropertyName("fullTranscript")]
    public required string FullTranscript { get; set; }

    [Description("An array of objects, providing word-level details including timing and filler identification.")]
    [JsonPropertyName("timedWords")]
    public required List<TimedWord> TimedWords { get; set; } = [];

    [Description("An array of objects detailing non-lexical speech events like pauses and non-speech noises.")]
    [JsonPropertyName("speechEvents")]
    public required List<SpeechEvent> SpeechEvents { get; set; } = [];
}