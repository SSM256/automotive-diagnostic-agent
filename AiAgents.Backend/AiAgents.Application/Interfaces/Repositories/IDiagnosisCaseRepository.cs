using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;

namespace AiAgents.Application.Interfaces.Repositories;

/// <summary>
/// Repository for DiagnosisCase persistence operations.
/// </summary>
public interface IDiagnosisCaseRepository
{
    Task<DiagnosisCase?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<DiagnosisCase>> GetByStatusAsync(DiagnosisCaseStatus status, CancellationToken cancellationToken = default);
    Task<DiagnosisCase?> GetNextPendingCaseAsync(CancellationToken cancellationToken = default);
    Task AddAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default);
    Task UpdateAsync(DiagnosisCase diagnosisCase, CancellationToken cancellationToken = default);
    Task<int> GetPendingCountAsync(CancellationToken cancellationToken = default);
}