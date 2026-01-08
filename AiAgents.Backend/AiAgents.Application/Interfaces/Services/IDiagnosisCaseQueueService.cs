using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Entities;

namespace AiAgents.Application.Interfaces.Services;

/// <summary>
/// Service for safely retrieving and managing the diagnosis case queue (SENSE phase).
/// </summary>
public interface IDiagnosisCaseQueueService
{
    /// <summary>
    /// Gets the next pending diagnosis case safely.
    /// Returns null if no cases are available.
    /// </summary>
    Task<DiagnosisCase?> GetNextCaseAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the count of pending cases.
    /// </summary>
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);
}