using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Application.Models;
using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Application.Services;

/// <summary>
/// Core analysis logic for diagnosing vehicle issues (THINK phase).
/// </summary>
public sealed class DiagnosisAnalysisService : IDiagnosisAnalysisService
{
    private readonly IFaultKnowledgeRepository _knowledgeRepository;
    private readonly ISymptomRepository _symptomRepository;

    public DiagnosisAnalysisService(
        IFaultKnowledgeRepository knowledgeRepository,
        ISymptomRepository symptomRepository)
    {
        _knowledgeRepository = knowledgeRepository ?? throw new ArgumentNullException(nameof(knowledgeRepository));
        _symptomRepository = symptomRepository ?? throw new ArgumentNullException(nameof(symptomRepository));
    }

    public async Task<AnalysisResult> AnalyzeCaseAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        var result = new AnalysisResult();
        var allKnowledge = await _knowledgeRepository.GetAllAsync(cancellationToken);

        // Analyze each known fault against the symptoms
        foreach (var knowledge in allKnowledge)
        {
            var probability = await CalculateFaultProbabilityAsync(diagnosisCase, knowledge, cancellationToken);

            // Only include faults with meaningful probability (>10%)
            if (probability > 0.1)
            {
                var faultProbability = new FaultProbability(
                    knowledge.FaultCode,
                    knowledge.Description,
                    probability,
                    $"Matched based on symptom patterns and historical data (accuracy: {knowledge.GetAccuracy():P0})");

                var possibleFault = new PossibleFault(
                    knowledge.FaultCode,
                    knowledge.Name,
                    knowledge.Description,
                    knowledge.DefaultRiskLevel,
                    faultProbability);

                // Associate related symptoms
                foreach (var symptom in diagnosisCase.Symptoms)
                {
                    possibleFault.AssociateSymptom(symptom.Id);
                }

                result.IdentifiedFaults.Add(possibleFault);
            }
        }

        // Calculate symptom relevance scores
        foreach (var symptom in diagnosisCase.Symptoms)
        {
            var relevance = CalculateSymptomRelevance(symptom, result.IdentifiedFaults);
            result.SymptomRelevanceScores[symptom.Id] = relevance;
        }

        result.AnalysisNotes = GenerateAnalysisNotes(diagnosisCase, result);

        return result;
    }

    public async Task<double> CalculateFaultProbabilityAsync(
        DiagnosisCase diagnosisCase,
        FaultKnowledge faultKnowledge,
        CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null || faultKnowledge == null)
            return 0.0;

        double probability = faultKnowledge.BaseProbability;

        // Heuristic 1: Check for fault code matches in symptoms
        var hasFaultCodeMatch = diagnosisCase.Symptoms.Any(s =>
            s.RelatedFaultCode != null &&
            s.RelatedFaultCode.Code == faultKnowledge.FaultCode.Code);

        if (hasFaultCodeMatch)
        {
            probability += 0.4; // Strong indicator
        }

        // Heuristic 2: Symptom pattern matching
        var matchedPatterns = 0;
        foreach (var pattern in faultKnowledge.CommonSymptomPatterns)
        {
            var hasPattern = diagnosisCase.Symptoms.Any(s =>
                s.Description.Contains(pattern, StringComparison.OrdinalIgnoreCase));

            if (hasPattern)
            {
                matchedPatterns++;
            }
        }

        if (faultKnowledge.CommonSymptomPatterns.Any())
        {
            var patternMatchRatio = (double)matchedPatterns / faultKnowledge.CommonSymptomPatterns.Count;
            probability += patternMatchRatio * 0.3;
        }

        // Heuristic 3: Severity weighting
        var criticalSymptoms = diagnosisCase.Symptoms.Count(s => s.Severity >= SymptomSeverity.Severe);
        if (criticalSymptoms > 0 && faultKnowledge.DefaultRiskLevel == RiskLevel.STOP_DRIVING)
        {
            probability += 0.15;
        }

        // Heuristic 4: Historical accuracy boost
        if (faultKnowledge.ObservationCount >= 10)
        {
            var accuracyBoost = (faultKnowledge.GetAccuracy() - 0.5) * 0.2; // -0.1 to +0.1
            probability += accuracyBoost;
        }

        // Normalize to [0, 1]
        return Math.Clamp(probability, 0.0, 1.0);
    }

    private double CalculateSymptomRelevance(Symptom symptom, List<PossibleFault> faults)
    {
        if (!faults.Any())
            return 0.0;

        // Symptom is relevant if it's associated with high-probability faults
        var maxRelevance = faults
            .Where(f => f.RelatedSymptomIds.Contains(symptom.Id))
            .Select(f => f.Probability.Probability)
            .DefaultIfEmpty(0.0)
            .Max();

        return maxRelevance;
    }

    private string GenerateAnalysisNotes(DiagnosisCase diagnosisCase, AnalysisResult result)
    {
        var notes = $"Analyzed {diagnosisCase.Symptoms.Count} symptom(s). ";
        notes += $"Identified {result.IdentifiedFaults.Count} possible fault(s). ";

        if (result.IdentifiedFaults.Any())
        {
            var topFault = result.IdentifiedFaults.OrderByDescending(f => f.Probability.Probability).First();
            notes += $"Most likely: {topFault.Name} ({topFault.Probability.Probability:P0} confidence).";
        }
        else
        {
            notes += "No strong fault patterns detected. May require manual inspection.";
        }

        return notes;
    }
}