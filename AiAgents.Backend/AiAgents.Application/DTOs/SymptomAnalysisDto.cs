using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Enums;

namespace AiAgents.Application.DTOs;

/// <summary>
/// Analysis details for a specific symptom.
/// </summary>
public sealed class SymptomAnalysisDto
{
    public Guid SymptomId { get; set; }
    public string Description { get; set; } = string.Empty;
    public SymptomSeverity Severity { get; set; }
    public double RelevanceScore { get; set; }
    public List<string> MatchedPatterns { get; set; } = new();
}