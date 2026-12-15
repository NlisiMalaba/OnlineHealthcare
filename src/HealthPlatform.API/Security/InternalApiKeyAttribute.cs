using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HealthPlatform.API.Security;

/// <summary>
/// Validates X-Internal-Api-Key against AiService:ApiKey for service-to-service calls.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class InternalApiKeyAttribute : Attribute, IAsyncActionFilter
{
    public const string HeaderName = "X-Internal-Api-Key";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var expected = context.HttpContext.RequestServices
            .GetRequiredService<IConfiguration>()["AiService:ApiKey"]
            ?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(expected))
        {
            // Dev/test without configured key: allow through (mirrors AI service local mode).
            await next();
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var provided)
            || !string.Equals(provided.ToString(), expected, StringComparison.Ordinal))
        {
            context.Result = new UnauthorizedObjectResult(new
            {
                error = new
                {
                    code = "UNAUTHORIZED",
                    message = "Invalid or missing internal API key."
                }
            });
            return;
        }

        await next();
    }
}
