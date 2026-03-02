using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Agents.Models;

public class DocumentVerificationRequest
{
    public long KDID { get; set; }
    public required DocumentVerificationType DocumentType { get; set; }
    public required byte[] ImageBytes { get; set; }
    /// <summary>
    /// Optional, for some document types
    /// </summary>
    public byte[]? UserImageBytes { get; set; }

}

public enum DocumentVerificationType
{
    Unknown = 0, // Default or unspecified
    DriverLicense = 1,
    Passport = 2,
    NinSlip = 3, // National Identification Number Slip/Card
    VotersCard = 4, // Permanent Voter's Card (PVC)
    UtilityBill = 5, // e.g., Electricity, Water bill for address verification
    BvnDetailPrintout = 6, // Document showing Bank Verification Number details
    StudentIdCard = 7, // From recognized institutions
    CertificateOfOrigin = 8, // LGA Certificate of Origin
    TaxClearanceCertificate = 9, // TCC
    BusinessRegistrationDoc = 10, // e.g., CAC documents for corporate KYC
    NinCard = 11 // National Identification Number Card
}

public static class DocumentVerificationTypeExtensions
{
    public static bool RequiresImage(this DocumentVerificationType documentType)
    {
        return documentType switch
        {
            DocumentVerificationType.DriverLicense or
            DocumentVerificationType.Passport or
            DocumentVerificationType.NinSlip or
            DocumentVerificationType.VotersCard or
            DocumentVerificationType.StudentIdCard or
            DocumentVerificationType.CertificateOfOrigin or
            DocumentVerificationType.TaxClearanceCertificate or
            DocumentVerificationType.BusinessRegistrationDoc => true,
            _ => false
        };
    }

}

public class DenseCaption // Example structure
{
    public string? Text { get; set; }
    public BoundingBox? BoundingBox { get; set; }
    public double Confidence { get; set; }
}
// New class for detailed image comparison result
public class ImageComparisonDetails
{
    [Description("Indicates if the images are considered a match.")]
    public bool IsMatch { get; set; }

    [Description("Confidence score of the match (0.0 to 1.0).")]
    public double ConfidenceScore { get; set; }

    [Description("Additional details or remarks from the comparison AI.")]
    public string? Remarks { get; set; }
}

// The main return type for the verification process
public class DocumentVerificationResult
{
    [Description("Overall status of the verification.")]
    public bool IsVerified { get; set; }

    [Description("The decision made by the workflow agents regarding document content.")]
    public WorkflowDecision DocumentWorkflowDecision { get; set; } = new(); // Initialize to avoid nulls

    [Description("Data extracted from the document, type varies by document.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public object? ExtractedData { get; set; }

    [Description("Details of the facial image comparison, if performed.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImageComparisonDetails? FacialImageComparison { get; set; }

    [Description("Error message if the process failed due to an unexpected system error.")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ErrorMessage { get; set; }

    public DocumentVerificationResult() { } // For deserialization if ever needed

    // Constructor for success cases
    public DocumentVerificationResult(bool isVerified, WorkflowDecision decision, object? extractedData, ImageComparisonDetails? facialComparison)
    {
        IsVerified = isVerified;
        DocumentWorkflowDecision = decision;
        ExtractedData = extractedData;
        FacialImageComparison = facialComparison;
    }

    // Factory method for error cases
    public static DocumentVerificationResult AsError(string userMessage, string errorMessage, RequiredActionType action = RequiredActionType.Error)
    {
        return new DocumentVerificationResult
        {
            IsVerified = false,
            DocumentWorkflowDecision = new WorkflowDecision
            {
                CanProceed = false,
                UserMessage = userMessage, // User-friendly message
                ActionRequired = action
            },
            ErrorMessage = errorMessage // Internal/loggable error message
        };
    }
}

/// <summary>
/// Represents the result of a document validation attempt.
/// </summary>
public class DocumentValidationResult
{
    /// <summary>
    /// Indicates whether the document is considered valid based on the validation checks.
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Identifier for the validation provider that performed the check.
    /// e.g., "MockValidationProvider", "GovernmentApiProvider".
    /// </summary>
    public string? ValidationProvider { get; set; }

    /// <summary>
    /// General remarks or a summary of the validation findings.
    /// </summary>
    public string? Remarks { get; set; }

    /// <summary>
    /// The timestamp when the validation was performed.
    /// </summary>
    public DateTime ValidationTimestamp { get; set; }

    /// <summary>
    /// A dictionary for any additional, provider-specific details or metadata related to the validation.
    /// </summary>
    public Dictionary<string, string>? AdditionalDetails { get; set; }

    public DocumentValidationResult()
    {
        AdditionalDetails = new Dictionary<string, string>();
        ValidationTimestamp = DateTime.UtcNow; // Default to now, can be overwritten by the service
    }
}