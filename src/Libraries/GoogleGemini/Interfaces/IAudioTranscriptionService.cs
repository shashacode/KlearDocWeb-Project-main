using System;
using Models.DbEntities.Audio;

namespace GoogleGemini.Interfaces;

public interface IAudioTranscriptionService
{
    /// <summary>
    /// Transcribes the given audio data using Gemini, aiming to extract rich features.
    /// </summary>
    /// <param name="audioData">The byte array of the audio file.</param>
    /// <param name="mimeType">The MIME type of the audio file (e.g., "audio/webm", "audio/wav").</param>
    /// <param name="contextPrompt">Optional contextual information to aid transcription accuracy.</param>
    /// <returns>A <see cref="RichTranscription"/> object containing the transcript and speech features, or null if transcription fails.</returns>
    Task<RichTranscription?> TranscribeAudioWithRichFeaturesAsync(
        byte[] audioData,
        string mimeType,
        string? contextPrompt = null);
}
