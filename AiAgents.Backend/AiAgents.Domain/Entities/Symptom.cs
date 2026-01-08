using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Domain.Enums;
using AiAgents.Domain.ValueObjects;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Represents a single observed symptom or issue with the vehicle.
/// </summary>
public sealed class Symptom
{
    public Guid Id { get; private set; }
    public string Description { get; private set; }
    public SymptomSeverity Severity { get; private set; }
    public FaultCode? RelatedFaultCode { get; private set; }
    public DateTimeOffset ObservedAt { get; private set; }
    public Dictionary<string, string> Metadata { get; private set; }

    private Symptom() { } // EF Core

    public Symptom(
        string description,
        SymptomSeverity severity,
        FaultCode? relatedFaultCode = null,
        Dictionary<string, string>? metadata = null)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Symptom description cannot be empty", nameof(description));

        Id = Guid.NewGuid();
        Description = description;
        Severity = severity;
        RelatedFaultCode = relatedFaultCode;
        ObservedAt = DateTimeOffset.UtcNow;
        Metadata = metadata ?? new Dictionary<string, string>();
    }

    public void UpdateSeverity(SymptomSeverity newSeverity)
    {
        Severity = newSeverity;
    }

    public void AddMetadata(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Metadata key cannot be empty", nameof(key));

        Metadata[key] = value;
    }
}
