using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.DTOs;
using AiAgents.Domain.Enums;

namespace AiAgents.Application.Models;

/// <summary>
/// Result of a single agent tick/step execution.
/// </summary>
public sealed class DiagnosisTickResult
{
    public Guid CaseId { get; set; }
    public DiagnosisCaseStatus InitialStatus { get; set; }
    public DiagnosisCaseStatus FinalStatus { get; set; }
    public int FaultsIdentified { get; set; }
    public int RecommendationsGenerated { get; set; }
    public RiskLevel OverallRisk { get; set; }
    public bool LearningApplied { get; set; }
    public DateTimeOffset ProcessedAt { get; set; } = DateTimeOffset.UtcNow;
    public TimeSpan ProcessingDuration { get; set; }
    public string? Notes { get; set; }

    public static DiagnosisTickResult FromCase(
        Guid caseId,
        DiagnosisCaseStatus initialStatus,
        DiagnosisCaseStatus finalStatus,
        int faultsIdentified,
        int recommendationsGenerated,
        RiskLevel overallRisk,
        bool learningApplied,
        TimeSpan duration,
        string? notes = null)
    {
        return new DiagnosisTickResult
        {
            CaseId = caseId,
            InitialStatus = initialStatus,
            FinalStatus = finalStatus,
            FaultsIdentified = faultsIdentified,
            RecommendationsGenerated = recommendationsGenerated,
            OverallRisk = overallRisk,
            LearningApplied = learningApplied,
            ProcessingDuration = duration,
            Notes = notes
        };
    }
}