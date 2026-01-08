using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Enums;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Application.Models;

/// <summary>
/// Learned knowledge about a specific fault pattern.
/// </summary>
public sealed class FaultKnowledge
{
    public FaultCode FaultCode { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public RiskLevel DefaultRiskLevel { get; set; }
    public double BaseProbability { get; set; }
    public List<string> CommonSymptomPatterns { get; set; } = new();
    public int ObservationCount { get; set; }
    public int CorrectDiagnosisCount { get; set; }
    public DateTimeOffset LastUpdated { get; set; }

    public double GetAccuracy()
    {
        return ObservationCount == 0 ? 0.0 : (double)CorrectDiagnosisCount / ObservationCount;
    }

    public void IncrementObservation(bool wasCorrect)
    {
        ObservationCount++;
        if (wasCorrect)
        {
            CorrectDiagnosisCount++;
        }
        LastUpdated = DateTimeOffset.UtcNow;
    }
}