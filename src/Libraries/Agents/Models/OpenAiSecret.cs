using System;

namespace Agents.Models;

public class OpenAiSecret
{
    public string? ApiKey { get; set; }
    public string? ApiModel { get; set; }
    public string? ApiEndpoint { get; set; }
}
