// AIQAInterviewer/Models/Audio/UploadedFileInfo.cs
namespace Models.DbEntities.Audio;

public class UploadedFileInfo
{
    /// <summary>
    /// The resource name of the file, e.g., "files/xxxxxxxx". Used for deletion.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// The URI of the uploaded file, usable in Gemini API calls.
    /// </summary>
    public required string Uri { get; set; }

    /// <summary>
    /// The MIME type of the uploaded file.
    /// </summary>
    public required string MimeType { get; set; }
}