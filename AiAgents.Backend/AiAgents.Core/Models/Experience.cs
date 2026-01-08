using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Models;

/// <summary>
/// Generic experience tuple for reinforcement learning.
/// Subclass or use composition for domain-specific experiences.
/// </summary>
/// <typeparam name="TPercept">Perception type.</typeparam>
/// <typeparam name="TResult">Action result type.</typeparam>
public class Experience<TPercept, TResult>
{
    public required TPercept Percept { get; init; }
    public required TResult Result { get; init; }
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.UtcNow;
}