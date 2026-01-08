using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AiAgents.Domain.ValueObjects;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Contextual information about the vehicle being diagnosed.
/// </summary>
public sealed class VehicleContext
{
    public VehicleIdentifier VehicleId { get; private set; }
    public string Make { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public int Mileage { get; private set; }
    public string? EngineType { get; private set; }
    public DateTimeOffset CapturedAt { get; private set; }

    private VehicleContext() { } // EF Core

    public VehicleContext(
        VehicleIdentifier vehicleId,
        string make,
        string model,
        int year,
        int mileage,
        string? engineType = null)
    {
        if (year < 1900 || year > DateTime.UtcNow.Year + 1)
            throw new ArgumentException("Invalid vehicle year", nameof(year));

        if (mileage < 0)
            throw new ArgumentException("Mileage cannot be negative", nameof(mileage));

        VehicleId = vehicleId ?? throw new ArgumentNullException(nameof(vehicleId));
        Make = make ?? throw new ArgumentNullException(nameof(make));
        Model = model ?? throw new ArgumentNullException(nameof(model));
        Year = year;
        Mileage = mileage;
        EngineType = engineType;
        CapturedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateMileage(int newMileage)
    {
        if (newMileage < Mileage)
            throw new ArgumentException("New mileage cannot be less than current mileage", nameof(newMileage));

        Mileage = newMileage;
    }
}