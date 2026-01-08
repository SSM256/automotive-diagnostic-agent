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

namespace AiAgents.Application.Services;

/// <summary>
/// Simple heuristic-based learning from diagnosis outcomes (LEARN phase).
/// </summary>
public sealed class LearningService : ILearningService
{
    private readonly IFaultKnowledgeRepository _knowledgeRepository;
    private readonly ISymptomRepository _symptomRepository;
    private LearningMetrics _metrics = new();

    public LearningService(
        IFaultKnowledgeRepository knowledgeRepository,
        ISymptomRepository symptomRepository)
    {
        _knowledgeRepository = knowledgeRepository ?? throw new ArgumentNullException(nameof(knowledgeRepository));
        _symptomRepository = symptomRepository ?? throw new ArgumentNullException(nameof(symptomRepository));
    }

    public async Task LearnFromCaseAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        if (diagnosisCase.Status != DiagnosisCaseStatus.Completed)
            return; // Only learn from completed cases

        _metrics.TotalCasesProcessed++;

        // Learn from each identified fault
        foreach (var fault in diagnosisCase.PossibleFaults)
        {
            await LearnFromFaultAsync(fault, diagnosisCase, cancellationToken);
        }

        // Update symptom patterns
        await UpdateSymptomPatternsAsync(diagnosisCase, cancellationToken);

        _metrics.LastUpdated = DateTimeOffset.UtcNow;
    }

    public async Task UpdateFaultKnowledgeAsync(
        FaultKnowledge knowledge,
        bool wasAccurate,
        CancellationToken cancellationToken = default)
    {
        if (knowledge == null)
            throw new ArgumentNullException(nameof(knowledge));

        knowledge.IncrementObservation(wasAccurate);

        // Adjust base probability based on accuracy
        if (knowledge.ObservationCount >= 5)
        {
            var accuracy = knowledge.GetAccuracy();

            // Increase base probability if consistently accurate
            if (accuracy > 0.7)
            {
                knowledge.BaseProbability = Math.Min(0.6, knowledge.BaseProbability + 0.05);
            }
            // Decrease if consistently inaccurate
            else if (accuracy < 0.3)
            {
                knowledge.BaseProbability = Math.Max(0.1, knowledge.BaseProbability - 0.05);
            }
        }

        await _knowledgeRepository.AddOrUpdateAsync(knowledge, cancellationToken);

        // Update metrics
        var faultKey = knowledge.FaultCode.Code;
        _metrics.FaultAccuracy[faultKey] = knowledge.GetAccuracy();
    }

    public Task<LearningMetrics> GetMetricsAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_metrics);
    }

    private async Task LearnFromFaultAsync(
        PossibleFault fault,
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken)
    {
        var knowledge = await _knowledgeRepository.GetByFaultCodeAsync(fault.FaultCode, cancellationToken);

        if (knowledge == null)
        {
            // Create new knowledge entry
            knowledge = new FaultKnowledge
            {
                FaultCode = fault.FaultCode,
                Name = fault.Name,
                Description = fault.Description,
                DefaultRiskLevel = fault.RiskLevel,
                BaseProbability = 0.2,
                CommonSymptomPatterns = new List<string>()
            };
        }

        // Extract symptom patterns
        foreach (var symptomId in fault.RelatedSymptomIds)
        {
            var symptom = diagnosisCase.Symptoms.FirstOrDefault(s => s.Id == symptomId);
            if (symptom != null)
            {
                var keywords = ExtractKeywords(symptom.Description);
                foreach (var keyword in keywords)
                {
                    if (!knowledge.CommonSymptomPatterns.Contains(keyword))
                    {
                        knowledge.CommonSymptomPatterns.Add(keyword);
                    }
                }
            }
        }

        // Assume high-probability faults were accurate (simple heuristic)
        var wasLikelyAccurate = fault.Probability.Probability > 0.6;
        await UpdateFaultKnowledgeAsync(knowledge, wasLikelyAccurate, cancellationToken);

        // Update frequency metrics
        var faultKey = fault.FaultCode.Code;
        _metrics.FaultFrequency[faultKey] = _metrics.FaultFrequency.GetValueOrDefault(faultKey) + 1;

        if (wasLikelyAccurate)
        {
            _metrics.SuccessfulDiagnoses++;
        }
    }

    private async Task UpdateSymptomPatternsAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken)
    {
        // Learn correlations between symptoms and faults
        foreach (var symptom in diagnosisCase.Symptoms)
        {
            if (symptom.RelatedFaultCode != null)
            {
                var knowledge = await _knowledgeRepository.GetByFaultCodeAsync(
                    symptom.RelatedFaultCode,
                    cancellationToken);

                if (knowledge != null)
                {
                    var keywords = ExtractKeywords(symptom.Description);
                    foreach (var keyword in keywords)
                    {
                        if (!knowledge.CommonSymptomPatterns.Contains(keyword))
                        {
                            knowledge.CommonSymptomPatterns.Add(keyword);
                            await _knowledgeRepository.AddOrUpdateAsync(knowledge, cancellationToken);
                        }
                    }
                }
            }
        }
    }

    private List<string> ExtractKeywords(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return new List<string>();

        // Simple keyword extraction: split and filter
        var stopWords = new HashSet<string> { "the", "a", "an", "is", "are", "was", "were", "has", "have" };

        var words = description.ToLowerInvariant()
            .Split(new[] { ' ', ',', '.', ';', ':', '!', '?' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 3 && !stopWords.Contains(w))
            .Distinct()
            .Take(5) // Top 5 keywords
            .ToList();

        return words;
    }
}