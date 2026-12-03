using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace oocak_aspnet.Extensions;

public static class RateLimitExtensions
{
    public static IServiceCollection AddCustomRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // 1. What happens when a user is blocked (the 429 response)
            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = 429;
                context.HttpContext.Response.ContentType = "application/json";
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    message = "Too many requests from this IP, please try again later."
                }, cancellationToken: token);
            };

            // 2. The IP Rate Limiter (40 requests / 15 minutes)
            options.AddPolicy("IpLimit", context =>
            {
                // .NET automatically handles X-Forwarded-For if you use UseForwardedHeaders
                var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ =>
                    new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 40,
                        Window = TimeSpan.FromMinutes(15),
                        QueueLimit = 0
                    });
            });
        });

        return services;
    }
}