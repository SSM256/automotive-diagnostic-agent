using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Domain.Entities;

namespace AiAgents.Application.Services;

/// <summary>
/// Manages safe retrieval of pending diagnosis cases.
/// </summary>
public sealed class DiagnosisCaseQueueService : IDiagnosisCaseQueueService
{
    private readonly IDiagnosisCaseRepository _caseRepository;

    public DiagnosisCaseQueueService(IDiagnosisCaseRepository caseRepository)
    {
        _caseRepository = caseRepository ?? throw new ArgumentNullException(nameof(caseRepository));
    }

    public async Task<DiagnosisCase?> GetNextCaseAsync(CancellationToken cancellationToken = default)
    {
        // Get next pending case (repository should handle thread-safety/locking if needed)
        var nextCase = await _caseRepository.GetNextPendingCaseAsync(cancellationToken);

        if (nextCase == null)
        {
            return null; // No work available
        }

        // Transition to InProgress to claim the case
        nextCase.StartDiagnosis();
        await _caseRepository.UpdateAsync(nextCase, cancellationToken);

        return nextCase;
    }

    public Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        return _caseRepository.GetPendingCountAsync(cancellationToken);
    }
}