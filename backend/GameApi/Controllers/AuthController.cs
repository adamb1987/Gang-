using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Game.Infrastructure.Repositories;
using Game.Domain.Models;

namespace GameApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IPlayerRepository _players;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly IConfiguration _config;

    public AuthController(IPlayerRepository players, IRefreshTokenRepository refreshTokens, IConfiguration config)
    {
        _players = players;
        _refreshTokens = refreshTokens;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        // Find or create player by name (MVP)
        Player? player = null;

        // naive lookup - repository doesn't support find by name; load by id if provided
        if (req.PlayerId != Guid.Empty)
        {
            player = await _players.GetByIdAsync(req.PlayerId);
        }

        if (player == null && !string.IsNullOrWhiteSpace(req.Name))
        {
            player = new Player { Id = Guid.NewGuid(), Name = req.Name, Resources = new ResourceState { Money = 0, Influence = 0, Heat = 0 } };
            await _players.AddAsync(player);
        }

        if (player == null) return BadRequest("Player not found or name not provided");

        var secret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? _config["JWT_SECRET"] ?? "please_change_for_prod";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, player.Id.ToString()),
            new Claim("name", player.Name ?? ""),
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(20),
            signingCredentials: creds
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        // create refresh token persisted server-side
        var refresh = new Game.Domain.Models.RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = Guid.NewGuid().ToString("N"),
            PlayerId = player.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(14),
            Revoked = false
        };

        await _refreshTokens.AddAsync(refresh);

        return Ok(new { token = jwt, refresh = refresh.Token, player });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RefreshToken)) return BadRequest();

        var stored = await _refreshTokens.GetByTokenAsync(req.RefreshToken);
        if (stored == null || stored.Revoked || stored.ExpiresUtc <= DateTime.UtcNow) return Unauthorized();

        var player = await _players.GetByIdAsync(stored.PlayerId);
        if (player == null) return Unauthorized();

        var secret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? _config["JWT_SECRET"] ?? "please_change_for_prod";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub, player.Id.ToString()),
            new Claim("name", player.Name ?? ""),
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(20),
            signingCredentials: creds
        );

        // rotate refresh token: revoke old, create new
        await _refreshTokens.RevokeAsync(stored);
        var newRefresh = new Game.Domain.Models.RefreshToken
        {
            Id = Guid.NewGuid(),
            Token = Guid.NewGuid().ToString("N"),
            PlayerId = player.Id,
            ExpiresUtc = DateTime.UtcNow.AddDays(14),
            Revoked = false
        };
        await _refreshTokens.AddAsync(newRefresh);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new { token = jwt, refresh = newRefresh.Token, player });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] RefreshRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RefreshToken)) return BadRequest();
        var stored = await _refreshTokens.GetByTokenAsync(req.RefreshToken);
        if (stored == null) return NotFound();
        await _refreshTokens.RevokeAsync(stored);
        return Ok();
    }
}

public record RefreshRequest(string? RefreshToken);

public record LoginRequest(Guid PlayerId, string? Name);
