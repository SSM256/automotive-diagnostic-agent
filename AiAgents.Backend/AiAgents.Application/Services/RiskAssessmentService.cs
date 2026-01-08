using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Application.Models;
using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;

namespace AiAgents.Application.Services;

/// <summary>
/// Evaluates risk levels for diagnosed faults.
/// </summary>
public sealed class RiskAssessmentService : IRiskAssessmentService
{
    public Task<RiskAssessment> AssessRiskAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        var assessment = new RiskAssessment
        {
            OverallRisk = diagnosisCase.OverallRiskLevel
        };

        // Analyze each fault for risk factors
        foreach (var fault in diagnosisCase.PossibleFaults)
        {
            var impactScore = CalculateImpactScore(fault);

            var riskFactor = new RiskFactor
            {
                Description = $"{fault.Name}: {fault.Description}",
                Severity = fault.RiskLevel,
                ImpactScore = impactScore
            };

            assessment.RiskFactors.Add(riskFactor);
        }

        // Determine if immediate action is required
        assessment.RequiresImmediateAction = RequiresImmediateAction(diagnosisCase);

        // Generate summary
        assessment.Summary = GenerateRiskSummary(diagnosisCase, assessment);

        return Task.FromResult(assessment);
    }

    public bool RequiresImmediateAction(DiagnosisCase diagnosisCase)
    {
        if (diagnosisCase == null)
            return false;

        // Immediate action required if any STOP_DRIVING risk with high probability
        var criticalFaults = diagnosisCase.GetCriticalFaults().ToList();

        return criticalFaults.Any(f => f.Probability.Probability > 0.5);
    }

    private double CalculateImpactScore(PossibleFault fault)
    {
        // Impact score combines probability and risk level
        var riskMultiplier = fault.RiskLevel switch
        {
            RiskLevel.SAFE => 0.3,
            RiskLevel.CHECK_SOON => 0.6,
            RiskLevel.STOP_DRIVING => 1.0,
            _ => 0.5
        };

        return fault.Probability.Probability * riskMultiplier;
    }

    private string GenerateRiskSummary(DiagnosisCase diagnosisCase, RiskAssessment assessment)
    {
        return diagnosisCase.OverallRiskLevel switch
        {
            RiskLevel.SAFE => "Vehicle appears safe to operate. No critical issues detected.",

            RiskLevel.CHECK_SOON =>
                $"Vehicle should be serviced soon. {assessment.RiskFactors.Count} issue(s) identified that may worsen over time.",

            RiskLevel.STOP_DRIVING =>
                $"CRITICAL: Do not drive this vehicle. {diagnosisCase.GetCriticalFaults().Count()} critical fault(s) detected that pose immediate safety risk.",

            _ => "Risk assessment incomplete."
        };
    }
}