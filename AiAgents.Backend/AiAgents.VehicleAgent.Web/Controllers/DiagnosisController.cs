using AiAgents.Application.Interfaces.Repositories;
using AiAgents.Application.Services;
using AiAgents.Web.DTOs;
using AiAgents.Web.Mapping;
using Microsoft.AspNetCore.Mvc;

namespace AiAgents.Web.Controllers;

/// <summary>
/// REST API for diagnosis case submission and status queries.
/// NO BUSINESS LOGIC - transport layer only.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DiagnosisController : ControllerBase
{
    private readonly IDiagnosisCaseRepository _caseRepository;
    private readonly DiagnosisAgentRunner _agentRunner;
    private readonly ILogger<DiagnosisController> _logger;

    public DiagnosisController(
        IDiagnosisCaseRepository caseRepository,
        DiagnosisAgentRunner agentRunner,
        ILogger<DiagnosisController> logger)
    {
        _caseRepository = caseRepository ?? throw new ArgumentNullException(nameof(caseRepository));
        _agentRunner = agentRunner ?? throw new ArgumentNullException(nameof(agentRunner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Submit vehicle symptoms for diagnosis.
    /// </summary>
    [HttpPost("submit")]
    [ProducesResponseType(typeof(SubmitSymptomsResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitSymptoms(
        [FromBody] SubmitSymptomsRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Transform DTO to domain entity (NO BUSINESS LOGIC)
            var diagnosisCase = DtoMapper.ToDomain(request);

            // Store the case
            await _caseRepository.AddAsync(diagnosisCase, cancellationToken);

            _logger.LogInformation(
                "Diagnosis case {CaseId} submitted for vehicle {Vin}",
                diagnosisCase.Id,
                request.Vehicle.Vin);

            var response = new SubmitSymptomsResponse
            {
                CaseId = diagnosisCase.Id,
                Status = diagnosisCase.Status.ToString(),
                Message = "Symptoms submitted successfully. Diagnosis will be processed by the agent."
            };

            return AcceptedAtAction(
                nameof(GetCase),
                new { id = diagnosisCase.Id },
                response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error submitting symptoms");
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get diagnosis case by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(DiagnosisCaseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCase(Guid id, CancellationToken cancellationToken)
    {
        var diagnosisCase = await _caseRepository.GetByIdAsync(id, cancellationToken);

        if (diagnosisCase == null)
        {
            return NotFound(new { error = $"Case {id} not found" });
        }

        var response = DtoMapper.ToDto(diagnosisCase);
        return Ok(response);
    }

    /// <summary>
    /// Get agent status and metrics.
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(typeof(AgentStatusResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAgentStatus(CancellationToken cancellationToken)
    {
        var pendingCount = await _agentRunner.GetPendingCountAsync(cancellationToken);
        var metrics = await _agentRunner.GetLearningMetricsAsync(cancellationToken);

        var response = new AgentStatusResponse
        {
            IsRunning = true, // Background service is always running
            PendingCases = pendingCount,
            TotalCasesProcessed = metrics.TotalCasesProcessed,
            SuccessfulDiagnoses = metrics.SuccessfulDiagnoses,
            OverallAccuracy = metrics.GetOverallAccuracy(),
            LastUpdated = metrics.LastUpdated
        };

        return Ok(response);
    }

    /// <summary>
    /// Get all cases by status.
    /// </summary>
    [HttpGet("by-status/{status}")]
    [ProducesResponseType(typeof(List<DiagnosisCaseResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCasesByStatus(string status, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<Domain.Enums.DiagnosisCaseStatus>(status, true, out var statusEnum))
        {
            return BadRequest(new { error = "Invalid status value" });
        }

        var cases = await _caseRepository.GetByStatusAsync(statusEnum, cancellationToken);
        var responses = cases.Select(DtoMapper.ToDto).ToList();

        return Ok(responses);
    }
}