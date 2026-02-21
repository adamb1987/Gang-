using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Game.Domain.Services;
using Game.Infrastructure.Data;
using Game.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// Database
var pgConn = Environment.GetEnvironmentVariable("POSTGRES_CONN") ?? "Host=postgres;Database=game;Username=game;Password=changeme";
builder.Services.AddDbContext<GameDbContext>(opts => opts.UseNpgsql(pgConn));

// Redis (connection multiplexer)
var redisConn = Environment.GetEnvironmentVariable("REDIS_CONN") ?? "localhost:6379";
builder.Services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(sp =>
	StackExchange.Redis.ConnectionMultiplexer.Connect(redisConn));

// Domain services
builder.Services.AddSingleton<OperationResolver>();

// Infrastructure
builder.Services.AddInfrastructure(configuration);

// JWT Auth
var secret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "please_change_this_secret_for_prod";
var key = Encoding.UTF8.GetBytes(secret);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = false,
			ValidateAudience = false,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(key)
		};
	});

// Rate limiting: disabled in this scaffold build to avoid requiring extra packages.
// To enable, add the appropriate package or use built-in ASP.NET Core rate limiting
// in your deployment environment and re-add configuration here.

builder.Services.AddControllers();
builder.Services.AddHostedService<GameApi.Workers.OperationWorker>();
builder.Services.AddHostedService<GameApi.Workers.RefreshTokenCleanupService>();
// CORS for local dev PWA
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Simple in-process rate limiter (lightweight, non-distributed)
app.UseMiddleware<GameApi.Middleware.SimpleRateLimitMiddleware>();

// Apply migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
	try
	{
		var db = scope.ServiceProvider.GetRequiredService<Game.Infrastructure.Data.GameDbContext>();
		Game.Infrastructure.Seed.SeedData.EnsureSeedData(db);
	}
	catch (Exception)
	{
		// swallow for scaffold; log in real implementation
	}
}

// Rate limiter middleware disabled for scaffold build.
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
