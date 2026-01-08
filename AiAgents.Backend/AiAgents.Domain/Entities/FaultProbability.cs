using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.ValueObjects;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Represents the likelihood of a specific fault being the root cause.
/// </summary>
public sealed class FaultProbability
{
    public Guid Id { get; private set; }
    public FaultCode FaultCode { get; private set; }
    public string FaultDescription { get; private set; }
    public double Probability { get; private set; }
    public string? ReasoningExplanation { get; private set; }
    public DateTimeOffset CalculatedAt { get; private set; }

    private FaultProbability() { } // EF Core

    public FaultProbability(
        FaultCode faultCode,
        string faultDescription,
        double probability,
        string? reasoningExplanation = null)
    {
        if (probability < 0.0 || probability > 1.0)
            throw new ArgumentException("Probability must be between 0.0 and 1.0", nameof(probability));

        if (string.IsNullOrWhiteSpace(faultDescription))
            throw new ArgumentException("Fault description cannot be empty", nameof(faultDescription));

        Id = Guid.NewGuid();
        FaultCode = faultCode ?? throw new ArgumentNullException(nameof(faultCode));
        FaultDescription = faultDescription;
        Probability = probability;
        ReasoningExplanation = reasoningExplanation;
        CalculatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateProbability(double newProbability, string? reasoning = null)
    {
        if (newProbability < 0.0 || newProbability > 1.0)
            throw new ArgumentException("Probability must be between 0.0 and 1.0", nameof(newProbability));

        Probability = newProbability;
        ReasoningExplanation = reasoning;
        CalculatedAt = DateTimeOffset.UtcNow;
    }
}