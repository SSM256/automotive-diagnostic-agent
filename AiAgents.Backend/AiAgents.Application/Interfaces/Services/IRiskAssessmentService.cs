using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Application.Models;
using AiAgents.Domain.Entities;

namespace AiAgents.Application.Interfaces.Services;

/// <summary>
/// Service for assessing risk levels based on identified faults.
/// </summary>
public interface IRiskAssessmentService
{
    /// <summary>
    /// Performs comprehensive risk assessment for a diagnosis case.
    /// </summary>
    Task<RiskAssessment> AssessRiskAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines if immediate action is required based on symptoms and faults.
    /// </summary>
    bool RequiresImmediateAction(DiagnosisCase diagnosisCase);
}