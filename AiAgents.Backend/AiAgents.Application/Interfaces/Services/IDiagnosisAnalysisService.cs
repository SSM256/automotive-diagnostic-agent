using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Models;
using AiAgents.Domain.Entities;

namespace AiAgents.Application.Interfaces.Services;

/// <summary>
/// Service for analyzing symptoms and identifying possible faults (THINK phase).
/// </summary>
public interface IDiagnosisAnalysisService
{
    /// <summary>
    /// Analyzes a diagnosis case and identifies possible faults.
    /// </summary>
    Task<AnalysisResult> AnalyzeCaseAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates probability for a specific fault given symptoms.
    /// </summary>
    Task<double> CalculateFaultProbabilityAsync(
        DiagnosisCase diagnosisCase,
        FaultKnowledge faultKnowledge,
        CancellationToken cancellationToken = default);
}