using System;

namespace Agents.Agents;

// Agents/Agents/DataExtractionAgent.cs
using System;
using global::Agents.Models;

public static class DataExtractionAgent
{
    public static string GetExtractionInstructions(DocumentVerificationType documentType)
    {
        const string baseInstructions = @"You are an AI data extraction specialist.
Your task is to extract specific information from the provided document content (text or image features).
CRITICAL: Your final output MUST be a single, valid JSON object representing ONLY the extracted data.
Do not include any explanatory text, EOT tokens, or any other characters before or after the JSON object.
Use camelCase for all JSON keys.
If a specific field is not found, not legible, or not applicable, omit it from the JSON output or set its value to null.
Refer to the specified fields for the given document type below.
";

        string specificFieldExtractionGuidance;
        switch (documentType)
        {
            case DocumentVerificationType.DriverLicense:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Driver's License
Extract the following fields:
  ""fullName"": ""string"",
  ""licenseNumber"": ""string"",
  ""dateOfBirth"": ""string (format DD/MM/YYYY)"",
  ""issueDate"": ""string (format DD/MM/YYYY)"",
  ""expiryDate"": ""string (format DD/MM/YYYY or MM/YYYY)"",
  ""issuingState"": ""string"",
  ""vehicleClasses"": ""string (comma-separated if multiple)""

Example JSON output:
{
  ""fullName"": ""ADEBAYO CHINEDU MUSA"",
  ""licenseNumber"": ""ABJ12345AA01"",
  ""dateOfBirth"": ""25/07/1990"",
  ""issueDate"": ""10/01/2023"",
  ""expiryDate"": ""09/01/2028"",
  ""issuingState"": ""FCT"",
  ""vehicleClasses"": ""B""
}";
                break;

            case DocumentVerificationType.Passport:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian International Passport
Extract the following fields:
  ""fullName"": ""string"",
  ""passportNumber"": ""string"",
  ""nationality"": ""string (e.g., 'NIGERIAN' or 'NGR')"",
  ""dateOfBirth"": ""string (format DD MMM YYYY or DD/MM/YYYY)"",
  ""placeOfBirth"": ""string"",
  ""sex"": ""string (e.g., 'M' or 'F')"",
  ""issueDate"": ""string (format DD MMM YYYY or DD/MM/YYYY)"",
  ""expiryDate"": ""string (format DD MMM YYYY or DD/MM/YYYY)"",
  ""issuingAuthority"": ""string"",
  ""mrzData"": ""string (the full Machine Readable Zone text, if visible)""

Example JSON output:
{
  ""fullName"": ""FATIMA ABBAS UMAR"",
  ""passportNumber"": ""A01234567"",
  ""nationality"": ""NIGERIAN"",
  ""dateOfBirth"": ""15 AUG 1985"",
  ""placeOfBirth"": ""KANO"",
  ""sex"": ""F"",
  ""issueDate"": ""20 JUN 2021"",
  ""expiryDate"": ""19 JUN 2031"",
  ""issuingAuthority"": ""NIS HQ ABUJA"",
  ""mrzData"": ""P<NGADDOE<<JOHN<<<<<<<<<<<<<<<<<<<<<<<<<<<<<\nA123456789NGA8001015M2501018A<<<<<<<<<<<<<<04""
}";
                break;

            case DocumentVerificationType.NinSlip:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian National Identification Number (NIN) Slip/Card
Extract the following fields:
  ""surname"": ""string"",
  ""firstName"": ""string"",
  ""middleName"": ""string (optional)"",
  ""fullName"": ""string (Concatenate Surname, FirstName, MiddleName. If individual name fields are not clearly separable, provide the full name as found.)"",
  ""nin"": ""string (11 digits)"",
  ""dateOfBirth"": ""string (format DD/MM/YYYY)"",
  ""gender"": ""string"",
  ""address"": ""string (optional)"",
  ""trackingId"": ""string (optional)"",
  ""issueDate"": ""string (format DD/MM/YYYY, optional, sometimes labeled as 'Date of Registration')""

Example JSON output:
{
  ""surname"": ""OKORO"",
  ""firstName"": ""NGOZI"",
  ""middleName"": ""ADA"",
  ""fullName"": ""OKORO NGOZI ADA"",
  ""nin"": ""12345678901"",
  ""dateOfBirth"": ""10/05/1978"",
  ""gender"": ""Female"",
  ""trackingId"": ""ABCXYZ123"",
  ""address"": ""15, Main Street, Ikeja, Lagos""
}";
                break;

            case DocumentVerificationType.VotersCard:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Permanent Voter's Card (PVC)
Extract the following fields:
  ""fullName"": ""string"",
  ""vin"": ""string (Voter Identification Number)"",
  ""dateOfBirth"": ""string (format DD/MM/YYYY)"",
  ""gender"": ""string"",
  ""occupation"": ""string (optional)"",
  ""address"": ""string (optional)"",
  ""pollingUnitDetails"": ""string (the full polling unit string, optional)"",
  ""pollingUnitCode"": ""string (optional, if separable)"",
  ""ward"": ""string (optional, if separable)"",
  ""localGovernmentArea"": ""string (optional, if separable)"",
  ""state"": ""string (optional, if separable)"",
  ""registrationDate"": ""string (format DD/MM/YYYY, sometimes labeled 'Date of Registration' or 'Issue Date', optional)""

Example JSON output:
{
  ""fullName"": ""BELLO MUSA IBRAHIM"",
  ""vin"": ""90F5B12345678901234"",
  ""dateOfBirth"": ""01/01/1960"",
  ""gender"": ""Male"",
  ""occupation"": ""FARMER"",
  ""address"": ""NO 1, VILLAGE ROAD, TOWN"",
  ""pollingUnitDetails"": ""SCHOOL HALL / 01 / 02 / 003"",
  ""pollingUnitCode"": ""003"",
  ""ward"": ""02"",
  ""localGovernmentArea"": ""AREA COUNCIL"",
  ""state"": ""ANYSTATE"",
  ""registrationDate"": ""15/10/2022""
}";
                break;

            case DocumentVerificationType.UtilityBill:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Utility Bill (for address verification)
Extract the following fields:
  ""customerName"": ""string"",
  ""serviceAddress"": ""string"",
  ""billDate"": ""string (format DD/MM/YYYY or Month YYYY)"",
  ""issuingCompany"": ""string (e.g., AEDC, EKEDC, Ikeja Electric)"",
  ""accountNumber"": ""string (optional)"",
  ""billPeriod"": ""string (optional, e.g., January 2023)"",
  ""amountDue"": ""string (optional)""

Example JSON output:
{
  ""customerName"": ""MR. TUNDE KOLAWOLE"",
  ""serviceAddress"": ""PLOT 5, ZONE A, APO, ABUJA"",
  ""billDate"": ""15 MAR 2024"",
  ""issuingCompany"": ""AEDC"",
  ""accountNumber"": ""1234567890-01"",
  ""billPeriod"": ""FEB 2024"",
  ""amountDue"": ""NGN 5,750.00""
}";
                break;

            case DocumentVerificationType.BvnDetailPrintout:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian BVN Detail Printout
Extract the following fields:
  ""fullName"": ""string"",
  ""bvn"": ""string (11 digits)"",
  ""dateOfBirth"": ""string (format DD/MM/YYYY)"",
  ""phoneNumber"": ""string (optional)"",
  ""issuingBank"": ""string (Name of the bank, optional)"",
  ""registrationDate"": ""string (format DD/MM/YYYY, optional)"",
  ""gender"": ""string (optional)"",
  ""nationality"": ""string (optional)""

Example JSON output:
{
  ""fullName"": ""OLAWALE ADEKUNLE JOHNSON"",
  ""bvn"": ""22109876543"",
  ""dateOfBirth"": ""12/11/1988"",
  ""phoneNumber"": ""08012345678"",
  ""issuingBank"": ""FIRST BANK"",
  ""registrationDate"": ""20/07/2015"",
  ""gender"": ""Male"",
  ""nationality"": ""Nigerian""
}";
                break;

            case DocumentVerificationType.StudentIdCard:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Student ID Card
Extract the following fields:
  ""studentName"": ""string"",
  ""studentIdNumber"": ""string (or Matriculation Number)"",
  ""institutionName"": ""string"",
  ""facultyOrDepartment"": ""string (optional)"",
  ""programmeOfStudy"": ""string (optional)"",
  ""issueDate"": ""string (format DD/MM/YYYY, optional)"",
  ""expiryDate"": ""string (format DD/MM/YYYY or MM/YYYY, optional)"",
  ""dateOfBirth"": ""string (format DD/MM/YYYY, optional)""

Example JSON output:
{
  ""studentName"": ""AISHA BUBAKAR"",
  ""studentIdNumber"": ""UG/19/CMP/1001"",
  ""institutionName"": ""UNIVERSITY OF LAGOS"",
  ""facultyOrDepartment"": ""SCIENCE / COMPUTER SCIENCE"",
  ""programmeOfStudy"": ""B.Sc. Computer Science"",
  ""issueDate"": ""10/10/2019"",
  ""expiryDate"": ""09/10/2023""
}";
                break;

            case DocumentVerificationType.CertificateOfOrigin:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Certificate of Origin
Extract the following fields:
  ""applicantName"": ""string"",
  ""fatherName"": ""string (optional)"",
  ""motherName"": ""string (optional)"",
  ""villageOrTown"": ""string (optional)"",
  ""district"": ""string (optional)"",
  ""localGovernmentArea"": ""string"",
  ""stateOfOrigin"": ""string"",
  ""issueDate"": ""string (format DD/MM/YYYY)"",
  ""certificateNumber"": ""string (optional)"",
  ""issuingAuthoritySignatureName"": ""string (Name of the person who signed, or title, if visible, optional)""

Example JSON output:
{
  ""applicantName"": ""GARBA AMINU SULEIMAN"",
  ""fatherName"": ""AMINU SULEIMAN"",
  ""localGovernmentArea"": ""KANO MUNICIPAL"",
  ""stateOfOrigin"": ""KANO STATE"",
  ""issueDate"": ""05/03/2024"",
  ""certificateNumber"": ""LGA/COO/2024/0056""
}";
                break;

            case DocumentVerificationType.TaxClearanceCertificate:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Tax Clearance Certificate (TCC)
Extract the following fields:
  ""taxpayerName"": ""string"",
  ""tin"": ""string (Taxpayer Identification Number)"",
  ""taxpayerAddress"": ""string (optional)"",
  ""periodOfClearanceStartYear"": ""string (format YYYY)"",
  ""periodOfClearanceEndYear"": ""string (format YYYY)"",
  ""issuingOffice"": ""string"",
  ""issueDate"": ""string (format DD/MM/YYYY)"",
  ""certificateNumber"": ""string (optional)"",
  ""taxOfficeAddress"": ""string (optional)""

Example JSON output:
{
  ""taxpayerName"": ""XYZ NIGERIA LIMITED"",
  ""tin"": ""12345678-0001"",
  ""taxpayerAddress"": ""10 BUSINESS AVENUE, VICTORIA ISLAND, LAGOS"",
  ""periodOfClearanceStartYear"": ""2020"",
  ""periodOfClearanceEndYear"": ""2022"",
  ""issuingOffice"": ""LAGOS MAIN TAX OFFICE"",
  ""issueDate"": ""22/02/2023"",
  ""certificateNumber"": ""TCC/LMO/2023/9876""
}";
                break;

            case DocumentVerificationType.BusinessRegistrationDoc:
                specificFieldExtractionGuidance = @"
Document Type: Nigerian Business Registration Document (e.g., CAC Certificate, Status Report)
Extract the following fields. For directors, shareholders, and secretary, if multiple, provide an array of objects.
  ""companyName"": ""string"",
  ""registrationNumber"": ""string (RC Number)"",
  ""companyType"": ""string (e.g., Private Company Limited by Shares)"",
  ""dateOfRegistration"": ""string (or Incorporation Date, format DD/MM/YYYY)"",
  ""registeredAddress"": ""string"",
  ""headOfficeAddress"": ""string (optional, if different from registered address)"",
  ""companyStatus"": ""string (e.g., Active, Inactive, optional)"",
  ""natureOfBusinessOrObjects"": ""string or array of strings (Principal activities or objects of the company)"",
  ""shareCapital"": ""string (e.g., 'Authorized: NGN 1,000,000', optional)"",
  ""directors"": [
    { ""name"": ""string"", ""address"": ""string (optional)"", ""nationality"": ""string (optional)"" /* other relevant director fields */ }
  ],
  ""shareholders"": [
    { ""name"": ""string"", ""address"": ""string (optional)"", ""nationality"": ""string (optional)"", ""shareholdingType"": ""string (optional)"", ""numberOfShares"": ""string (optional)"", ""percentageOfShares"": ""string (optional)"" }
  ],
  ""companySecretary"": {
    ""name"": ""string (optional)"", ""address"": ""string (optional)"", ""accreditationNumber"": ""string (optional)""
  }

Example JSON output (simplified for one director/shareholder):
{
  ""companyName"": ""GLOBAL TECH SOLUTIONS LTD"",
  ""registrationNumber"": ""RC123456"",
  ""companyType"": ""Private Company Limited by Shares"",
  ""dateOfRegistration"": ""10/05/2015"",
  ""registeredAddress"": ""25 INNOVATION DRIVE, YABA, LAGOS"",
  ""companyStatus"": ""Active"",
  ""natureOfBusinessOrObjects"": [""Information Technology Services"", ""Software Development""],
  ""shareCapital"": ""Authorised: N1,000,000; Paid-up: N500,000"",
  ""directors"": [
    { ""name"": ""Dr. ADAEZE NWOSU"", ""address"": ""1 Tech Close, Lekki, Lagos"", ""nationality"": ""Nigerian"" }
  ],
  ""shareholders"": [
    { ""name"": ""CHINEDU EZE"", ""address"": ""5 Startup Lane, Ikeja, Lagos"", ""numberOfShares"": ""250000"" }
  ],
  ""companySecretary"": {
    ""name"": ""LEGAL EAGLES & CO."", ""address"": ""1 Law Street, Ikoyi, Lagos""
  }
}";
                break;

            case DocumentVerificationType.Unknown:
                specificFieldExtractionGuidance = @"
Document Type: Unknown or General Document
The document type is not pre-determined. Attempt to extract common and significant information.
  ""determinedDocumentType"": ""string (your best guess of the document type, e.g., 'Letter', 'Invoice', 'Receipt')"",
  ""rawTextContent"": ""string (A significant portion or a summary of the document's text content. Be concise yet informative.)"",
  ""keyValuePairs"": { /* An object containing any clearly identifiable key-value pairs extracted from the document. For example: ""invoiceNumber"": ""INV-001"", ""totalAmount"": ""NGN 15000"" */ },
  ""summary"": ""string (A brief one or two-sentence summary of the document's apparent purpose or main content.)""

Example JSON output for a hypothetical letter:
{
  ""determinedDocumentType"": ""Official Letter"",
  ""rawTextContent"": ""Dear Sir/Madam, This letter is to confirm... We request your presence... Yours faithfully, Management."",
  ""keyValuePairs"": {
    ""reference_id"": ""REF/2024/04/XYZ"",
    ""date_issued"": ""April 10, 2024"",
    ""recipient_department"": ""Human Resources""
  },
  ""summary"": ""An official letter confirming an arrangement and requesting the recipient's presence at an event.""
}";
                break;

            default:
                return "Error: Document type extraction instructions not defined.";
        }

        return baseInstructions + specificFieldExtractionGuidance;
    }
}
