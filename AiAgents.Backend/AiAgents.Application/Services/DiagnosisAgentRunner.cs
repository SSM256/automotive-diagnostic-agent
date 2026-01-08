using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Application.Models;
using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;

namespace AiAgents.Application.Services;

/// <summary>
/// Orchestrates the Sense → Think → Act → Learn cycle for diagnosis agent.
/// Processes ONE case per step.
/// </summary>
public sealed class DiagnosisAgentRunner
{
    private readonly IDiagnosisCaseQueueService _queueService;
    private readonly IDiagnosisAnalysisService _analysisService;
    private readonly IRiskAssessmentService _riskAssessmentService;
    private readonly IRecommendationService _recommendationService;
    private readonly ILearningService _learningService;
    private readonly IDiagnosisCaseRepository _caseRepository;

    public DiagnosisAgentRunner(
        IDiagnosisCaseQueueService queueService,
        IDiagnosisAnalysisService analysisService,
        IRiskAssessmentService riskAssessmentService,
        IRecommendationService recommendationService,
        ILearningService learningService,
        IDiagnosisCaseRepository caseRepository)
    {
        _queueService = queueService ?? throw new ArgumentNullException(nameof(queueService));
        _analysisService = analysisService ?? throw new ArgumentNullException(nameof(analysisService));
        _riskAssessmentService = riskAssessmentService ?? throw new ArgumentNullException(nameof(riskAssessmentService));
        _recommendationService = recommendationService ?? throw new ArgumentNullException(nameof(recommendationService));
        _learningService = learningService ?? throw new ArgumentNullException(nameof(learningService));
        _caseRepository = caseRepository ?? throw new ArgumentNullException(nameof(caseRepository));
    }

    /// <summary>
    /// Executes ONE agent reasoning cycle: Sense → Think → Act → Learn.
    /// Returns null if no work is available.
    /// </summary>
    public async Task<DiagnosisTickResult?> StepAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();

        // ==================== SENSE ====================
        // Fetch ONE open diagnosis case
        var diagnosisCase = await SenseAsync(cancellationToken);

        if (diagnosisCase == null)
        {
            return null; // No work available
        }

        var initialStatus = diagnosisCase.Status;

        try
        {
            // ==================== THINK ====================
            // Analyze symptoms and identify possible faults
            var analysisResult = await ThinkAsync(diagnosisCase, cancellationToken);

            // ==================== ACT ====================
            // Update case with findings and generate recommendations
            await ActAsync(diagnosisCase, analysisResult, cancellationToken);

            // ==================== LEARN ====================
            // Update learning statistics based on completed case
            var learningApplied = await LearnAsync(diagnosisCase, cancellationToken);

            stopwatch.Stop();

            // Build tick result
            return DiagnosisTickResult.FromCase(
                caseId: diagnosisCase.Id,
                initialStatus: initialStatus,
                finalStatus: diagnosisCase.Status,
                faultsIdentified: diagnosisCase.PossibleFaults.Count,
                recommendationsGenerated: diagnosisCase.Recommendations.Count,
                overallRisk: diagnosisCase.OverallRiskLevel,
                learningApplied: learningApplied,
                duration: stopwatch.Elapsed,
                notes: $"Processed {diagnosisCase.Symptoms.Count} symptom(s) in {stopwatch.ElapsedMilliseconds}ms");
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            // If processing fails, return error result
            return DiagnosisTickResult.FromCase(
                caseId: diagnosisCase.Id,
                initialStatus: initialStatus,
                finalStatus: diagnosisCase.Status,
                faultsIdentified: 0,
                recommendationsGenerated: 0,
                overallRisk: RiskLevel.SAFE,
                learningApplied: false,
                duration: stopwatch.Elapsed,
                notes: $"ERROR: {ex.Message}");
        }
    }

    /// <summary>
    /// SENSE: Retrieve the next pending diagnosis case from the queue.
    /// Returns null if no cases are available.
    /// </summary>
    private async Task<DiagnosisCase?> SenseAsync(CancellationToken cancellationToken)
    {
        var nextCase = await _queueService.GetNextCaseAsync(cancellationToken);
        return nextCase;
    }

    /// <summary>
    /// THINK: Analyze symptoms, identify faults, and assess risk.
    /// This is the agent's decision-making phase.
    /// </summary>
    private async Task<AnalysisResult> ThinkAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken)
    {
        // Step 1: Analyze symptoms and identify possible faults
        var analysisResult = await _analysisService.AnalyzeCaseAsync(diagnosisCase, cancellationToken);

        // Step 2: Add identified faults to the case
        foreach (var fault in analysisResult.IdentifiedFaults)
        {
            diagnosisCase.AddPossibleFault(fault);
        }

        // Step 3: Assess risk based on identified faults
        var riskAssessment = await _riskAssessmentService.AssessRiskAsync(diagnosisCase, cancellationToken);

        // Note: Domain entity automatically recalculates overall risk when faults are added
        // Risk assessment provides additional analysis metadata

        return analysisResult;
    }

    /// <summary>
    /// ACT: Update the case with recommendations and complete the diagnosis.
    /// This is where the agent takes action based on its decisions.
    /// </summary>
    private async Task ActAsync(
        DiagnosisCase diagnosisCase,
        AnalysisResult analysisResult,
        CancellationToken cancellationToken)
    {
        // Step 1: Generate actionable recommendations
        var recommendations = await _recommendationService.GenerateRecommendationsAsync(
            diagnosisCase,
            cancellationToken);

        // Step 2: Add recommendations to the case
        foreach (var recommendation in recommendations)
        {
            diagnosisCase.AddRecommendation(recommendation);
        }

        // Step 3: Complete the diagnosis (state transition)
        diagnosisCase.CompleteDiagnosis();

        // Step 4: Persist changes
        await _caseRepository.UpdateAsync(diagnosisCase, cancellationToken);
    }

    /// <summary>
    /// LEARN: Update learning statistics based on the completed case.
    /// This enables the agent to improve over time.
    /// </summary>
    private async Task<bool> LearnAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken)
    {
        // Only learn from completed cases
        if (diagnosisCase.Status != DiagnosisCaseStatus.Completed)
        {
            return false;
        }

        // Learn from the completed diagnosis
        await _learningService.LearnFromCaseAsync(diagnosisCase, cancellationToken);

        return true;
    }

    /// <summary>
    /// Gets the current count of pending diagnosis cases.
    /// Useful for monitoring agent workload.
    /// </summary>
    public Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        return _queueService.GetPendingCountAsync(cancellationToken);
    }

    /// <summary>
    /// Gets current learning metrics.
    /// Useful for monitoring agent performance.
    /// </summary>
    public Task<LearningMetrics> GetLearningMetricsAsync(CancellationToken cancellationToken = default)
    {
        return _learningService.GetMetricsAsync(cancellationToken);
    }
}