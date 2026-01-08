using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Models;
using AiAgents.Domain.Entities;

namespace AiAgents.Application.Interfaces.Services;

/// <summary>
/// Service for heuristic-based learning from diagnosis outcomes (LEARN phase).
/// </summary>
public interface ILearningService
{
    /// <summary>
    /// Records a completed diagnosis case for learning.
    /// </summary>
    Task LearnFromCaseAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates fault knowledge based on diagnosis accuracy.
    /// </summary>
    Task UpdateFaultKnowledgeAsync(
        FaultKnowledge knowledge,
        bool wasAccurate,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves current learning metrics.
    /// </summary>
    Task<LearningMetrics> GetMetricsAsync(CancellationToken cancellationToken = default);
}