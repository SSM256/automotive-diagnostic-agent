using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Entities;

namespace AiAgents.Application.Interfaces.Services;

/// <summary>
/// Service for generating actionable recommendations.
/// </summary>
public interface IRecommendationService
{
    /// <summary>
    /// Generates recommendations based on identified faults and risk assessment.
    /// </summary>
    Task<List<Recommendation>> GenerateRecommendationsAsync(
        DiagnosisCase diagnosisCase,
        CancellationToken cancellationToken = default);
}