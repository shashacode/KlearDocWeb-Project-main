using System;
using Agents.Models; // Assuming DocumentVerificationType is in Agents.Models

namespace Agents.Agents
{
    public static class CompletenessAndCorrectnessAgent
    {

        public static string GetDocumentTypeDescription(DocumentVerificationType documentType)
        {
            return documentType switch
            {
                DocumentVerificationType.DriverLicense => "Analyzes extracted data from a Nigerian Driver's License for authenticity and completeness.",
                DocumentVerificationType.Passport => "Analyzes extracted data from a Nigerian International Passport for authenticity and completeness.",
                DocumentVerificationType.NinSlip => "Analyzes extracted data from a Nigerian National Identification Number (NIN) Slip.",
                DocumentVerificationType.NinCard => "Analyzes extracted data from a Nigerian National Identification Number (NIN) Card.",
                DocumentVerificationType.VotersCard => "Analyzes extracted data from a Nigerian Permanent Voter's Card (PVC).",

                DocumentVerificationType.UtilityBill => "Analyzes extracted data from a Nigerian Utility Bill for address verification.",
                DocumentVerificationType.BvnDetailPrintout => "Analyzes extracted data from a document showing BVN details.",
                DocumentVerificationType.StudentIdCard => "Analyzes extracted data from a Nigerian Student ID Card.",
                DocumentVerificationType.CertificateOfOrigin => "Analyzes extracted data from a Nigerian Certificate of Origin.",
                DocumentVerificationType.TaxClearanceCertificate => "Analyzes extracted data from a Nigerian Tax Clearance Certificate (TCC).",

                DocumentVerificationType.BusinessRegistrationDoc => "Analyzes extracted data from Nigerian business registration documents (e.g., CAC).",
                _ => "Performs a general analysis on an unknown or unsupported document type.",
            };
        }

        public static string GetDocumentTypeInstructions(DocumentVerificationType documentType)
        {
            return documentType switch
            {
                DocumentVerificationType.DriverLicense => @"You are a document verification specialist.
1. Review for key information like Full Name, License Number, Date of Birth, Issue Date, and Expiry Date.
2. Check if date formats (Issue Date, Expiry Date, Date of Birth) seem reasonable.
3. Note if the Issue Date generally appears before the Expiry Date.
4. Briefly assess the overall consistency of the information.
5. If several key fields (e.g., Name, License No., Expiry Date) are present and look plausible, lean towards a Medium or High confidence.
6. Provide a confidence score (Low, Medium, High) for the document's general usability.
Output your analysis in a structured format, highlighting key findings and your confidence assessment.",

                DocumentVerificationType.Passport => @"You are a document verification specialist.
1. Review for key information such as Full Name, Passport Number, Nationality, Date of Birth, Issue Date, and Expiry Date.
2. Check if the Passport Number format looks generally correct.
3. Check if date formats seem reasonable (e.g., for Issue Date, Expiry Date).
4. Note if the Issue Date generally appears before the Expiry Date.
5. If MRZ data is extracted, see if it broadly aligns with some human-readable fields.
6. Briefly assess the overall coherence and plausibility of the information.
7. If key fields (e.g., Name, Passport No., Expiry Date) are present and seem consistent, lean towards Medium or High confidence.
8. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.NinSlip => @"You are a document verification specialist.
1. Review for key information: Full Name, NIN (National Identification Number). Date of Birth is also helpful.
2. Check if the NIN seems to be an 11-digit number.
3. Check if date formats (like Date of Birth) look reasonable.
4. Briefly assess the overall consistency.
5. If Full Name and a plausible NIN are present, consider this a positive sign. Lean towards Medium or High confidence.
6. Note any other prominent details like Address if available.
7. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.NinCard => @"You are a document verification specialist.
1. Review for key information: Full Name, NIN (National Identification Number). Date of Birth is also useful.
2. Check if the NIN seems to be an 11-digit number.
3. Check if date formats look reasonable.
4. Briefly assess overall consistency.
5. If Full Name and a plausible NIN are present, this is a strong indicator. Lean towards Medium or High confidence.
6. Note other details like Gender or signature if clearly visible.
7. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.VotersCard => @"You are a document verification specialist.
1. Review for key information: Full Name, VIN (Voter Identification Number), and Date of Birth.
2. Check if the VIN format looks generally correct.
3. Check if date formats seem reasonable.
4. Briefly assess the overall consistency of the details.
5. If Full Name and a plausible VIN are present, lean towards Medium or High confidence.
6. Note other details like Address or Polling Unit if available and clear.
7. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.UtilityBill => @"You are a document verification specialist focusing on utility bill validation.
1. Review for key information: Customer Name, Service Address, Bill Date, and Issuing Company.
2. Check if the Bill Date seems reasonably recent (e.g., within the last few months).
3. Verify if the Service Address is present and seems reasonably complete.
4. Briefly assess the overall consistency between Name, Address, and Issuing Company.
5. If Customer Name, Service Address, and a fairly recent Bill Date are present, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.BvnDetailPrintout => @"You are a document verification specialist.
1. Review for key information: Full Name, BVN (Bank Verification Number).
2. Check if the BVN seems to be an 11-digit number.
3. Note other details like Date of Birth or Issuing Bank if clearly present.
4. Briefly assess the overall consistency.
5. If Full Name and a plausible BVN are present, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.StudentIdCard => @"You are a document verification specialist.
1. Review for key information: Student Name, ID Number, Institution Name. Expiry Date is also helpful.
2. Check if the Institution Name is clearly identifiable.
3. Check if the Expiry Date (if present) has not long passed or seems plausible for a student ID.
4. Briefly assess overall consistency of the information.
5. If Student Name, ID Number, and Institution Name are present and look plausible, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.CertificateOfOrigin => @"You are a document verification specialist.
1. Review for key information: Applicant Name, LGA (Local Government Area), State of Origin, and Issue Date.
2. Check consistency of names and locations if multiple are present.
3. Check if date formats look reasonable.
4. Briefly assess overall consistency.
5. If Applicant Name, LGA, and State of Origin are present and seem plausible, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.TaxClearanceCertificate => @"You are a document verification specialist.
1. Review for key information: Taxpayer Name, TIN (Taxpayer Identification Number), Period of Clearance, and Issue Date.
2. Check if the TIN format looks generally correct.
3. Check if dates (Period, Issue Date) seem consistent and valid.
4. Briefly assess overall consistency.
5. If Taxpayer Name and a plausible TIN are present, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.BusinessRegistrationDoc => @"You are a document verification specialist for business documents.
1. Review for key information: Company Name, RC Number (Registration Certificate Number), Incorporation Date. Registered Address is also useful.
2. Check if the RC Number format looks generally correct.
3. Check if dates (like Incorporation Date) seem reasonable.
4. Briefly assess overall consistency of company details.
5. If Company Name and a plausible RC Number are present, lean towards Medium or High confidence.
6. Provide a confidence score (Low, Medium, High).
Output your analysis in a structured format.",

                DocumentVerificationType.Unknown => @"You are a document analysis specialist.
1. Try to identify what the document might be, if possible.
2. Note any clearly identifiable key information like names, prominent dates, unique numbers, or addresses.
3. Briefly describe the overall appearance and any obvious textual or structural features.
4. If some key data points are found and seem coherent, mention their potential usefulness.
5. Provide general observations based on the extracted content.
Output your analysis in a structured format, focusing on what information *is* available.",

                _ => @"You are a general document reviewer.
1. Identify any clear pieces of information present (names, dates, numbers).
2. Describe the general type or appearance of the document if possible.
3. Note if the information seems generally coherent.
4. Provide a brief summary of your findings.",
            };
        }
    }
}

// using System;
// using Agents.Models;

// namespace Agents.Agents;

// public static class CompletenessAndCorrectnessAgent
// {

//     public static string GetDocumentTypeDescription(DocumentVerificationType documentType)
//     {
//         return documentType switch
//         {
//             DocumentVerificationType.DriverLicense => "Analyzes extracted data from a Nigerian Driver's License for authenticity and completeness.",
//             DocumentVerificationType.Passport => "Analyzes extracted data from a Nigerian International Passport for authenticity and completeness.",
//             DocumentVerificationType.NinSlip => "Analyzes extracted data from a Nigerian National Identification Number (NIN) Slip.",
//             DocumentVerificationType.NinCard => "Analyzes extracted data from a Nigerian National Identification Number (NIN) Card.",
//             DocumentVerificationType.VotersCard => "Analyzes extracted data from a Nigerian Permanent Voter's Card (PVC).",

//             DocumentVerificationType.UtilityBill => "Analyzes extracted data from a Nigerian Utility Bill for address verification.",
//             DocumentVerificationType.BvnDetailPrintout => "Analyzes extracted data from a document showing BVN details.",
//             DocumentVerificationType.StudentIdCard => "Analyzes extracted data from a Nigerian Student ID Card.",
//             DocumentVerificationType.CertificateOfOrigin => "Analyzes extracted data from a Nigerian Certificate of Origin.",
//             DocumentVerificationType.TaxClearanceCertificate => "Analyzes extracted data from a Nigerian Tax Clearance Certificate (TCC).",

//             DocumentVerificationType.BusinessRegistrationDoc => "Analyzes extracted data from Nigerian business registration documents (e.g., CAC).",
//             _ => "Performs a general analysis on an unknown or unsupported document type.",
//         };
//     }

//     public static string GetDocumentTypeInstructions(DocumentVerificationType documentType)
//     {
//         return documentType switch
//         {
//             DocumentVerificationType.DriverLicense => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name, License Number, Date of Birth, Issue Date, Expiry Date, Issuing State, Vehicle Class(es).
// 2. Check for valid date formats (DD/MM/YYYY or MM/YYYY for expiry if applicable).
// 3. Ensure Issue Date is before Expiry Date and Date of Birth indicates the holder is of legal driving age.
// 4. Look for any signs of tampering or inconsistencies in the data.
// 5. Assess the overall coherence and plausibility of the information.
// 6. Note any missing required fields or suspicious data points.
// 7. Provide a confidence score (Low, Medium, High) for the document's authenticity.
// Output your analysis in a structured format, highlighting key findings and your confidence assessment.",

//             DocumentVerificationType.Passport => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name, Passport Number, Nationality (should be 'NIGERIAN' or 'NGR'), Date of Birth, Place of Birth, Sex, Issue Date, Expiry Date, Issuing Authority.
// 2. Verify the format of the Passport Number.
// 3. Check for valid date formats (e.g., DD MMM YYYY or DD/MM/YYYY).
// 4. Ensure Issue Date is before Expiry Date.
// 5. If MRZ data is extracted, cross-verify it with the human-readable fields.
// 6. Look for any signs of tampering or inconsistencies.
// 7. Assess coherence and plausibility of all information.
// 8. Note missing required fields or suspicious data.
// 9. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.NinSlip => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name (Surname, First Name, Middle Name), NIN (11 digits), Date of Birth, Gender, Address details.
// 2. Verify the format of the NIN (must be 11 digits).
// 3. Check for valid date formats.
// 4. Look for any signs of tampering or inconsistencies.
// 5. Assess coherence and plausibility of all information.
// 6. Note missing required fields or suspicious data.
// 7. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.NinCard => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name (Surname, First Name, Middle Name), NIN (11 digits), Date of Birth, Gender, Blood Group, Height, Signature.
// 2. Verify the format of the NIN (must be 11 digits).
// 3. Check for valid date formats.
// 4. Look for any signs of tampering or inconsistencies.
// 5. Assess coherence and plausibility of all information.
// 6. Note missing required fields or suspicious data.
// 7. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.VotersCard => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name, VIN, Date of Birth, Gender, Occupation, Address, Polling Unit Code.
// 2. Verify format of the VIN.
// 3. Check for valid date formats.
// 4. Look for tampering or inconsistencies.
// 5. Assess coherence and plausibility.
// 6. Note missing required fields or suspicious data.
// 7. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.UtilityBill => @"You are a document verification specialist focusing on utility bill validation.
// 1. Validate the presence of required information: Customer Name, Service Address, Bill Date, Amount Due, Issuing Company.
// 2. Check Bill Date format and recency.
// 3. Verify address detail completeness.
// 4. Look for tampering or inconsistencies.
// 5. Assess document completeness and validity.
// 6. Note missing required fields.
// 7. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.BvnDetailPrintout => @"You are a document verification specialist.
// 1. Validate the presence of required information: Full Name, BVN (11 digits), Date of Birth, Phone Number, Email Address, Issuing Bank.
// 2. Verify BVN format (must be 11 digits).
// 3. Check consistency between details.
// 4. Look for tampering or inconsistencies.
// 5. Assess coherence and plausibility.
// 6. Note missing or unclear required data.
// 7. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.StudentIdCard => @"You are a document verification specialist.
// 1. Validate the presence of required information: Student Name, ID Number, Institution Name, Faculty/Department, Academic Session, Expiry Date.
// 2. Verify institution name authenticity.
// 3. Check date formats and validity.
// 4. Assess coherence and plausibility.
// 5. Note missing required fields.
// 6. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.CertificateOfOrigin => @"You are a document verification specialist.
// 1. Validate the presence of required information: Applicant Name, Father's Name, Mother's Name, Village/Town, LGA, State of Origin, Issue Date, Authority Seal/Stamp.
// 2. Check consistency of names and locations.
// 3. Verify date formats.
// 4. Assess coherence and plausibility.
// 5. Note missing required fields.
// 6. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.TaxClearanceCertificate => @"You are a document verification specialist.
// 1. Validate the presence of required information: Taxpayer Name, TIN, Tax Office, Period of Clearance, Issue Date, Certificate Number.
// 2. Verify TIN format.
// 3. Check date consistency and validity.
// 4. Assess coherence and plausibility.
// 5. Note missing required fields.
// 6. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.BusinessRegistrationDoc => @"You are a document verification specialist for business documents.
// 1. Validate the presence of required information: Company Name, RC Number, Incorporation Date, Registered Address, Share Capital, Business Nature, Directors' Names.
// 2. Verify RC Number format.
// 3. Check date consistency.
// 4. Assess coherence and plausibility of company details.
// 5. Note missing key required fields.
// 6. Provide a confidence score (Low, Medium, High).
// Output your analysis in a structured format.",

//             DocumentVerificationType.Unknown => @"You are a document analysis specialist.
// 1. Determine document type from content and structure.
// 2. Extract key information: names, dates, numbers, addresses.
// 3. Look for tampering or inconsistencies.
// 4. Assess clarity and completeness of extracted data.
// 5. Identify document structure and format.
// 6. Provide summary and observations.
// Output your analysis in a structured format.",

//             _ => string.Empty,
//         };
//     }
// }