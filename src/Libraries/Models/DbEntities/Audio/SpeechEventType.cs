#nullable enable
// AIQAInterviewer/Models/Audio/SpeechEventType.cs
using System.Text.Json.Serialization;

namespace Models.DbEntities.Audio;

[JsonConverter(typeof(JsonStringEnumConverter))] // Ensure enums are serialized as strings
public enum SpeechEventType
{
    Pause,
    HesitationSound,
    NonSpeechNoise
}