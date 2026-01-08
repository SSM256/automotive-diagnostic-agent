using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Application.Models;

/// <summary>
/// Metrics tracked for learning and improvement.
/// </summary>
public sealed class LearningMetrics
{
    public int TotalCasesProcessed { get; set; }
    public int SuccessfulDiagnoses { get; set; }
    public Dictionary<string, int> FaultFrequency { get; set; } = new();
    public Dictionary<string, double> FaultAccuracy { get; set; } = new();
    public DateTimeOffset LastUpdated { get; set; } = DateTimeOffset.UtcNow;

    public double GetOverallAccuracy()
    {
        return TotalCasesProcessed == 0 ? 0.0 : (double)SuccessfulDiagnoses / TotalCasesProcessed;
    }
}