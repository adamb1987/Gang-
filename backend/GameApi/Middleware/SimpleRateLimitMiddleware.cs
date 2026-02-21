using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GameApi.Middleware;

public class SimpleRateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ConcurrentDictionary<string, RequestCounter> _counters = new();
    private readonly TimeSpan _window = TimeSpan.FromMinutes(1);

    public SimpleRateLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        int limit = 120; // default per-window
        if (path.StartsWith("/api/auth/login")) limit = 10;
        else if (path.StartsWith("/api/auth/refresh")) limit = 5;

        var key = GetKey(context);
        var now = DateTime.UtcNow;

        var counter = _counters.GetOrAdd(key, _ => new RequestCounter { WindowStart = now, Count = 0 });

        lock (counter)
        {
            if (now - counter.WindowStart >= _window)
            {
                counter.WindowStart = now;
                counter.Count = 0;
            }

            if (counter.Count >= limit)
            {
                var retryAfter = (int)(_window - (now - counter.WindowStart)).TotalSeconds;
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = retryAfter.ToString();
                return;
            }

            counter.Count++;
        }

        await _next(context);
    }

    private static string GetKey(HttpContext ctx)
    {
        // Prefer authenticated user id when available
        var sub = ctx.User?.FindFirst("sub")?.Value ?? ctx.User?.Identity?.Name;
        if (!string.IsNullOrEmpty(sub)) return $"user:{sub}";

        var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"ip:{ip}";
    }

    private class RequestCounter
    {
        public DateTime WindowStart;
        public int Count;
    }
}
