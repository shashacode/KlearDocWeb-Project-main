#pragma warning disable SKEXP0110 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

using Agents.Agents; // Assuming CompletenessAndCorrectnessAgent, LlmPersonLocatorInstructionAgent, DataExtractionAgent, WorkflowInstructionAgent live here
using Agents.Helpers; // Assuming ImageHelper, ImageAnalysisResultFormatter live here
using Agents.Interfaces;
using Agents.Models; // Assuming your request/response models are here
using Azure.AI.Vision.ImageAnalysis;
using GoogleGemini.Interfaces;
using Microsoft.Extensions.Logging; // Added for logging
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Agents.Orchestration.Sequential;
using Microsoft.SemanticKernel.Agents.Runtime.InProcess;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Globalization;
using System.Text.Json;
using Vision.Interfaces; // Assuming IVisionService and its models (ImageAnalysisResult) are here

namespace Agents.Services
{
    public class DocumentVerificationAgentService : IDocumentVerificationAgentService
    {
        private readonly IChatCompletionService _chatCompletionService;
        private readonly Kernel _kernel;
        private readonly IVisionService _visionService;
        private readonly IFaceCompareService _faceCompareService;
        private readonly IImageUploadService _imageUploadService;
        private readonly ILogger<DocumentVerificationAgentService> _logger;

        // Constants for OpenAI model responses (example, adjust as needed)
        private const double FACIAL_COMPARISON_CONFIDENCE_THRESHOLD = 0.75;


        public DocumentVerificationAgentService(
            IChatCompletionService chatCompletionService,
            Kernel kernel,
            IVisionService visionService,
            IFaceCompareService faceCompareService,
            IImageUploadService imageUploadService,
            ILogger<DocumentVerificationAgentService> logger) // Added ILogger
        {
            _chatCompletionService = chatCompletionService ?? throw new ArgumentNullException(nameof(chatCompletionService));
            _kernel = kernel ?? throw new ArgumentNullException(nameof(kernel));
            _visionService = visionService ?? throw new ArgumentNullException(nameof(visionService));
            _faceCompareService = faceCompareService ?? throw new ArgumentNullException(nameof(faceCompareService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _imageUploadService = imageUploadService;
        }

        public async Task<DocumentVerificationResult> VerifyDocumentAsync(DocumentVerificationRequest request)
        {
            if (request == null)
                return DocumentVerificationResult.AsError("Invalid request.", "Request object is null.");
            if (request.ImageBytes == null || request.ImageBytes.Length == 0)
                return DocumentVerificationResult.AsError("Document image is missing.", "ImageBytes is null or empty.");

            InProcessRuntime? runtime = null;
            try
            {
                runtime = new InProcessRuntime(); // Initialize runtime
                await runtime.StartAsync(); // Start runtime early

                // Step 1: Analyze the document image (OCR)
                var imageAnalysis = await _visionService.GetTextFromImage(request.ImageBytes);
                if (imageAnalysis == null || !imageAnalysis.DenseCaptions.Values.Any())
                {
                    _logger.LogWarning("Image analysis returned no text or dense captions for document type {DocumentType}.", request.DocumentType);
                    return DocumentVerificationResult.AsError(
                        "Could not read text from the document. Please provide a clearer image.",
                        "Vision service returned empty analysis.",
                        RequiredActionType.RequestImprovedImage);
                }
                string formattedImageAnalysis = ImageAnalysisResultFormatter.FormatForAgent(imageAnalysis);
                _logger.LogInformation("Formatted image analysis for agent: {FormattedAnalysis}", formattedImageAnalysis);


                // Step 2: Perform facial image comparison if required
                ImageComparisonDetails? facialComparisonResult = null;
                if (request.DocumentType.RequiresImage())
                {
                    if (request.UserImageBytes == null || request.UserImageBytes.Length == 0)
                    {
                        return DocumentVerificationResult.AsError(
                            "User image is required for this document type but was not provided.",
                            "UserImageBytes is null or empty for a document type requiring facial comparison.",
                            RequiredActionType.RequestMissingInformation);
                    }
                    facialComparisonResult = await PerformFacialComparisonAsync(request.ImageBytes, request.UserImageBytes, imageAnalysis);
                    if (facialComparisonResult == null || !facialComparisonResult.IsMatch)
                    {
                        _logger.LogWarning("Facial comparison failed or did not meet confidence threshold for document type {DocumentType}.", request.DocumentType);
                        // Return a specific result for face mismatch
                        return new DocumentVerificationResult
                        {
                            IsVerified = false,
                            DocumentWorkflowDecision = new WorkflowDecision
                            {
                                CanProceed = false,
                                UserMessage = facialComparisonResult?.Remarks ?? "The face on the document could not be matched with the provided user image.",
                                ActionRequired = RequiredActionType.FaceMismatch
                            },
                            FacialImageComparison = facialComparisonResult
                        };
                    }
                }

                // Step 3: Document content verification using AI orchestration
                var (workflowDecision, orchestrationHistory) = await GetWorkflowDecisionAsync(request.DocumentType, formattedImageAnalysis, runtime);

                LogOrchestrationHistory(orchestrationHistory);

                if (workflowDecision == null)
                {
                    _logger.LogError("Workflow decision returned null for document type {DocumentType}.", request.DocumentType);
                    return DocumentVerificationResult.AsError(
                       "An internal error occurred while processing the document workflow.",
                       "WorkflowDecision is null after orchestration.",
                       RequiredActionType.Error);
                }
                _logger.LogInformation("Workflow decision for {DocumentType}: CanProceed={CanProceed}, Message='{UserMessage}', Action={ActionRequired}",
                    request.DocumentType, workflowDecision.CanProceed, workflowDecision.UserMessage, workflowDecision.ActionRequired);
                if (!workflowDecision.CanProceed)
                {
                    return new DocumentVerificationResult
                    {
                        IsVerified = false,
                        DocumentWorkflowDecision = workflowDecision,
                        FacialImageComparison = facialComparisonResult
                    };
                }

                // Step 4: Data Extraction (Consider if this should only run if workflowDecision.CanProceed is true)
                // For now, let's assume we attempt extraction and include it, and IsVerified depends on CanProceed.
                object? extractedData = null;
                if (workflowDecision.CanProceed) // Or based on some other criteria, e.g. always try to extract
                {
                    extractedData = await ExtractDocumentDataAsync(request.DocumentType, formattedImageAnalysis);
                    if (extractedData == null)
                    {
                        _logger.LogWarning("Data extraction failed or returned null for document type {DocumentType}, though workflow allowed proceeding.", request.DocumentType);

                        // workflowDecision.CanProceed = false;
                        // workflowDecision.UserMessage = "Could not extract necessary data from the document.";
                        // workflowDecision.ActionRequired = RequiredActionType.ReviewManually;
                        return DocumentVerificationResult.AsError(
                            "Could not extract necessary data from the document.",
                            "Data extraction returned null.",
                            RequiredActionType.ReviewManually
                        );
                    }
                    else
                    {
                        var verifyDocument = await ValidateDocumentAsync((extractedData as ExtractedDocumentData)!);
                        if (!verifyDocument.IsValid)
                        {
                            var verificationWorkflowDecision = await HandleDocumentValidationFailureAsync(request, verifyDocument, runtime);
                            if (verificationWorkflowDecision != null)
                            {
                                workflowDecision = verificationWorkflowDecision;
                            }
                            return new DocumentVerificationResult(false, workflowDecision, extractedData, facialComparisonResult);
                        }
                    }
                }


                // Step 5: Determine overall verification status and construct result
                bool overallVerificationStatus = workflowDecision.CanProceed;
                // If facial comparison was done, it must also be a match for overall verification
                if (request.DocumentType.RequiresImage())
                {
                    overallVerificationStatus &= (facialComparisonResult?.IsMatch ?? false);
                }
                if (overallVerificationStatus)
                {
                    await _imageUploadService.UploadImageAsync(request.UserImageBytes, "userimagescontainer", request.KDID.ToString());
                }

                return new DocumentVerificationResult(overallVerificationStatus, workflowDecision, extractedData, facialComparisonResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during document verification for type {DocumentType}.", request.DocumentType);
                return DocumentVerificationResult.AsError(
                    "An unexpected error occurred. Please try again later.",
                    ex.Message,
                    RequiredActionType.Error);
            }
            finally
            {
                if (runtime != null)
                {
                    await runtime.StopAsync();
                }
            }
        }


        private async Task<WorkflowDecision?> HandleDocumentValidationFailureAsync(DocumentVerificationRequest request, DocumentValidationResult verifyDocument, InProcessRuntime runtime)
        {
            _logger.LogWarning("Document validation failed for document type {DocumentType}, though workflow allowed proceeding.", request.DocumentType);

            var verificationChatHistory = new ChatHistory();
            verificationChatHistory.AddSystemMessage("Determine the next step based on the verification error."); // System message for context
            verificationChatHistory.AddUserMessage(JsonSerializer.Serialize(verifyDocument));

            var verificationResult = await _chatCompletionService.GetChatMessageContentAsync(
                verificationChatHistory,
                new OpenAIPromptExecutionSettings
                {
                    ResponseFormat = typeof(WorkflowDecision)
                },
                kernel: _kernel);
            _logger.LogInformation("Document verification AI response: {Message}", verificationResult?.Content ?? "(null)");

            var verificationWorkflowDecision = JsonSerializer.Deserialize<WorkflowDecision>(verificationResult?.Content ?? "{}");
            return verificationWorkflowDecision;
        }
        private async Task<ImageComparisonDetails?> PerformFacialComparisonAsync(byte[] documentImageBytes, byte[] userImageBytes, ImageAnalysisResult documentImageAnalysis)
        {
            _logger.LogInformation("Performing facial comparison.");

            // 1. Find person bounding box in the document image
            var findPersonHistory = new ChatHistory();
            findPersonHistory.AddUserMessage(LlmPersonLocatorInstructionAgent.GetFindPersonBoundingBoxInstructions(JsonSerializer.Serialize(documentImageAnalysis.DenseCaptions), findOnlyMostRelevant: true));

            ChatMessageContent? personLocationResult = await _chatCompletionService.GetChatMessageContentAsync(
                findPersonHistory,
                kernel: _kernel,
                executionSettings: new OpenAIPromptExecutionSettings { ResponseFormat = typeof(BoundingBox) }); // Using string for flexibility, then parse. Or use typeof(BoundingBox) if stable.

            if (string.IsNullOrWhiteSpace(personLocationResult?.Content))
            {
                _logger.LogWarning("Failed to get person bounding box from LLM.");
                return new ImageComparisonDetails { IsMatch = false, ConfidenceScore = 0, Remarks = "Could not locate a face on the document." };
            }

            BoundingBox? boundingBox;
            try
            {
                boundingBox = JsonSerializer.Deserialize<BoundingBox>(personLocationResult.Content);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize bounding box: {Content}", personLocationResult.Content);
                return new ImageComparisonDetails { IsMatch = false, ConfidenceScore = 0, Remarks = "Error processing face location on document." };
            }


            if (boundingBox == null || boundingBox.Width <= 0 || boundingBox.Height <= 0)
            {
                _logger.LogWarning("Invalid bounding box received for person on document: {BoundingBoxJson}", personLocationResult.Content);
                return new ImageComparisonDetails { IsMatch = false, ConfidenceScore = 0, Remarks = "Could not clearly identify a face on the document." };
            }

            // 2. Crop the image
            byte[]? croppedDocumentFaceBytes = ImageHelper.CropImage(documentImageBytes, boundingBox.X, boundingBox.Y, boundingBox.Width, boundingBox.Height);
            if (croppedDocumentFaceBytes == null || croppedDocumentFaceBytes.Length == 0)
            {
                _logger.LogWarning("Failed to crop document image based on bounding box.");
                return new ImageComparisonDetails { IsMatch = false, ConfidenceScore = 0, Remarks = "Failed to isolate face from document." };
            }

            // For debugging - consider making this conditional or removing
            // var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"cropped_image_{Guid.NewGuid()}.png");
            // await File.WriteAllBytesAsync(path, croppedDocumentFaceBytes);
            // _logger.LogDebug("Cropped image saved to {Path}", path);


            // 3. Compare cropped document face with user's image

            try
            {
                var comparisonAiResult = await _faceCompareService.CompareFacesAsync(croppedDocumentFaceBytes, userImageBytes);
                var details = new ImageComparisonDetails
                {
                    ConfidenceScore = comparisonAiResult,
                    IsMatch = comparisonAiResult >= FACIAL_COMPARISON_CONFIDENCE_THRESHOLD,
                    Remarks = ""
                };
                // Optional: Add business logic based on confidence score
                if (details != null && details.IsMatch && details.ConfidenceScore < FACIAL_COMPARISON_CONFIDENCE_THRESHOLD)
                {
                    _logger.LogInformation("Facial comparison match confidence {Confidence} is below threshold {Threshold}. Treating as mismatch.", details.ConfidenceScore, FACIAL_COMPARISON_CONFIDENCE_THRESHOLD);
                    details.IsMatch = false; // Override IsMatch if confidence is too low
                    details.Remarks += " (Confidence below threshold)";
                }
                return details;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during facial comparison.");
                return new ImageComparisonDetails { IsMatch = false, ConfidenceScore = 0, Remarks = "Error comparing faces." };
            }
        }

        private async Task<(WorkflowDecision?, IReadOnlyList<ChatMessageContent>)> GetWorkflowDecisionAsync(
            DocumentVerificationType documentType,
            string formattedImageAnalysis,
            InProcessRuntime runtime)
        {
            _logger.LogInformation("Getting workflow decision for document type {DocumentType}.", documentType);

            ChatCompletionAgent completenessAgent = GetCompletenessAndCorrectnessAgent(documentType);
            ChatCompletionAgent workflowInstructionAgent = GetWorkflowInstructionAgent(documentType);

            var history = new List<ChatMessageContent>(); // Capture history
            ValueTask ResponseCallback(ChatMessageContent response)
            {
                history.Add(response);
                return ValueTask.CompletedTask;
            }

            SequentialOrchestration orchestration = new(completenessAgent, workflowInstructionAgent)
            {
                ResponseCallback = ResponseCallback,
            };

            var orchestrationChatResult = await orchestration.InvokeAsync(formattedImageAnalysis, runtime);
            // The final message from the orchestration should be the WorkflowDecision
            string? outputJson = await orchestrationChatResult.GetValueAsync(); // SK now typically uses GetValueAsync<T> on AgentGroupChatResult directly for the final message if expected

            if (string.IsNullOrWhiteSpace(outputJson))
            {
                _logger.LogWarning("Orchestration for workflow decision returned empty output for document type {DocumentType}.", documentType);
                // Check history for the last agent's message if direct output is null
                outputJson = history.LastOrDefault(m => m.Role == AuthorRole.Assistant || m.Role == AuthorRole.Tool)?.Content;
                if (string.IsNullOrWhiteSpace(outputJson))
                {
                    _logger.LogWarning("No suitable message found in orchestration history for workflow decision.");
                    return (null, history);
                }
                _logger.LogInformation("Retrieved workflow decision from history: {OutputJson}", outputJson);
            }
            else
            {
                _logger.LogInformation("Orchestration workflow decision output: {OutputJson}", outputJson);
            }


            try
            {
                var decision = JsonSerializer.Deserialize<WorkflowDecision>(outputJson);
                return (decision, history);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize WorkflowDecision from orchestration output: {OutputJson}", outputJson);
                return (new WorkflowDecision
                {
                    CanProceed = false,
                    UserMessage = "Error processing document decision. Please review manually.",
                    ActionRequired = RequiredActionType.ReviewManually
                }, history);
            }
        }


        private async Task<object?> ExtractDocumentDataAsync(DocumentVerificationType documentType, string formattedImageAnalysis)
        {
            _logger.LogInformation("Extracting data for document type {DocumentType}.", documentType);

            var dataExtractionChatHistory = new ChatHistory();
            dataExtractionChatHistory.AddSystemMessage(DataExtractionAgent.GetExtractionInstructions(documentType)); // System message for context
            dataExtractionChatHistory.AddUserMessage(formattedImageAnalysis);

            Type expectedResponseType = GetExpectedDataType(documentType);

            ChatMessageContent? dataExtractionResult = await _chatCompletionService.GetChatMessageContentAsync(
               dataExtractionChatHistory,
               kernel: _kernel,
               executionSettings: new OpenAIPromptExecutionSettings
               {
                   ResponseFormat = documentType switch
                   {
                       DocumentVerificationType.DriverLicense => typeof(DriverLicenseData),
                       DocumentVerificationType.Passport => typeof(PassportData),
                       DocumentVerificationType.NinSlip => typeof(NinSlipData),
                       DocumentVerificationType.NinCard => typeof(NinCardData),
                       DocumentVerificationType.VotersCard => typeof(VotersCardData),
                       DocumentVerificationType.UtilityBill => typeof(UtilityBillData),
                       DocumentVerificationType.BvnDetailPrintout => typeof(BvnDetailPrintoutData),
                       DocumentVerificationType.StudentIdCard => typeof(StudentIdCardData),
                       DocumentVerificationType.CertificateOfOrigin => typeof(CertificateOfOriginData),
                       DocumentVerificationType.TaxClearanceCertificate => typeof(TaxClearanceCertificateData),
                       DocumentVerificationType.BusinessRegistrationDoc => typeof(BusinessRegistrationDocData),
                       _ => typeof(UnknownDocumentData)

                   }
               });

            if (string.IsNullOrWhiteSpace(dataExtractionResult?.Content))
            {
                _logger.LogWarning("Data extraction AI returned no content for document type {DocumentType}.", documentType);
                return null;
            }

            _logger.LogInformation("Data extraction AI response for {DocumentType}: {Response}", documentType, dataExtractionResult.Content);

            try
            {
                return JsonSerializer.Deserialize(dataExtractionResult.Content, expectedResponseType);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize extracted data for {DocumentType} from: {Content}", documentType, dataExtractionResult.Content);
                return null;
            }
        }


        private void LogOrchestrationHistory(IReadOnlyList<ChatMessageContent> history)
        {
            if (!_logger.IsEnabled(LogLevel.Debug)) return; // Only log if Debug is enabled

            _logger.LogDebug("--- Orchestration History ---");
            foreach (ChatMessageContent message in history)
            {
#pragma warning disable SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
                _logger.LogDebug("[{Role} - {AuthorName}]: {Content}", message.Role, message.AuthorName, message.Content);
#pragma warning restore SKEXP0001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
            }
            _logger.LogDebug("--- End Orchestration History ---");
        }

        private Type GetExpectedDataType(DocumentVerificationType documentType)
        {
            return documentType switch
            {
                DocumentVerificationType.NinSlip => typeof(NinSlipData),
                DocumentVerificationType.NinCard => typeof(NinCardData),
                DocumentVerificationType.DriverLicense => typeof(DriverLicenseData),
                DocumentVerificationType.Passport => typeof(PassportData),
                DocumentVerificationType.VotersCard => typeof(VotersCardData),
                DocumentVerificationType.UtilityBill => typeof(UtilityBillData),
                DocumentVerificationType.BvnDetailPrintout => typeof(BvnDetailPrintoutData),
                DocumentVerificationType.StudentIdCard => typeof(StudentIdCardData),
                DocumentVerificationType.CertificateOfOrigin => typeof(CertificateOfOriginData),
                DocumentVerificationType.TaxClearanceCertificate => typeof(TaxClearanceCertificateData),
                DocumentVerificationType.BusinessRegistrationDoc => typeof(BusinessRegistrationDocData),
                _ => typeof(UnknownDocumentData)
            };
        }

        // Agent Creation methods - keep them private as they are internal to this service
        private ChatCompletionAgent GetCompletenessAndCorrectnessAgent(DocumentVerificationType documentType)
        {
            return new ChatCompletionAgent
            {
                Name = $"{documentType}CompletenessCorrectnessAgent", // More descriptive name
                Description = CompletenessAndCorrectnessAgent.GetDocumentTypeDescription(documentType),
                Instructions = CompletenessAndCorrectnessAgent.GetDocumentTypeInstructions(documentType),
                Kernel = _kernel,
            };
        }

        private ChatCompletionAgent GetWorkflowInstructionAgent(DocumentVerificationType documentType)
        {
            return new ChatCompletionAgent
            {
                Name = $"{documentType}WorkflowInstructionAgent", // More descriptive name
                Description = WorkflowInstructionAgent.GetDecisionMakingInstructions(documentType), // Assuming this method exists and is descriptive
                Instructions = WorkflowInstructionAgent.GetSystemRolePrompt(), // This should be the main instruction for this agent
                Kernel = _kernel,
                Arguments = new KernelArguments(new OpenAIPromptExecutionSettings // Arguments is for execution settings for *this* agent's turn
                {
                    // Ensure this agent is instructed to return JSON matching WorkflowDecision
                    ResponseFormat = typeof(WorkflowDecision)
                })
            };
        }
        private DocumentValidationResult ValidateDriverLicense(DriverLicenseData dl, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(dl.LicenseNumber))
            {
                result.IsValid = false;
                result.Remarks = "Driver's license number is missing.";
                return result;
            }

            if (string.IsNullOrWhiteSpace(dl.FullName))
            {
                result.IsValid = false;
                result.Remarks = "Driver's full name is missing.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(dl.ExpiryDate))
            {
                bool parsed = DateTime.TryParseExact(dl.ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expiry);
                if (!parsed)
                {
                    parsed = DateTime.TryParseExact(dl.ExpiryDate, "MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out expiry);
                    if (parsed) expiry = new DateTime(expiry.Year, expiry.Month, DateTime.DaysInMonth(expiry.Year, expiry.Month));
                }

                if (parsed && expiry.Date < DateTime.UtcNow.Date)
                {
                    result.IsValid = false;
                    result.Remarks = "Driver's license has expired.";
                    result.AdditionalDetails?.Add("ExpiryCheck", $"Expired on {dl.ExpiryDate}");
                    return result;
                }
                if (!parsed)
                {
                    result.IsValid = false;
                    result.Remarks = "Driver's license expiry date format is invalid. Expected DD/MM/YYYY or MM/YYYY.";
                    result.AdditionalDetails?.Add("ExpiryFormatIssue", $"Received: {dl.ExpiryDate}");
                    return result;
                }
            }
            else
            {
                result.IsValid = false;
                result.Remarks = "Driver's license expiry date is missing.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: Driver's license appears valid.";
            result.AdditionalDetails?.Add("MockRule", "LicenseNumber present, FullName present, Not Expired");
            return result;
        }
        private async Task<DocumentValidationResult> ValidateDocumentAsync(ExtractedDocumentData documentData)
        {
            // Simulate async operation
            await Task.Delay(50 + Random.Shared.Next(100)); // Simulate network latency or processing time

            var result = new DocumentValidationResult
            {
                ValidationProvider = "MockDocumentValidationService",
                ValidationTimestamp = DateTime.UtcNow
            };

            if (documentData == null)
            {
                result.IsValid = false;
                result.Remarks = "Document data cannot be null.";
                return result;
            }

            // Specific mock validation logic per document type
            switch (documentData)
            {
                case DriverLicenseData dl:
                    return ValidateDriverLicense(dl, result);
                case PassportData pp:
                    return ValidatePassport(pp, result);
                case NinSlipData nin:
                    return ValidateNinSlip(nin, result);
                case NinCardData nin:
                    return ValidateNinCard(nin, result);
                case VotersCardData vc:
                    return ValidateVotersCard(vc, result);
                case UtilityBillData ub:
                    return ValidateUtilityBill(ub, result);
                case BvnDetailPrintoutData bvn:
                    return ValidateBvn(bvn, result);
                case StudentIdCardData sic:
                    return ValidateStudentIdCard(sic, result);
                case CertificateOfOriginData coo:
                    return ValidateCertificateOfOrigin(coo, result);
                case TaxClearanceCertificateData tcc:
                    return ValidateTaxClearanceCertificate(tcc, result);
                case BusinessRegistrationDocData brd:
                    return ValidateBusinessRegistrationDoc(brd, result);
                case UnknownDocumentData _:
                    result.IsValid = false;
                    result.Remarks = "Cannot validate document of UnknownDocumentType using mock service. Requires specific checks.";
                    break;
                default:
                    result.IsValid = false;
                    result.Remarks = $"Mock validation not implemented for document type: {documentData.GetType().Name}.";
                    break;
            }

            return result;
        }

        private DocumentValidationResult ValidatePassport(PassportData pp, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(pp.PassportNumber))
            {
                result.IsValid = false;
                result.Remarks = "Passport number is missing.";
                return result;
            }
            if (string.IsNullOrWhiteSpace(pp.FullName))
            {
                result.IsValid = false;
                result.Remarks = "Passport full name is missing.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(pp.ExpiryDate))
            {
                bool parsed = DateTime.TryParseExact(pp.ExpiryDate, "dd MMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expiry);
                if (!parsed)
                {
                    parsed = DateTime.TryParseExact(pp.ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out expiry);
                }

                if (parsed && expiry.Date < DateTime.UtcNow.Date)
                {
                    result.IsValid = false;
                    result.Remarks = "Passport has expired.";
                    result.AdditionalDetails?.Add("ExpiryCheck", $"Expired on {pp.ExpiryDate}");
                    return result;
                }
                if (!parsed)
                {
                    result.IsValid = false;
                    result.Remarks = "Passport expiry date format is invalid. Expected DD MMM YYYY or DD/MM/YYYY.";
                    result.AdditionalDetails?.Add("ExpiryFormatIssue", $"Received: {pp.ExpiryDate}");
                    return result;
                }
            }
            else
            {
                result.IsValid = false;
                result.Remarks = "Passport expiry date is missing.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: Passport appears valid.";
            result.AdditionalDetails?.Add("MockRule", "PassportNumber present, FullName present, Not Expired");
            return result;
        }

        private DocumentValidationResult ValidateNinSlip(NinSlipData nin, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(nin.Nin) || nin.Nin.Length != 11 || !nin.Nin.All(char.IsDigit))
            {
                result.IsValid = false;
                result.Remarks = "NIN is missing, not 11 digits, or contains non-numeric characters.";
                return result;
            }
            if (string.IsNullOrWhiteSpace(nin.FullName) && (string.IsNullOrWhiteSpace(nin.FirstName) || string.IsNullOrWhiteSpace(nin.Surname)))
            {
                result.IsValid = false;
                result.Remarks = "NIN slip name information is incomplete.";
                return result;
            }

            if (nin.Nin == "12345678900") // Mock blacklisted NIN
            {
                result.IsValid = false;
                result.Remarks = "Mock validation: NIN is on a watchlist.";
                result.AdditionalDetails?.Add("WatchlistCheck", "Failed");
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: NIN Slip appears valid.";
            result.AdditionalDetails?.Add("MockRule", "NIN format valid, Name present, Not on mock watchlist");
            return result;
        }
        private DocumentValidationResult ValidateNinCard(NinCardData nin, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(nin.Nin) || nin.Nin.Length != 11 || !nin.Nin.All(char.IsDigit))
            {
                result.IsValid = false;
                result.Remarks = "NIN is missing, not 11 digits, or contains non-numeric characters.";
                return result;
            }
            if (string.IsNullOrWhiteSpace(nin.FullName) && (string.IsNullOrWhiteSpace(nin.FirstName) || string.IsNullOrWhiteSpace(nin.Surname)))
            {
                result.IsValid = false;
                result.Remarks = "NIN slip name information is incomplete.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: NIN Slip appears valid.";
            result.AdditionalDetails?.Add("MockRule", "NIN format valid, Name present, Not on mock watchlist");
            return result;
        }

        private DocumentValidationResult ValidateVotersCard(VotersCardData vc, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(vc.Vin))
            {
                result.IsValid = false;
                result.Remarks = "Voter Identification Number (VIN) is missing.";
                return result;
            }
            if (string.IsNullOrWhiteSpace(vc.FullName))
            {
                result.IsValid = false;
                result.Remarks = "Voter's full name is missing.";
                return result;
            }
            if (!string.IsNullOrWhiteSpace(vc.State) && vc.State.Equals("FictionalState", StringComparison.OrdinalIgnoreCase))
            {
                result.IsValid = false;
                result.Remarks = "Voter's card from 'FictionalState' are not accepted by mock validator.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: Voter's Card appears valid.";
            result.AdditionalDetails?.Add("MockRule", "VIN and FullName present. State is not 'FictionalState'.");
            return result;
        }

        private DocumentValidationResult ValidateUtilityBill(UtilityBillData ub, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(ub.CustomerName) || string.IsNullOrWhiteSpace(ub.ServiceAddress))
            {
                result.IsValid = false;
                result.Remarks = "Utility bill is missing Customer Name or Service Address.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(ub.BillDate))
            {
                bool parsed = DateTime.TryParseExact(ub.BillDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime billDt);
                if (!parsed)
                {
                    parsed = DateTime.TryParseExact(ub.BillDate, "MMMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out billDt);
                    if (parsed) billDt = new DateTime(billDt.Year, billDt.Month, 1); // Use first day for month-year format
                }

                if (parsed && billDt < DateTime.UtcNow.AddMonths(-6).Date)
                {
                    result.AdditionalDetails?.Add("AgeCheck", $"Bill date ({ub.BillDate}) is older than 6 months.");
                    result.Remarks = "Mock validation: Utility Bill is valid but may be considered stale (older than 6 months).";
                }
                else if (!parsed)
                {
                    result.IsValid = false; // Or just add remark if leniency is desired
                    result.Remarks = "Utility bill date format is invalid. Expected DD/MM/YYYY or MMMM YYYY.";
                    result.AdditionalDetails?.Add("DateFormatIssue", $"Received: {ub.BillDate}");
                    return result;
                }
                else
                {
                    result.Remarks = "Mock validation: Utility Bill appears valid and recent.";
                }
            }
            else
            {
                result.IsValid = false; // Bill date is crucial for most utility bill validations
                result.Remarks = "Utility bill date is missing.";
                return result;
            }

            result.IsValid = true;
            if (string.IsNullOrWhiteSpace(result.Remarks))
            {
                result.Remarks = "Mock validation: Utility Bill appears valid.";
            }
            return result;
        }

        private DocumentValidationResult ValidateBvn(BvnDetailPrintoutData bvn, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(bvn.Bvn) || bvn.Bvn.Length != 11 || !bvn.Bvn.All(char.IsDigit))
            {
                result.IsValid = false;
                result.Remarks = "BVN is missing, not 11 digits, or contains non-numeric characters.";
                return result;
            }
            if (string.IsNullOrWhiteSpace(bvn.FullName))
            {
                result.IsValid = false;
                result.Remarks = "BVN holder's full name is missing.";
                return result;
            }
            if (bvn.Bvn.StartsWith("000"))
            { // Mock invalid BVN prefix
                result.IsValid = false;
                result.Remarks = "Mock validation: BVNs starting with '000' are considered invalid.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: BVN Detail Printout appears valid.";
            result.AdditionalDetails?.Add("MockRule", "BVN format valid, FullName present, Not starting with '000'");
            return result;
        }

        private DocumentValidationResult ValidateStudentIdCard(StudentIdCardData sic, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(sic.StudentName) || string.IsNullOrWhiteSpace(sic.StudentIdNumber) || string.IsNullOrWhiteSpace(sic.InstitutionName))
            {
                result.IsValid = false;
                result.Remarks = "Student ID card is missing Student Name, ID Number, or Institution Name.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(sic.ExpiryDate))
            {
                bool parsed = DateTime.TryParseExact(sic.ExpiryDate, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime expiry);
                if (!parsed)
                {
                    parsed = DateTime.TryParseExact(sic.ExpiryDate, "MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out expiry);
                    if (parsed) expiry = new DateTime(expiry.Year, expiry.Month, DateTime.DaysInMonth(expiry.Year, expiry.Month));
                }

                if (parsed && expiry.Date < DateTime.UtcNow.Date)
                {
                    result.IsValid = false;
                    result.Remarks = "Student ID card has expired.";
                    result.AdditionalDetails?.Add("ExpiryCheck", $"Expired on {sic.ExpiryDate}");
                    return result;
                }
                if (!parsed)
                {
                    result.AdditionalDetails?.Add("ExpiryFormatIssue", $"Could not parse expiry date: {sic.ExpiryDate}. Expected DD/MM/YYYY or MM/YYYY. Validation continues assuming no expiry if unparsable.");
                    result.Remarks = "Student ID card has key fields present; expiry date format unrecognized.";
                    // Not failing validation for unparsable expiry date in mock, just noting it.
                }
            }
            // If ExpiryDate is null/whitespace, or unparsable, mock assumes it's okay or doesn't factor it in for failure.

            if ("Fake University".Equals(sic.InstitutionName, StringComparison.OrdinalIgnoreCase))
            {
                result.IsValid = false;
                result.Remarks = "Mock validation: Student IDs from 'Fake University' are not accepted.";
                return result;
            }

            result.IsValid = true;
            if (string.IsNullOrWhiteSpace(result.Remarks)) result.Remarks = "Mock validation: Student ID Card appears valid.";
            else result.Remarks += " Overall mock validation: Student ID Card appears valid based on other criteria.";
            result.AdditionalDetails?.Add("MockRule", "Key fields present, not 'Fake University'. Expiry checked if parsable.");
            return result;
        }

        private DocumentValidationResult ValidateCertificateOfOrigin(CertificateOfOriginData coo, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(coo.ApplicantName) || string.IsNullOrWhiteSpace(coo.LocalGovernmentArea) || string.IsNullOrWhiteSpace(coo.StateOfOrigin))
            {
                result.IsValid = false;
                result.Remarks = "Certificate of Origin is missing Applicant Name, LGA, or State of Origin.";
                return result;
            }
            if ("Lost State".Equals(coo.StateOfOrigin, StringComparison.OrdinalIgnoreCase))
            {
                result.IsValid = false;
                result.Remarks = "Mock validation: Certificates of Origin from 'Lost State' are not valid.";
                return result;
            }

            result.IsValid = true;
            result.Remarks = "Mock validation: Certificate of Origin appears valid.";
            result.AdditionalDetails?.Add("MockRule", "Key fields present, State of Origin not 'Lost State'.");
            return result;
        }

        private DocumentValidationResult ValidateTaxClearanceCertificate(TaxClearanceCertificateData tcc, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(tcc.TaxpayerName) || string.IsNullOrWhiteSpace(tcc.Tin) || string.IsNullOrWhiteSpace(tcc.CertificateNumber))
            {
                result.IsValid = false;
                result.Remarks = "Tax Clearance Certificate is missing Taxpayer Name, TIN, or Certificate Number.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(tcc.PeriodOfClearanceEndYear))
            {
                if (int.TryParse(tcc.PeriodOfClearanceEndYear, out int endYear) && endYear < 2022) // More recent threshold
                {
                    result.AdditionalDetails?.Add("PeriodCheck", $"Clearance period ends in {endYear}, which is before 2022.");
                    result.Remarks = "Mock validation: TCC is valid but for a period ending before 2022.";
                }
                else if (!int.TryParse(tcc.PeriodOfClearanceEndYear, out _))
                {
                    result.IsValid = false;
                    result.Remarks = "Tax Clearance Certificate has an invalid format for PeriodOfClearanceEndYear. Expected YYYY.";
                    return result;
                }
            }
            else
            {
                result.IsValid = false; // End year is typically essential
                result.Remarks = "Tax Clearance Certificate is missing PeriodOfClearanceEndYear.";
                return result;
            }

            result.IsValid = true;
            if (string.IsNullOrWhiteSpace(result.Remarks)) result.Remarks = "Mock validation: Tax Clearance Certificate appears valid.";
            result.AdditionalDetails?.Add("MockRule", "Key fields present, End Year format YYYY and not before 2022 (mock rule).");
            return result;
        }
        private DocumentValidationResult ValidateBusinessRegistrationDoc(BusinessRegistrationDocData brd, DocumentValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(brd.CompanyName) || string.IsNullOrWhiteSpace(brd.RegistrationNumber))
            {
                result.IsValid = false;
                result.Remarks = "Business Registration Document is missing Company Name or Registration Number.";
                return result;
            }

            if (!string.IsNullOrWhiteSpace(brd.DateOfRegistration))
            {
                if (DateTime.TryParseExact(brd.DateOfRegistration, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime regDate))
                {
                    if (regDate.Year < 1990)
                    {
                        result.AdditionalDetails?.Add("RegistrationDateCheck", $"Company registered in {regDate.Year}, before 1990.");
                        result.Remarks = "Mock validation: Business Registration is valid but registration date is very old (before 1990).";
                    }
                }
                else
                {
                    result.IsValid = false;
                    result.Remarks = "Business Registration Document has an invalid DateOfRegistration format. Expected DD/MM/YYYY.";
                    return result;
                }
            }
            else
            {
                result.IsValid = false; // Registration date usually important
                result.Remarks = "Business Registration Document is missing DateOfRegistration.";
                return result;
            }

            if (brd.Directors == null || brd.Directors.Count == 0)
            {
                result.IsValid = false;
                result.Remarks = "Mock validation: Business Registration Document must have at least one director listed.";
                return result;
            }

            result.IsValid = true;
            if (string.IsNullOrWhiteSpace(result.Remarks)) result.Remarks = "Mock validation: Business Registration Document appears valid.";
            result.AdditionalDetails?.Add("MockRule", "Key fields present, DateOfRegistration valid (if present) and not pre-1990, at least one director.");
            return result;
        }

        public async Task<bool> VerifyKdidWithFace(byte[] imageBytes, long kdid)
        {
            var storedImage = await _imageUploadService.GetUploadedImage("userimagescontainer", kdid.ToString());
            if (storedImage == null) return false;
            var result = await _faceCompareService.CompareFacesAsync(imageBytes, storedImage);
            return result > FACIAL_COMPARISON_CONFIDENCE_THRESHOLD;
        }
    }
}
#pragma warning restore SKEXP0110
