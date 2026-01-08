using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;

namespace AiAgents.Application.Services;

/// <summary>
/// Generates actionable recommendations based on diagnosis results.
/// </summary>
public sealed class RecommendationService : IRecommendationService
{
    public Task<List<Recommendation>> GenerateRecommendationsAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        var recommendations = new List<Recommendation>();

        // Generate recommendations based on risk level
        if (diagnosisCase.OverallRiskLevel == RiskLevel.STOP_DRIVING)
        {
            recommendations.Add(CreateImmediateActionRecommendation(diagnosisCase));
        }

        // Generate fault-specific recommendations
        var sortedFaults = diagnosisCase.PossibleFaults
            .OrderByDescending(f => f.Probability.Probability)
            .ThenByDescending(f => f.RiskLevel)
            .ToList();

        foreach (var fault in sortedFaults)
        {
            var recommendation = CreateFaultRecommendation(fault);
            recommendation.AssociateFault(fault.Id);
            recommendations.Add(recommendation);
        }

        // Add preventive maintenance if no critical issues
        if (diagnosisCase.OverallRiskLevel == RiskLevel.SAFE && !recommendations.Any())
        {
            recommendations.Add(CreatePreventiveMaintenanceRecommendation(diagnosisCase));
        }

        return Task.FromResult(recommendations);
    }

    private Recommendation CreateImmediateActionRecommendation(DiagnosisCase diagnosisCase)
    {
        var criticalFaults = string.Join(", ",
            diagnosisCase.GetCriticalFaults().Select(f => f.Name));

        return new Recommendation(
            "URGENT: Stop Driving Immediately",
            $"Critical fault(s) detected: {criticalFaults}. " +
            "Have vehicle towed to a certified mechanic. Do not attempt to drive.",
            RiskLevel.STOP_DRIVING,
            estimatedCostMin: 500,
            estimatedCostMax: 3000);
    }

    private Recommendation CreateFaultRecommendation(PossibleFault fault)
    {
        var (minCost, maxCost) = EstimateRepairCost(fault);

        var description = $"{fault.Description} " +
                         $"(Confidence: {fault.Probability.Probability:P0}). ";

        description += fault.RiskLevel switch
        {
            RiskLevel.STOP_DRIVING => "Schedule immediate repair with certified technician.",
            RiskLevel.CHECK_SOON => "Address at next service appointment within 1-2 weeks.",
            RiskLevel.SAFE => "Monitor condition and address during routine maintenance.",
            _ => "Consult with mechanic for assessment."
        };

        return new Recommendation(
            $"Address {fault.Name}",
            description,
            fault.RiskLevel,
            minCost,
            maxCost);
    }

    private Recommendation CreatePreventiveMaintenanceRecommendation(DiagnosisCase diagnosisCase)
    {
        return new Recommendation(
            "Preventive Maintenance",
            $"No critical issues detected. Continue regular maintenance schedule based on " +
            $"vehicle mileage ({diagnosisCase.VehicleContext.Mileage:N0} miles).",
            RiskLevel.SAFE,
            estimatedCostMin: 100,
            estimatedCostMax: 300);
    }

    private (int minCost, int maxCost) EstimateRepairCost(PossibleFault fault)
    {
        // Simple heuristic-based cost estimation
        var baseMultiplier = fault.RiskLevel switch
        {
            RiskLevel.STOP_DRIVING => 1.5,
            RiskLevel.CHECK_SOON => 1.0,
            RiskLevel.SAFE => 0.5,
            _ => 1.0
        };

        var baseCost = 200;
        var minCost = (int)(baseCost * baseMultiplier);
        var maxCost = (int)(baseCost * baseMultiplier * 3);

        return (minCost, maxCost);
    }
}