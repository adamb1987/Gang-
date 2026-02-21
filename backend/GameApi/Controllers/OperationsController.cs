using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Game.Domain.Services;
using Game.Domain.Models;
using Game.Infrastructure.Repositories;

namespace GameApi.Controllers;

using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class OperationsController : ControllerBase
{
    private readonly OperationResolver _resolver;
    private readonly IOperationRepository _operations;
    private readonly ICrewRepository _crewRepo;
    private readonly IDistrictRepository _districtRepo;

    public OperationsController(OperationResolver resolver, IOperationRepository operations, ICrewRepository crewRepo, IDistrictRepository districtRepo)
    {
        _resolver = resolver;
        _operations = operations;
        _crewRepo = crewRepo;
        _districtRepo = districtRepo;
    }

    [HttpPost("start")]
    public async Task<IActionResult> Start([FromBody] StartOperationRequest req)
    {
        // server authoritative: derive player from token if available
        Guid playerId = req.PlayerId;
        if (User?.Identity?.IsAuthenticated == true)
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
            if (Guid.TryParse(sub, out var parsed)) playerId = parsed;
        }

        var op = new Operation
        {
            Id = Guid.NewGuid(),
            PlayerId = playerId,
            DistrictId = req.DistrictId,
            OperationType = req.OperationType ?? "default",
            StartTimeUtc = DateTime.UtcNow,
            EndTimeUtc = DateTime.UtcNow.AddSeconds(req.DurationSeconds > 0 ? req.DurationSeconds : 60),
            Status = OperationStatus.Pending
        };

        if (req.CrewIds != null)
        {
            foreach (var cid in req.CrewIds)
            {
                op.CrewLinks.Add(new OperationCrew { OperationId = op.Id, CrewMemberId = cid });
            }
        }

        await _operations.AddAsync(op);
        return CreatedAtAction(nameof(GetById), new { id = op.Id }, op);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var op = await _operations.GetByIdAsync(id);
        if (op == null) return NotFound();
        return Ok(op);
    }

    [HttpGet("pending")]
    public async Task<IActionResult> Pending()
    {
        var list = await _operations.GetPendingOperationsAsync(DateTime.UtcNow, 100);
        return Ok(list);
    }

    [HttpGet("history")]
    public async Task<IActionResult> History()
    {
        // derive player from token
        Guid? playerId = null;
        if (User?.Identity?.IsAuthenticated == true)
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
            if (Guid.TryParse(sub, out var parsed)) playerId = parsed;
        }

        if (playerId == null) return BadRequest("player id required");

        var list = await _operations.GetByPlayerAsync(playerId.Value, 50);
        return Ok(list);
    }
}

public record StartOperationRequest(Guid PlayerId, Guid DistrictId, List<Guid>? CrewIds, string? OperationType, int DurationSeconds);
