using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Entities;

namespace AiAgents.Application.Models;

/// <summary>
/// Result of diagnosis analysis operation.
/// </summary>
public sealed class AnalysisResult
{
    public List<PossibleFault> IdentifiedFaults { get; set; } = new();
    public Dictionary<Guid, double> SymptomRelevanceScores { get; set; } = new();
    public string? AnalysisNotes { get; set; }
    public DateTimeOffset AnalyzedAt { get; set; } = DateTimeOffset.UtcNow;
}