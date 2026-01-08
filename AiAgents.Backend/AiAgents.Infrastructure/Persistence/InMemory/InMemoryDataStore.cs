using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Application.Models;
using AiAgents.Domain.Entities;
using System.Collections.Concurrent;

namespace AiAgents.Infrastructure.Persistence.InMemory;

/// <summary>
/// Central in-memory data store for all entities.
/// Thread-safe for concurrent access.
/// </summary>
public sealed class InMemoryDataStore
{
    private readonly ConcurrentDictionary<Guid, DiagnosisCase> _diagnosisCases = new();
    private readonly ConcurrentDictionary<string, FaultKnowledge> _faultKnowledge = new();
    private readonly object _queueLock = new();

    public InMemoryDataStore()
    {
        SeedInitialData();
    }

    // Diagnosis Cases
    public ConcurrentDictionary<Guid, DiagnosisCase> DiagnosisCases => _diagnosisCases;
    public object QueueLock => _queueLock;

    // Fault Knowledge
    public ConcurrentDictionary<string, FaultKnowledge> FaultKnowledge => _faultKnowledge;

    private void SeedInitialData()
    {
        // Seed some common fault knowledge for testing
        SeedFaultKnowledge("P0420", "Catalyst System Efficiency Below Threshold",
            "Catalytic converter not operating efficiently",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "check engine light", "decreased fuel efficiency", "smell", "exhaust" });

        SeedFaultKnowledge("P0300", "Random/Multiple Cylinder Misfire Detected",
            "Engine misfiring on one or more cylinders",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "rough idle", "shaking", "hesitation", "power loss", "misfire" });

        SeedFaultKnowledge("P0171", "System Too Lean (Bank 1)",
            "Air/fuel mixture is too lean",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "lean", "stalling", "rough idle", "hesitation" });

        SeedFaultKnowledge("B1001", "Critical Brake System Failure",
            "Brake system has critical malfunction",
            Domain.Enums.RiskLevel.STOP_DRIVING,
            new[] { "brake", "pedal", "soft", "warning light", "stopping" });

        SeedFaultKnowledge("C1234", "Tire Pressure Sensor Malfunction",
            "TPMS sensor not reading correctly",
            Domain.Enums.RiskLevel.SAFE,
            new[] { "tire pressure", "tpms", "sensor", "warning" });

        SeedFaultKnowledge("P0128", "Coolant Thermostat Temperature Below Regulating",
            "Engine not reaching proper operating temperature",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "temperature", "coolant", "thermostat", "cold", "warm up" });

        SeedFaultKnowledge("P0455", "EVAP System Large Leak Detected",
            "Evaporative emission system leak",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "gas cap", "fuel smell", "evap", "leak" });

        SeedFaultKnowledge("P0301", "Cylinder 1 Misfire Detected",
            "Misfire detected in cylinder 1",
            Domain.Enums.RiskLevel.CHECK_SOON,
            new[] { "misfire", "cylinder", "rough", "shaking", "spark" });
    }

    private void SeedFaultKnowledge(
        string faultCode,
        string name,
        string description,
        Domain.Enums.RiskLevel riskLevel,
        string[] patterns)
    {
        var knowledge = new FaultKnowledge
        {
            FaultCode = new Domain.ValueObjects.FaultCode(faultCode),
            Name = name,
            Description = description,
            DefaultRiskLevel = riskLevel,
            BaseProbability = 0.3,
            CommonSymptomPatterns = patterns.ToList(),
            ObservationCount = 10,
            CorrectDiagnosisCount = 7,
            LastUpdated = DateTimeOffset.UtcNow
        };

        _faultKnowledge.TryAdd(faultCode, knowledge);
    }

    public void Clear()
    {
        _diagnosisCases.Clear();
        _faultKnowledge.Clear();
        SeedInitialData();
    }
}