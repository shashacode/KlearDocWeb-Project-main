using System;
using Azure.AI.Vision.ImageAnalysis;

namespace Vision.Interfaces;

public interface IVisionService
{
    public Task<ImageAnalysisResult> GetTextFromImage(byte[] imageBytes);
}
