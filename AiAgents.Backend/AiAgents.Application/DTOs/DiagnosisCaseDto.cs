using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Enums;

namespace AiAgents.Application.DTOs;

/// <summary>
/// Data transfer object for diagnosis case summary.
/// </summary>
public sealed class DiagnosisCaseDto
{
    public Guid Id { get; set; }
    public string VehicleVin { get; set; } = string.Empty;
    public DiagnosisCaseStatus Status { get; set; }
    public RiskLevel OverallRiskLevel { get; set; }
    public int SymptomCount { get; set; }
    public int FaultCount { get; set; }
    public int RecommendationCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}