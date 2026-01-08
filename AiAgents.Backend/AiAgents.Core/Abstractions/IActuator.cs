using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Abstractions;

/// <summary>
/// Executes the agent's decisions in the environment (ACT phase).
/// </summary>
/// <typeparam name="TResult">The action/result type to execute.</typeparam>
public interface IActuator<in TResult>
{
    /// <summary>
    /// Executes the given result/action.
    /// </summary>
    Task ExecuteAsync(TResult result, CancellationToken cancellationToken = default);
}