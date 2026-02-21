using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Game.Infrastructure.Repositories;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CrewController : ControllerBase
{
    private readonly IPlayerRepository _players;
    private readonly ICrewRepository _crew;

    public CrewController(IPlayerRepository players, ICrewRepository crew)
    {
        _players = players;
        _crew = crew;
    }

    [HttpGet("player")]
    public async Task<IActionResult> ForCurrentPlayer()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        if (!Guid.TryParse(sub, out var playerId)) return BadRequest("invalid player id");

        var player = await _players.GetByIdAsync(playerId);
        if (player == null) return NotFound();

        if (player.CrewIds == null || player.CrewIds.Count == 0) return Ok(new object[] { });

        var crew = await _crew.GetByIdsAsync(player.CrewIds);
        return Ok(crew);
    }
}
