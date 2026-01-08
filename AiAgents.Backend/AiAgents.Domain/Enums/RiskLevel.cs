using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Domain.Enums;

/// <summary>
/// Represents the urgency level of a diagnosed fault.
/// </summary>
public enum RiskLevel
{
    /// <summary>Vehicle is safe to operate normally.</summary>
    SAFE = 0,

    /// <summary>Issue should be checked at next convenient service.</summary>
    CHECK_SOON = 1,

    /// <summary>Critical issue - vehicle should not be driven.</summary>
    STOP_DRIVING = 2
}