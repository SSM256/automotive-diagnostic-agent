using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Abstractions;

/// <summary>
/// Encapsulates the agent's decision-making logic (THINK phase).
/// Maps percepts to actionable results.
/// </summary>
/// <typeparam name="TPercept">The input perception type.</typeparam>
/// <typeparam name="TResult">The decision/action plan type.</typeparam>
public interface IPolicy<in TPercept, TResult>
{
    /// <summary>
    /// Evaluates a percept and decides what action to take.
    /// Returns null if no action should be taken.
    /// </summary>
    Task<TResult?> DecideAsync(TPercept percept, CancellationToken cancellationToken = default);
}