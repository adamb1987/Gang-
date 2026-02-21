using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Game.Infrastructure.Repositories;
using Game.Domain.Models;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerRepository _players;

    public PlayersController(IPlayerRepository players)
    {
        _players = players;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var player = await _players.GetByIdAsync(id);
        if (player == null) return NotFound();
        return Ok(player);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] CreatePlayerRequest req)
    {
        var p = new Player { Id = Guid.NewGuid(), Name = req.Name ?? "Player", Resources = new ResourceState { Money = 0, Influence = 0, Heat = 0 } };
        await _players.AddAsync(p);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }
}

public record CreatePlayerRequest(string? Name);
