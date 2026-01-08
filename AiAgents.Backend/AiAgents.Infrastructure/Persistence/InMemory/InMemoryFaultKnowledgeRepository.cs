using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Models;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Infrastructure.Persistence.InMemory;

/// <summary>
/// In-memory implementation of fault knowledge repository for learning data.
/// </summary>
public sealed class InMemoryFaultKnowledgeRepository : IFaultKnowledgeRepository
{
    private readonly InMemoryDataStore _dataStore;

    public InMemoryFaultKnowledgeRepository(InMemoryDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
    }

    public Task<FaultKnowledge?> GetByFaultCodeAsync(
        FaultCode faultCode,
        CancellationToken cancellationToken = default)
    {
        if (faultCode == null)
            throw new ArgumentNullException(nameof(faultCode));

        _dataStore.FaultKnowledge.TryGetValue(faultCode.Code, out var knowledge);
        return Task.FromResult(knowledge);
    }

    public Task AddOrUpdateAsync(FaultKnowledge knowledge, CancellationToken cancellationToken = default)
    {
        if (knowledge == null)
            throw new ArgumentNullException(nameof(knowledge));

        _dataStore.FaultKnowledge[knowledge.FaultCode.Code] = knowledge;
        return Task.CompletedTask;
    }

    public Task<List<FaultKnowledge>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var allKnowledge = _dataStore.FaultKnowledge.Values.ToList();
        return Task.FromResult(allKnowledge);
    }
}