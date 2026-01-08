using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Abstractions;

/// <summary>
/// Handles the agent's learning/adaptation mechanism (LEARN phase).
/// </summary>
/// <typeparam name="TExperience">The experience data type.</typeparam>
public interface ILearningComponent<in TExperience>
{
    /// <summary>
    /// Records an experience for learning purposes.
    /// May update internal models, beliefs, or parameters.
    /// </summary>
    Task LearnAsync(TExperience experience, CancellationToken cancellationToken = default);
}