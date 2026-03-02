using System;
using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Agents.Models;

[JsonConverter(typeof(JsonStringEnumConverter))] // Ensure enums are serialized as strings
public enum RequiredActionType
{
    None,
    RequestImprovedImage, // e.g., blurry document
    RequestMissingInformation, // e.g., crucial field not found by AI
    ReviewManually, // AI is unsure, human intervention needed
    Error, // System error during processing
    FaceMismatch, // If face comparison was done and failed
    InvalidDocumentType // If the document type is not supported or recognized
}

public class WorkflowDecision
{
    [Description("Workflow can proceed?")]
    public bool CanProceed { get; set; }
    [Description("User-friendly message")]
    public string UserMessage { get; set; } = string.Empty;
    [Description("Required action, if any. None, RequestImprovedImage, RequestMissingInformation, ReviewManually, Error")]
    public RequiredActionType ActionRequired { get; set; } = RequiredActionType.None;
}
