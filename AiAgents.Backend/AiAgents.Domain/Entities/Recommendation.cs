using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Domain.Enums;

namespace AiAgents.Domain.Entities;

/// <summary>
/// Represents an actionable recommendation based on diagnosis results.
/// </summary>
public sealed class Recommendation
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public RiskLevel Priority { get; private set; }
    public int EstimatedCostMin { get; private set; }
    public int EstimatedCostMax { get; private set; }
    public List<Guid> RelatedFaultIds { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Recommendation() { } // EF Core

    public Recommendation(
        string title,
        string description,
        RiskLevel priority,
        int estimatedCostMin = 0,
        int estimatedCostMax = 0)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Recommendation title cannot be empty", nameof(title));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Recommendation description cannot be empty", nameof(description));

        if (estimatedCostMin < 0)
            throw new ArgumentException("Minimum cost cannot be negative", nameof(estimatedCostMin));

        if (estimatedCostMax < estimatedCostMin)
            throw new ArgumentException("Maximum cost cannot be less than minimum cost", nameof(estimatedCostMax));

        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Priority = priority;
        EstimatedCostMin = estimatedCostMin;
        EstimatedCostMax = estimatedCostMax;
        RelatedFaultIds = new List<Guid>();
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateCostEstimate(int minCost, int maxCost)
    {
        if (minCost < 0)
            throw new ArgumentException("Minimum cost cannot be negative", nameof(minCost));

        if (maxCost < minCost)
            throw new ArgumentException("Maximum cost cannot be less than minimum cost", nameof(maxCost));

        EstimatedCostMin = minCost;
        EstimatedCostMax = maxCost;
    }

    public void AssociateFault(Guid faultId)
    {
        if (!RelatedFaultIds.Contains(faultId))
        {
            RelatedFaultIds.Add(faultId);
        }
    }
}