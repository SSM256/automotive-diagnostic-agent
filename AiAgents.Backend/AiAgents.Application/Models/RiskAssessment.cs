using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Enums;

namespace AiAgents.Application.Models;

/// <summary>
/// Comprehensive risk assessment for a diagnosis case.
/// </summary>
public sealed class RiskAssessment
{
    public RiskLevel OverallRisk { get; set; }
    public List<RiskFactor> RiskFactors { get; set; } = new();
    public string Summary { get; set; } = string.Empty;
    public bool RequiresImmediateAction { get; set; }
    public DateTimeOffset AssessedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class RiskFactor
{
    public string Description { get; set; } = string.Empty;
    public RiskLevel Severity { get; set; }
    public double ImpactScore { get; set; }
}