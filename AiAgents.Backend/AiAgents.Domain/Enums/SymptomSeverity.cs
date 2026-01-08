using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Domain.Enums;

/// <summary>
/// Indicates how severe a symptom appears to be.
/// </summary>
public enum SymptomSeverity
{
    Minor = 0,
    Moderate = 1,
    Severe = 2,
    Critical = 3
}