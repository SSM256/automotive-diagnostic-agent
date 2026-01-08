using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Domain.Enums;

/// <summary>
/// Lifecycle status of a diagnosis case.
/// </summary>
public enum DiagnosisCaseStatus
{
    /// <summary>Case created but not yet analyzed.</summary>
    Pending = 0,

    /// <summary>Agent is actively diagnosing.</summary>
    InProgress = 1,

    /// <summary>Diagnosis completed with recommendations.</summary>
    Completed = 2,

    /// <summary>Case closed or archived.</summary>
    Closed = 3
}