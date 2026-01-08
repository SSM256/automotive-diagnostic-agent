using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Domain.ValueObjects;

/// <summary>
/// Uniquely identifies a vehicle.
/// </summary>
public sealed record VehicleIdentifier
{
    public string Vin { get; }

    public VehicleIdentifier(string vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
            throw new ArgumentException("VIN cannot be empty", nameof(vin));

        if (vin.Length != 17)
            throw new ArgumentException("VIN must be exactly 17 characters", nameof(vin));

        Vin = vin.ToUpperInvariant();
    }

    public override string ToString() => Vin;
}