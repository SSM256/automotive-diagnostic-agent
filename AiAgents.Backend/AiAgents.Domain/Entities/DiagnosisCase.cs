using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Domain.Enums;
using AiAgents.Domain.Exceptions;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Aggregate root representing a complete diagnostic case.
/// </summary>
public sealed class DiagnosisCase
{
    public Guid Id { get; private set; }
    public VehicleContext VehicleContext { get; private set; }
    public DiagnosisCaseStatus Status { get; private set; }
    public List<Symptom> Symptoms { get; private set; }
    public List<PossibleFault> PossibleFaults { get; private set; }
    public List<Recommendation> Recommendations { get; private set; }
    public RiskLevel OverallRiskLevel { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    private DiagnosisCase() { } // EF Core

    public DiagnosisCase(VehicleContext vehicleContext)
    {
        Id = Guid.NewGuid();
        VehicleContext = vehicleContext ?? throw new ArgumentNullException(nameof(vehicleContext));
        Status = DiagnosisCaseStatus.Pending;
        Symptoms = new List<Symptom>();
        PossibleFaults = new List<PossibleFault>();
        Recommendations = new List<Recommendation>();
        OverallRiskLevel = RiskLevel.SAFE;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void AddSymptom(Symptom symptom)
    {
        if (Status == DiagnosisCaseStatus.Closed)
            throw new DomainException("Cannot add symptoms to a closed case");

        Symptoms.Add(symptom ?? throw new ArgumentNullException(nameof(symptom)));
    }

    public void AddPossibleFault(PossibleFault fault)
    {
        if (Status == DiagnosisCaseStatus.Closed)
            throw new DomainException("Cannot add faults to a closed case");

        PossibleFaults.Add(fault ?? throw new ArgumentNullException(nameof(fault)));
        RecalculateOverallRisk();
    }

    public void AddRecommendation(Recommendation recommendation)
    {
        if (Status == DiagnosisCaseStatus.Closed)
            throw new DomainException("Cannot add recommendations to a closed case");

        Recommendations.Add(recommendation ?? throw new ArgumentNullException(nameof(recommendation)));
    }

    public void StartDiagnosis()
    {
        if (Status != DiagnosisCaseStatus.Pending)
            throw new DomainException($"Cannot start diagnosis from status: {Status}");

        if (!Symptoms.Any())
            throw new DomainException("Cannot start diagnosis without symptoms");

        Status = DiagnosisCaseStatus.InProgress;
    }

    public void CompleteDiagnosis()
    {
        if (Status != DiagnosisCaseStatus.InProgress)
            throw new DomainException($"Cannot complete diagnosis from status: {Status}");

        Status = DiagnosisCaseStatus.Completed;
        CompletedAt = DateTimeOffset.UtcNow;
        RecalculateOverallRisk();
    }

    public void Close()
    {
        if (Status == DiagnosisCaseStatus.Pending || Status == DiagnosisCaseStatus.InProgress)
            throw new DomainException("Cannot close a case that is not completed");

        Status = DiagnosisCaseStatus.Closed;
    }

    private void RecalculateOverallRisk()
    {
        if (!PossibleFaults.Any())
        {
            OverallRiskLevel = RiskLevel.SAFE;
            return;
        }

        // Domain rule: Overall risk is the highest risk among all faults
        OverallRiskLevel = PossibleFaults.Max(f => f.RiskLevel);
    }

    public PossibleFault? GetMostLikelyFault()
    {
        return PossibleFaults
            .OrderByDescending(f => f.Probability.Probability)
            .FirstOrDefault();
    }

    public IEnumerable<PossibleFault> GetCriticalFaults()
    {
        return PossibleFaults.Where(f => f.RiskLevel == RiskLevel.STOP_DRIVING);
    }
}