using System;

namespace Agents.Models;

// Agents/Models/DocumentDataModels.cs
using System.Collections.Generic;


/// <summary>
/// Base marker class for all specific document data models.
/// Actual data fields are defined in derived classes.
/// </summary>
public abstract class ExtractedDocumentData { }

public class DriverLicenseData : ExtractedDocumentData
{
    public string? FullName { get; set; }
    public string? LicenseNumber { get; set; }
    public string? DateOfBirth { get; set; } // Expected format: DD/MM/YYYY
    public string? IssueDate { get; set; }   // Expected format: DD/MM/YYYY
    public string? ExpiryDate { get; set; }  // Expected format: DD/MM/YYYY or MM/YYYY
    public string? IssuingState { get; set; }
    public string? VehicleClasses { get; set; } // Comma-separated if multiple
}

public class PassportData : ExtractedDocumentData
{
    public string? FullName { get; set; }
    public string? PassportNumber { get; set; }
    public string? Nationality { get; set; }
    public string? DateOfBirth { get; set; } // Expected format: DD MMM YYYY or DD/MM/YYYY
    public string? PlaceOfBirth { get; set; }
    public string? Sex { get; set; }
    public string? IssueDate { get; set; }   // Expected format: DD MMM YYYY or DD/MM/YYYY
    public string? ExpiryDate { get; set; }  // Expected format: DD MMM YYYY or DD/MM/YYYY
    public string? IssuingAuthority { get; set; }
    public string? MrzData { get; set; } // Machine Readable Zone data, if available
}

public class NinSlipData : ExtractedDocumentData
{
    public string? Surname { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? FullName { get; set; } // Combined name
    public string? Nin { get; set; } // National Identification Number (11 digits)
    public string? DateOfBirth { get; set; } // Expected format: DD/MM/YYYY
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string? TrackingId { get; set; }
    public string? IssueDate { get; set; } // Expected format: DD/MM/YYYY, if present
}
public class NinCardData : ExtractedDocumentData
{
    public string? Surname { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? FullName { get; set; } // Combined name
    public string? Nin { get; set; } // National Identification Number (11 digits)
}
public class VotersCardData : ExtractedDocumentData
{
    public string? FullName { get; set; }
    public string? Vin { get; set; } // Voter Identification Number
    public string? DateOfBirth { get; set; } // Expected format: DD/MM/YYYY
    public string? Gender { get; set; }
    public string? Occupation { get; set; }
    public string? Address { get; set; }
    public string? PollingUnitDetails { get; set; } // Full polling unit string from the card
    public string? PollingUnitCode { get; set; }
    public string? Ward { get; set; }
    public string? LocalGovernmentArea { get; set; }
    public string? State { get; set; }
    public string? RegistrationDate { get; set; } // Or Issue Date, Expected format: DD/MM/YYYY
}

public class UtilityBillData : ExtractedDocumentData
{
    public string? CustomerName { get; set; }
    public string? ServiceAddress { get; set; }
    public string? BillDate { get; set; } // Expected format: DD/MM/YYYY or Month YYYY
    public string? IssuingCompany { get; set; }
    public string? AccountNumber { get; set; }
    public string? BillPeriod { get; set; } // e.g., "January 2023"
    public string? AmountDue { get; set; }
}

public class BvnDetailPrintoutData : ExtractedDocumentData
{
    public string? FullName { get; set; }
    public string? Bvn { get; set; } // Bank Verification Number (11 digits)
    public string? DateOfBirth { get; set; } // Expected format: DD/MM/YYYY
    public string? PhoneNumber { get; set; }
    public string? IssuingBank { get; set; } // Or Bank Name
    public string? RegistrationDate { get; set; } // Expected format: DD/MM/YYYY
    public string? Gender { get; set; }
    public string? Nationality { get; set; }
}

public class StudentIdCardData : ExtractedDocumentData
{
    public string? StudentName { get; set; }
    public string? StudentIdNumber { get; set; } // Or Matriculation Number
    public string? InstitutionName { get; set; }
    public string? FacultyOrDepartment { get; set; }
    public string? ProgrammeOfStudy { get; set; }
    public string? IssueDate { get; set; } // Expected format: DD/MM/YYYY
    public string? ExpiryDate { get; set; } // Expected format: DD/MM/YYYY or MM/YYYY
    public string? DateOfBirth { get; set; } // Expected format: DD/MM/YYYY, if present
}

public class CertificateOfOriginData : ExtractedDocumentData
{
    public string? ApplicantName { get; set; }
    public string? FatherName { get; set; }
    public string? MotherName { get; set; }
    public string? VillageOrTown { get; set; }
    public string? District { get; set; }
    public string? LocalGovernmentArea { get; set; }
    public string? StateOfOrigin { get; set; }
    public string? IssueDate { get; set; } // Expected format: DD/MM/YYYY
    public string? CertificateNumber { get; set; }
    public string? IssuingAuthoritySignatureName { get; set; } // Name of the person who signed
}

public class TaxClearanceCertificateData : ExtractedDocumentData
{
    public string? TaxpayerName { get; set; }
    public string? Tin { get; set; } // Taxpayer Identification Number
    public string? TaxpayerAddress { get; set; }
    public string? PeriodOfClearanceStartYear { get; set; } // Expected format: YYYY
    public string? PeriodOfClearanceEndYear { get; set; }   // Expected format: YYYY
    public string? IssuingOffice { get; set; }
    public string? IssueDate { get; set; } // Expected format: DD/MM/YYYY
    public string? CertificateNumber { get; set; }
    public string? TaxOfficeAddress { get; set; }
}

public class DirectorInfo
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Nationality { get; set; }
    // Add other fields like DateOfBirth, ID details if commonly extracted
}

public class ShareholderInfo
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? Nationality { get; set; }
    public string? ShareholdingType { get; set; } // e.g., Ordinary
    public string? NumberOfShares { get; set; }
    public string? PercentageOfShares { get; set; }
}

public class SecretaryInfo
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? AccreditationNumber { get; set; } // For professional secretaries
}

public class BusinessRegistrationDocData : ExtractedDocumentData
{
    public string? CompanyName { get; set; }
    public string? RegistrationNumber { get; set; } // RC Number
    public string? CompanyType { get; set; } // e.g., "Private Company Limited by Shares"
    public string? DateOfRegistration { get; set; } // Or Incorporation Date, Expected format: DD/MM/YYYY
    public string? RegisteredAddress { get; set; }
    public string? HeadOfficeAddress { get; set; }
    public string? CompanyStatus { get; set; } // e.g., Active
    public object? NatureOfBusinessOrObjects { get; set; } // string or List<string>
    public string? ShareCapital { get; set; } // e.g., "Authorized: NGN 1,000,000"

    public List<DirectorInfo>? Directors { get; set; }
    public List<ShareholderInfo>? Shareholders { get; set; }
    public SecretaryInfo? CompanySecretary { get; set; }

    public BusinessRegistrationDocData()
    {
        Directors = new List<DirectorInfo>();
        Shareholders = new List<ShareholderInfo>();
    }
}

public class UnknownDocumentData : ExtractedDocumentData
{
    public string? DeterminedDocumentType { get; set; } // LLM's guess
    public string? RawTextContent { get; set; } // Summary or significant OCR text
    public Dictionary<string, object>? KeyValuePairs { get; set; } // Arbitrary extracted fields
    public string? Summary { get; set; } // Summary of the document's content/purpose

    public UnknownDocumentData()
    {
        KeyValuePairs = new Dictionary<string, object>();
    }
}

/// <summary>
/// Generic response wrapper for the document analysis agent.
/// </summary>
/// <typeparam name="T">The type of the extracted document data.</typeparam>
public class DocumentAnalysisResponse<T> where T : ExtractedDocumentData
{
    public DocumentVerificationType DocumentType { get; set; }
    public bool IsDigitalCopySuspected { get; set; }
    public string? ConfidenceScore { get; set; } // "Low", "Medium", "High"
    public string? AnalysisRemarks { get; set; } // Detailed findings, issues, etc.
    public T? ExtractedData { get; set; }
}

// Specific response wrapper for Unknown documents if a different structure is preferred.
// Using DocumentAnalysisResponse<UnknownDocumentData> is also viable.
// public class UnknownDocumentAnalysisResponse
// {
//     public DocumentVerificationType DocumentType { get; set; } = DocumentVerificationType.Unknown;
//     public bool IsDigitalCopySuspected { get; set; }
//     public string? ConfidenceScore { get; set; }
//     public string? AnalysisRemarks { get; set; }
//     public UnknownDocumentData? ExtractedDetails { get; set; }
// }
