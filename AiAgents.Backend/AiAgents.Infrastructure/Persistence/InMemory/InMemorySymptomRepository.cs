using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Domain.Entities;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Infrastructure.Persistence.InMemory;

/// <summary>
/// In-memory implementation of symptom repository for historical queries.
/// </summary>
public sealed class InMemorySymptomRepository : ISymptomRepository
{
    private readonly InMemoryDataStore _dataStore;

    public InMemorySymptomRepository(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
    }

    public Task<List<Symptom>> GetByFaultCodeAsync(
        FaultCode faultCode,
        CancellationToken cancellationToken = default)
    {
        if (faultCode == null)
            throw new ArgumentNullException(nameof(faultCode));

        var symptoms = _dataStore.DiagnosisCases.Values
            .SelectMany(c => c.Symptoms)
            .Where(s => s.RelatedFaultCode != null && s.RelatedFaultCode.Code == faultCode.Code)
            .ToList();

        return Task.FromResult(symptoms);
    }

    public Task<Dictionary<FaultCode, int>> GetFaultCodeFrequencyAsync(
        int topN = 10,
        CancellationToken cancellationToken = default)
    {
        var frequency = _dataStore.DiagnosisCases.Values
            .SelectMany(c => c.Symptoms)
            .Where(s => s.RelatedFaultCode != null)
            .GroupBy(s => s.RelatedFaultCode!.Code)
            .OrderByDescending(g => g.Count())
            .Take(topN)
            .ToDictionary(
                g => new FaultCode(g.Key),
                g => g.Count());

        return Task.FromResult(frequency);
    }
}