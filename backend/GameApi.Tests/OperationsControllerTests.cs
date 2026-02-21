using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Game.Infrastructure.Data;
using Game.Infrastructure.Repositories;
using GameApi.Controllers;
using Game.Domain.Models;

namespace GameApi.Tests
{
    public class OperationsControllerTests
    {
        private GameDbContext CreateDb()
        {
            var opts = new DbContextOptionsBuilder<GameDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            return new GameDbContext(opts);
        }

        [Fact]
        public async Task StartOperation_Then_PendingIncludesIt()
        {
            using var db = CreateDb();
            var playerRepo = new PlayerRepository(db);
            var opRepo = new OperationRepository(db);
            var crewRepo = new CrewRepository(db);
            var districtRepo = new DistrictRepository(db);

            // seed player, district, crew
            var player = new Player { Id = Guid.NewGuid(), Name = "P", Resources = new ResourceState { Money = 100 } };
            var district = new District { Id = Guid.NewGuid(), Name = "D", Difficulty = 0.2, HeatSensitivity = 1.0, IncomePotential = 50 };
            var crew = new CrewMember { Id = Guid.NewGuid(), Name = "C", Intimidation = 5, Stealth = 5, XPLevel = 1 };

            await db.Players.AddAsync(player);
            await db.Districts.AddAsync(district);
            await db.CrewMembers.AddAsync(crew);
            await db.SaveChangesAsync();

            var controller = new OperationsController(new Game.Domain.Services.OperationResolver(), opRepo, crewRepo, districtRepo);
            // set authenticated user principal so [Authorize] passes and sub claim contains player id
            var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            var identity = new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub, player.Id.ToString() ) }, "Test");
            httpContext.User = new System.Security.Claims.ClaimsPrincipal(identity);
            controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };

            var req = new StartOperationRequest(player.Id, district.Id, new List<Guid> { crew.Id }, "rob", 1);
            var startRes = await controller.Start(req) as Microsoft.AspNetCore.Mvc.CreatedAtActionResult;
            Assert.NotNull(startRes);

            var pendingRes = await controller.Pending() as Microsoft.AspNetCore.Mvc.OkObjectResult;
            Assert.NotNull(pendingRes);
            var list = pendingRes.Value as List<Operation>;
            Assert.NotNull(list);
            Assert.Single(list);
        }
    }
}
