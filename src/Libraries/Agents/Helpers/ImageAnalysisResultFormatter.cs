using System;
using System.Text;
using Azure.AI.Vision.ImageAnalysis;

namespace Agents.Helpers;

/// <summary>
/// Formats the Azure AI Vision ImageAnalysisResult into a string suitable for AI agent consumption.
/// Focuses on extracting OCR text and relevant metadata like captions and tags.
/// </summary>
public static class ImageAnalysisResultFormatter
{
    /// <summary>
    /// Formats the provided ImageAnalysisResult into a string optimized for an AI agent.
    /// </summary>
    /// <param name="analysisResult">The ImageAnalysisResult object from Azure AI Vision.</param>
    /// <returns>A formatted string containing extracted text, caption, and tags.</returns>
    public static string FormatForAgent(ImageAnalysisResult analysisResult)
    {
        if (analysisResult == null)
        {
            return "No image analysis result provided.";
        }

        StringBuilder sb = new StringBuilder();

        // Section 1: Extracted Text (OCR)
        sb.AppendLine("--- Extracted Text (OCR) ---");
        if (analysisResult.Read != null && analysisResult.Read.Blocks != null && analysisResult.Read.Blocks.Any())
        {
            foreach (var block in analysisResult.Read.Blocks)
            {
                if (block.Lines != null)
                {
                    foreach (var line in block.Lines)
                    {
                        sb.AppendLine(line.Text);
                        // To include word-level details (optional, can be verbose):
                        // if (line.Words != null && line.Words.Any())
                        // {
                        //     foreach (var word in line.Words)
                        //     {
                        //         sb.AppendLine($"    Word: \"{word.Text}\", Confidence: {word.Confidence:F4}");
                        //     }
                        // }
                    }
                }
            }
        }
        else
        {
            sb.AppendLine("No text blocks found or ReadResult is not in the expected format.");
        }
        sb.AppendLine("--- End of Extracted Text ---");
        sb.AppendLine(); // Adds a blank line for separation

        // Section 2: Image Caption
        if (analysisResult.Caption != null && !string.IsNullOrEmpty(analysisResult.Caption.Text))
        {
            sb.AppendLine("--- Image Caption ---");
            sb.AppendLine($"Caption: {analysisResult.Caption.Text}");
            sb.AppendLine($"Confidence: {analysisResult.Caption.Confidence:F4}");
            sb.AppendLine("--- End of Image Caption ---");
            sb.AppendLine();
        }

        // Section 3: Image Tags
        if (analysisResult.Tags != null && analysisResult.Tags.Values != null && analysisResult.Tags.Values.Any())
        {
            sb.AppendLine("--- Image Tags ---");
            foreach (var tag in analysisResult.Tags.Values)
            {
                sb.AppendLine($"Tag: {tag.Name}, Confidence: {tag.Confidence:F4}");
            }
            sb.AppendLine("--- End of Image Tags ---");
            sb.AppendLine();
        }

        // Section 4: Metadata (Optional, but can be useful)
        if (analysisResult.Metadata != null)
        {
            sb.AppendLine("--- Image Metadata ---");
            sb.AppendLine($"Dimensions: {analysisResult.Metadata.Width}w x {analysisResult.Metadata.Height}h");
            if (!string.IsNullOrEmpty(analysisResult.ModelVersion))
            {
                sb.AppendLine($"Analysis Model Version: {analysisResult.ModelVersion}");
            }
            sb.AppendLine("--- End of Image Metadata ---");
            sb.AppendLine();
        }

        return sb.ToString().TrimEnd(); // Trim trailing newlines
    }
}

