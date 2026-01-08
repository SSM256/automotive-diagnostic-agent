namespace AiAgents.Web.DTOs;

/// <summary>
/// Response containing agent status information.
/// </summary>
public sealed class AgentStatusResponse
{
    public bool IsRunning { get; set; }
    public int PendingCases { get; set; }
    public int TotalCasesProcessed { get; set; }
    public int SuccessfulDiagnoses { get; set; }
    public double OverallAccuracy { get; set; }
    public DateTimeOffset LastUpdated { get; set; }
}