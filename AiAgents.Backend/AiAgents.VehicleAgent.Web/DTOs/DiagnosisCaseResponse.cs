namespace AiAgents.Web.DTOs;

/// <summary>
/// Response containing diagnosis case details.
/// </summary>
public sealed class DiagnosisCaseResponse
{
    public Guid CaseId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string OverallRiskLevel { get; set; } = string.Empty;
    public VehicleInfo Vehicle { get; set; } = null!;
    public List<SymptomInfo> Symptoms { get; set; } = new();
    public List<FaultInfo> PossibleFaults { get; set; } = new();
    public List<RecommendationInfo> Recommendations { get; set; } = new();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
}

public sealed class FaultInfo
{
    public string FaultCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = string.Empty;
    public double Probability { get; set; }
}

public sealed class RecommendationInfo
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public int EstimatedCostMin { get; set; }
    public int EstimatedCostMax { get; set; }
}
