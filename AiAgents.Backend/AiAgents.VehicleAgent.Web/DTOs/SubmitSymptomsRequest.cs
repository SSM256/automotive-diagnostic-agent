using System.ComponentModel.DataAnnotations;

namespace AiAgents.Web.DTOs;

/// <summary>
/// Request to submit vehicle symptoms for diagnosis.
/// </summary>
public sealed class SubmitSymptomsRequest
{
    [Required]
    public required VehicleInfo Vehicle { get; set; }

    [Required]
    [MinLength(1)]
    public required List<SymptomInfo> Symptoms { get; set; }
}

public sealed class VehicleInfo
{
    [Required]
    [StringLength(17, MinimumLength = 17)]
    public required string Vin { get; set; }

    [Required]
    public required string Make { get; set; }

    [Required]
    public required string Model { get; set; }

    [Range(1900, 2100)]
    public required int Year { get; set; }

    [Range(0, int.MaxValue)]
    public required int Mileage { get; set; }

    public string? EngineType { get; set; }
}

public sealed class SymptomInfo
{
    [Required]
    public required string Description { get; set; }

    [Required]
    public required string Severity { get; set; } // "Minor", "Moderate", "Severe", "Critical"

    public string? FaultCode { get; set; }
}