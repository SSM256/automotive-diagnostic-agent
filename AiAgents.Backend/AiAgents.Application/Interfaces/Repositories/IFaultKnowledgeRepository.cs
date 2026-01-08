using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Models;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Application.Interfaces.Repositories;

/// <summary>
/// Repository for fault knowledge and learning data.
/// </summary>
public interface IFaultKnowledgeRepository
{
    Task<FaultKnowledge?> GetByFaultCodeAsync(FaultCode faultCode, CancellationToken cancellationToken = default);
    Task AddOrUpdateAsync(FaultKnowledge knowledge, CancellationToken cancellationToken = default);
    Task<List<FaultKnowledge>> GetAllAsync(CancellationToken cancellationToken = default);
}