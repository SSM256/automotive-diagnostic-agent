using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;

namespace AiAgents.Infrastructure.Persistence.InMemory;

/// <summary>
/// In-memory implementation of diagnosis case repository.
/// Thread-safe for concurrent access.
/// </summary>
public sealed class InMemoryDiagnosisCaseRepository : IDiagnosisCaseRepository
{
    private readonly InMemoryDataStore _dataStore;

    public InMemoryDiagnosisCaseRepository(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
    }

    public Task<DiagnosisCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _dataStore.DiagnosisCases.TryGetValue(id, out var diagnosisCase);
        return Task.FromResult(diagnosisCase);
    }

    public Task<List<DiagnosisCase>> GetByStatusAsync(
        DiagnosisCaseStatus status,
        CancellationToken cancellationToken = default)
    {
        var cases = _dataStore.DiagnosisCases.Values
            .Where(c => c.Status == status)
            .OrderBy(c => c.CreatedAt)
            .ToList();

        return Task.FromResult(cases);
    }

    public Task<DiagnosisCase?> GetNextPendingCaseAsync(CancellationToken cancellationToken = default)
    {
        // Thread-safe: Lock to ensure only one consumer gets each case
        lock (_dataStore.QueueLock)
        {
            var nextCase = _dataStore.DiagnosisCases.Values
                .Where(c => c.Status == DiagnosisCaseStatus.Pending)
                .OrderBy(c => c.CreatedAt)
                .FirstOrDefault();

            return Task.FromResult(nextCase);
        }
    }

    public Task AddAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        if (!_dataStore.DiagnosisCases.TryAdd(diagnosisCase.Id, diagnosisCase))
        {
            throw new InvalidOperationException($"DiagnosisCase with ID {diagnosisCase.Id} already exists");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default)
    {
        if (diagnosisCase == null)
            throw new ArgumentNullException(nameof(diagnosisCase));

        _dataStore.DiagnosisCases[diagnosisCase.Id] = diagnosisCase;
        return Task.CompletedTask;
    }

    public Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default)
    {
        var count = _dataStore.DiagnosisCases.Values
            .Count(c => c.Status == DiagnosisCaseStatus.Pending);

        return Task.FromResult(count);
    }
}