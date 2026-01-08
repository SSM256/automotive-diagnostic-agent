using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Models;

/// <summary>
/// Represents a single agent reasoning cycle with all phases.
/// </summary>
/// <typeparam name="TPercept">Perception type.</typeparam>
/// <typeparam name="TResult">Action result type.</typeparam>
public sealed class AgentStep<TPercept, TResult>
{
    public required TPercept Percept { get; init; }
    public TResult? Decision { get; init; }
    public bool ActionExecuted { get; init; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
}