using System;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using Game.Infrastructure.Data;
using Game.Infrastructure.Repositories;
using GameApi.Controllers;
using Game.Domain.Models;

namespace GameApi.Tests
{
    public class PlayersControllerTests
    {
        private GameDbContext CreateDb()
        {
            var opts = new DbContextOptionsBuilder<GameDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            return new GameDbContext(opts);
        }

        [Fact]
        public async Task CreateAndGet_Player_Succeeds()
        {
            using var db = CreateDb();
            var repo = new PlayerRepository(db);
            var controller = new PlayersController(repo);
            // set authenticated user principal so [Authorize] passes
            var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
            var identity = new System.Security.Claims.ClaimsIdentity(new[] { new System.Security.Claims.Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub, "" ) }, "Test");
            httpContext.User = new System.Security.Claims.ClaimsPrincipal(identity);
            controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };

            var create = new CreatePlayerRequest("Tester");
            var createResult = await controller.Create(create) as Microsoft.AspNetCore.Mvc.CreatedAtActionResult;
            Assert.NotNull(createResult);

            var created = createResult.Value as Player;
            Assert.NotNull(created);

            var getResult = await controller.Get(created.Id) as Microsoft.AspNetCore.Mvc.OkObjectResult;
            Assert.NotNull(getResult);
            var fetched = getResult.Value as Player;
            Assert.Equal("Tester", fetched?.Name);
        }
    }
}
