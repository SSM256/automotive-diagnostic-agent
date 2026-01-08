using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Core.Abstractions;
using AiAgents.Core.Models;

namespace AiAgents.Core;

/// <summary>
/// Base implementation of a software agent following the Sense → Think → Act → Learn cycle.
/// </summary>
/// <typeparam name="TPercept">Type of environmental observations.</typeparam>
/// <typeparam name="TAction">Type of actionable decisions (unused in base, kept for extensibility).</typeparam>
/// <typeparam name="TResult">Type of execution results.</typeparam>
public abstract class SoftwareAgent<TPercept, TAction, TResult>
{
    protected IPerceptionSource<TPercept> PerceptionSource { get; }
    protected IPolicy<TPercept, TResult> Policy { get; }
    protected IActuator<TResult> Actuator { get; }
    protected ILearningComponent<Experience<TPercept, TResult>>? LearningComponent { get; }

    protected SoftwareAgent(
        IPerceptionSource<TPercept> perceptionSource,
        IPolicy<TPercept, TResult> policy,
        IActuator<TResult> actuator,
        ILearningComponent<Experience<TPercept, TResult>>? learningComponent = null)
    {
        PerceptionSource = perceptionSource ?? throw new ArgumentNullException(nameof(perceptionSource));
        Policy = policy ?? throw new ArgumentNullException(nameof(policy));
        Actuator = actuator ?? throw new ArgumentNullException(nameof(actuator));
        LearningComponent = learningComponent;
    }

    /// <summary>
    /// Executes one agent cycle: Sense → Think → Act → Learn.
    /// Returns null if no work is available (no percepts).
    /// </summary>
    public virtual async Task<StepResult<TPercept, TResult>?> StepAsync(CancellationToken cancellationToken = default)
    {
        // SENSE: Get perception from environment
        var percept = await SenseAsync(cancellationToken);
        if (percept == null)
        {
            return null; // No work available
        }

        // THINK: Decide on action
        var decision = await ThinkAsync(percept, cancellationToken);
        if (decision == null)
        {
            return StepResult<TPercept, TResult>.PerceptOnly(percept);
        }

        // ACT: Execute the decision
        var actionExecuted = await ActAsync(decision, cancellationToken);

        // LEARN: Record experience
        await LearnAsync(percept, decision, cancellationToken);

        // Return completed step
        var step = new AgentStep<TPercept, TResult>
        {
            Percept = percept,
            Decision = decision,
            ActionExecuted = actionExecuted
        };

        return StepResult<TPercept, TResult>.Completed(step);
    }

    /// <summary>
    /// SENSE phase: Retrieve next percept.
    /// Override to add preprocessing or filtering.
    /// </summary>
    protected virtual Task<TPercept?> SenseAsync(CancellationToken cancellationToken)
    {
        return PerceptionSource.GetNextPerceptAsync(cancellationToken);
    }

    /// <summary>
    /// THINK phase: Apply policy to decide action.
    /// Override to add context or state to decision-making.
    /// </summary>
    protected virtual Task<TResult?> ThinkAsync(TPercept percept, CancellationToken cancellationToken)
    {
        return Policy.DecideAsync(percept, cancellationToken);
    }

    /// <summary>
    /// ACT phase: Execute the decided action.
    /// Override to add validation or rollback logic.
    /// </summary>
    protected virtual async Task<bool> ActAsync(TResult result, CancellationToken cancellationToken)
    {
        await Actuator.ExecuteAsync(result, cancellationToken);
        return true;
    }

    /// <summary>
    /// LEARN phase: Record experience for adaptation.
    /// Override to customize learning behavior.
    /// </summary>
    protected virtual Task LearnAsync(TPercept percept, TResult result, CancellationToken cancellationToken)
    {
        if (LearningComponent == null)
        {
            return Task.CompletedTask;
        }

        var experience = new Experience<TPercept, TResult>
        {
            Percept = percept,
            Result = result
        };

        return LearningComponent.LearnAsync(experience, cancellationToken);
    }
}