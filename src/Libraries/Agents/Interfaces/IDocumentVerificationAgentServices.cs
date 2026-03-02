using System;
using Agents.Models;

namespace Agents.Interfaces;

public interface IDocumentVerificationAgentService
{
    Task<DocumentVerificationResult> VerifyDocumentAsync(DocumentVerificationRequest request);
    Task<bool> VerifyKdidWithFace(byte[] imageBytes, long kdid);
}
