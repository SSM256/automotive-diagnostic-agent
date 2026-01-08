namespace AiAgents.Web.DTOs;

/// <summary>
/// Response after submitting symptoms.
/// </summary>
public sealed class SubmitSymptomsResponse
{
    public Guid CaseId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset SubmittedAt { get; set; } = DateTimeOffset.UtcNow;
}