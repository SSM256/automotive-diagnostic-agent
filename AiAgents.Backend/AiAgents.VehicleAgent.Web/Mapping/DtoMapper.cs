using AiAgents.Domain.Entities;
using AiAgents.Domain.Enums;
using AiAgents.Domain.ValueObjects;
using AiAgents.Web.DTOs;

namespace AiAgents.Web.Mapping;

/// <summary>
/// Maps between DTOs and domain entities.
/// NO BUSINESS LOGIC - pure transformation only.
/// </summary>
public static class DtoMapper
{
    public static DiagnosisCase ToDomain(SubmitSymptomsRequest request)
    {
        var vehicleId = new VehicleIdentifier(request.Vehicle.Vin);

        var vehicleContext = new VehicleContext(
            vehicleId,
            request.Vehicle.Make,
            request.Vehicle.Model,
            request.Vehicle.Year,
            request.Vehicle.Mileage,
            request.Vehicle.EngineType);

        var diagnosisCase = new DiagnosisCase(vehicleContext);

        foreach (var symptomInfo in request.Symptoms)
        {
            var severity = ParseSeverity(symptomInfo.Severity);
            var faultCode = string.IsNullOrWhiteSpace(symptomInfo.FaultCode)
                ? null
                : new FaultCode(symptomInfo.FaultCode);

            var symptom = new Symptom(
                symptomInfo.Description,
                severity,
                faultCode);

            diagnosisCase.AddSymptom(symptom);
        }

        return diagnosisCase;
    }

    public static DiagnosisCaseResponse ToDto(DiagnosisCase diagnosisCase)
    {
        return new DiagnosisCaseResponse
        {
            CaseId = diagnosisCase.Id,
            Status = diagnosisCase.Status.ToString(),
            OverallRiskLevel = diagnosisCase.OverallRiskLevel.ToString(),
            Vehicle = new VehicleInfo
            {
                Vin = diagnosisCase.VehicleContext.VehicleId.Vin,
                Make = diagnosisCase.VehicleContext.Make,
                Model = diagnosisCase.VehicleContext.Model,
                Year = diagnosisCase.VehicleContext.Year,
                Mileage = diagnosisCase.VehicleContext.Mileage,
                EngineType = diagnosisCase.VehicleContext.EngineType
            },
            Symptoms = diagnosisCase.Symptoms.Select(s => new SymptomInfo
            {
                Description = s.Description,
                Severity = s.Severity.ToString(),
                FaultCode = s.RelatedFaultCode?.Code
            }).ToList(),
            PossibleFaults = diagnosisCase.PossibleFaults.Select(f => new FaultInfo
            {
                FaultCode = f.FaultCode.Code,
                Name = f.Name,
                Description = f.Description,
                RiskLevel = f.RiskLevel.ToString(),
                Probability = f.Probability.Probability
            }).ToList(),
            Recommendations = diagnosisCase.Recommendations.Select(r => new RecommendationInfo
            {
                Title = r.Title,
                Description = r.Description,
                Priority = r.Priority.ToString(),
                EstimatedCostMin = r.EstimatedCostMin,
                EstimatedCostMax = r.EstimatedCostMax
            }).ToList(),
            CreatedAt = diagnosisCase.CreatedAt,
            CompletedAt = diagnosisCase.CompletedAt
        };
    }

    private static SymptomSeverity ParseSeverity(string severity)
    {
        return severity.ToLowerInvariant() switch
        {
            "minor" => SymptomSeverity.Minor,
            "moderate" => SymptomSeverity.Moderate,
            "severe" => SymptomSeverity.Severe,
            "critical" => SymptomSeverity.Critical,
            _ => SymptomSeverity.Moderate
        };
    }
}
