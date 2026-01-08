using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Entities;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Application.Interfaces.Repositories;

/// <summary>
/// Repository for Symptom queries and historical analysis.
/// </summary>
public interface ISymptomRepository
{
    Task<List<Symptom>> GetByFaultCodeAsync(FaultCode faultCode, CancellationToken cancellationToken = default);
    Task<Dictionary<FaultCode, int>> GetFaultCodeFrequencyAsync(int topN = 10, CancellationToken cancellationToken = default);
}