using System;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Game.Infrastructure.Data;

namespace GameApi.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Login_ReturnsToken_And_Districts_Authorized()
        {
            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GameDbContext>));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddDbContext<GameDbContext>(options => options.UseInMemoryDatabase("IntegrationTestDb"));
                });
            }).CreateClient();

            var loginPayload = JsonSerializer.Serialize(new { name = "itest" });
            var res = await client.PostAsync("/api/auth/login", new StringContent(loginPayload, Encoding.UTF8, "application/json"));
            res.EnsureSuccessStatusCode();

            var body = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            var token = doc.RootElement.GetProperty("token").GetString();
            Assert.False(string.IsNullOrEmpty(token));

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var dres = await client.GetAsync("/api/districts");
            dres.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task RefreshToken_Rotates_And_Allows_Authorized_Request()
        {
            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GameDbContext>));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddDbContext<GameDbContext>(options => options.UseInMemoryDatabase("IntegrationTestDb2"));
                });
            }).CreateClient();

            // login
            var loginPayload = JsonSerializer.Serialize(new { name = "itest2" });
            var res = await client.PostAsync("/api/auth/login", new StringContent(loginPayload, Encoding.UTF8, "application/json"));
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            var token = doc.RootElement.GetProperty("token").GetString();
            var refresh = doc.RootElement.GetProperty("refresh").GetString();

            Assert.False(string.IsNullOrEmpty(token));
            Assert.False(string.IsNullOrEmpty(refresh));

            // wait a tiny bit then call refresh
            var refreshPayload = JsonSerializer.Serialize(new { refreshToken = refresh });
            var rres = await client.PostAsync("/api/auth/refresh", new StringContent(refreshPayload, Encoding.UTF8, "application/json"));
            rres.EnsureSuccessStatusCode();
            var rbody = await rres.Content.ReadAsStringAsync();
            using var rdoc = JsonDocument.Parse(rbody);
            var newToken = rdoc.RootElement.GetProperty("token").GetString();
            var newRefresh = rdoc.RootElement.GetProperty("refresh").GetString();

            Assert.False(string.IsNullOrEmpty(newToken));
            Assert.False(string.IsNullOrEmpty(newRefresh));
            Assert.NotEqual(token, newToken);
            Assert.NotEqual(refresh, newRefresh);

            // use new token to access protected endpoint
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
            var dres = await client.GetAsync("/api/districts");
            dres.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task Reusing_Old_RefreshToken_Is_Rejected()
        {
            var client = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<GameDbContext>));
                    if (descriptor != null) services.Remove(descriptor);
                    services.AddDbContext<GameDbContext>(options => options.UseInMemoryDatabase("IntegrationTestDb3"));
                });
            }).CreateClient();

            // login
            var loginPayload = JsonSerializer.Serialize(new { name = "itest3" });
            var res = await client.PostAsync("/api/auth/login", new StringContent(loginPayload, Encoding.UTF8, "application/json"));
            res.EnsureSuccessStatusCode();
            var body = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            var token = doc.RootElement.GetProperty("token").GetString();
            var refresh = doc.RootElement.GetProperty("refresh").GetString();

            // rotate refresh token
            var refreshPayload = JsonSerializer.Serialize(new { refreshToken = refresh });
            var rres = await client.PostAsync("/api/auth/refresh", new StringContent(refreshPayload, Encoding.UTF8, "application/json"));
            rres.EnsureSuccessStatusCode();
            var rbody = await rres.Content.ReadAsStringAsync();
            using var rdoc = JsonDocument.Parse(rbody);
            var newRefresh = rdoc.RootElement.GetProperty("refresh").GetString();

            Assert.NotEqual(refresh, newRefresh);

            // attempt to use old refresh token again should be rejected (Unauthorized)
            var reusePayload = JsonSerializer.Serialize(new { refreshToken = refresh });
            var reuseRes = await client.PostAsync("/api/auth/refresh", new StringContent(reusePayload, Encoding.UTF8, "application/json"));
            Assert.Equal(System.Net.HttpStatusCode.Unauthorized, reuseRes.StatusCode);
        }
    }
}
