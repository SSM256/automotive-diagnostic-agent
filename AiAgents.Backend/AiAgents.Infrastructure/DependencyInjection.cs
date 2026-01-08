using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Interfaces.Services;
using AiAgents.Application.Services;
using AiAgents.Infrastructure.Persistence.InMemory;
using Microsoft.Extensions.DependencyInjection;

namespace AiAgents.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection configuration.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Register data store as singleton (shared in-memory state)
        services.AddSingleton<InMemoryDataStore>();

        // Register repositories as SINGLETON (they use singleton datastore)
        services.AddSingleton<IDiagnosisCaseRepository, InMemoryDiagnosisCaseRepository>();
        services.AddSingleton<ISymptomRepository, InMemorySymptomRepository>();
        services.AddSingleton<IFaultKnowledgeRepository, InMemoryFaultKnowledgeRepository>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IDiagnosisCaseQueueService, DiagnosisCaseQueueService>();
        services.AddScoped<IDiagnosisAnalysisService, DiagnosisAnalysisService>();
        services.AddScoped<IRiskAssessmentService, RiskAssessmentService>();
        services.AddScoped<IRecommendationService, RecommendationService>();
        services.AddSingleton<ILearningService, LearningService>(); // Singleton is OK now
        services.AddScoped<DiagnosisAgentRunner>();

        return services;
    }
}