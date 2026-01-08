using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.Domain.ValueObjects;

/// <summary>
/// Represents a standardized diagnostic trouble code (e.g., P0420, B1234).
/// </summary>
public sealed record FaultCode
{
    public string Code { get; }

    public FaultCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Fault code cannot be empty", nameof(code));

        // Basic validation: starts with letter, followed by 4 digits
        if (code.Length != 5 || !char.IsLetter(code[0]) || !code[1..].All(char.IsDigit))
            throw new ArgumentException("Invalid fault code format (expected format: X####)", nameof(code));

        Code = code.ToUpperInvariant();
    }

    public override string ToString() => Code;
}