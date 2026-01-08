using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Abstractions;

/// <summary>
/// Provides sensory input to the agent (SENSE phase).
/// </summary>
/// <typeparam name="TPercept">The type of perception/observation.</typeparam>
public interface IPerceptionSource<TPercept>
{
    /// <summary>
    /// Attempts to retrieve the next percept from the environment.
    /// Returns null if no percepts are currently available.
    /// </summary>
    Task<TPercept?> GetNextPerceptAsync(CancellationToken cancellationToken = default);
}