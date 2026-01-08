using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.Enums;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Represents a potential fault identified during diagnosis.
/// </summary>
public sealed class PossibleFault
{
    public Guid Id { get; private set; }
    public FaultCode FaultCode { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public RiskLevel RiskLevel { get; private set; }
    public FaultProbability Probability { get; private set; }
    public List<Guid> RelatedSymptomIds { get; private set; }
    public DateTimeOffset IdentifiedAt { get; private set; }

    private PossibleFault() { } // EF Core

    public PossibleFault(
        FaultCode faultCode,
        string name,
        string description,
        RiskLevel riskLevel,
        FaultProbability probability)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Fault name cannot be empty", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Fault description cannot be empty", nameof(description));

        Id = Guid.NewGuid();
        FaultCode = faultCode ?? throw new ArgumentNullException(nameof(faultCode));
        Name = name;
        Description = description;
        RiskLevel = riskLevel;
        Probability = probability ?? throw new ArgumentNullException(nameof(probability));
        RelatedSymptomIds = new List<Guid>();
        IdentifiedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateRiskLevel(RiskLevel newRiskLevel)
    {
        RiskLevel = newRiskLevel;
    }

    public void AssociateSymptom(Guid symptomId)
    {
        if (!RelatedSymptomIds.Contains(symptomId))
        {
            RelatedSymptomIds.Add(symptomId);
        }
    }

    public void RemoveSymptomAssociation(Guid symptomId)
    {
        RelatedSymptomIds.Remove(symptomId);
    }
}