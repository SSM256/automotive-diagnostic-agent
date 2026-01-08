using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Core.Models;

/// <summary>
/// Outcome of a single agent step.
/// </summary>
public enum StepOutcome
{
    /// <summary>No percept available - agent idled.</summary>
    NoWork,

    /// <summary>Percept received but no action decided.</summary>
    PerceptOnly,

    /// <summary>Full cycle completed: Sense → Think → Act → Learn.</summary>
    Completed
}

/// <summary>
/// Result metadata from StepAsync execution.
/// </summary>
/// <typeparam name="TPercept">Perception type.</typeparam>
/// <typeparam name="TResult">Action result type.</typeparam>
public sealed class StepResult<TPercept, TResult>
{
    public StepOutcome Outcome { get; init; }
    public AgentStep<TPercept, TResult>? Step { get; init; }

    public static StepResult<TPercept, TResult> NoWork() => new() { Outcome = StepOutcome.NoWork };

    public static StepResult<TPercept, TResult> PerceptOnly(TPercept percept) => new()
    {
        Outcome = StepOutcome.PerceptOnly,
        Step = new AgentStep<TPercept, TResult> { Percept = percept }
    };

    public static StepResult<TPercept, TResult> Completed(AgentStep<TPercept, TResult> step) => new()
    {
        Outcome = StepOutcome.Completed,
        Step = step
    };
}