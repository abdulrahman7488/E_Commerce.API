using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace E_Commerce.API.ActionFilters;

public class CachedAttribute : ActionFilterAttribute
{
    private readonly int _durationInSeconds;

    public CachedAttribute(int durationInSeconds = 60)
    {
        _durationInSeconds = durationInSeconds;
    }

    public override async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        var cache = context.HttpContext.RequestServices
            .GetRequiredService<IMemoryCache>();

        var cacheKey = GenerateCacheKey(context.HttpContext.Request);

        // Check if response is cached
        if (cache.TryGetValue(cacheKey, out string? cachedResponse))
        {
            context.Result = new ContentResult
            {
                Content = cachedResponse,
                ContentType = "application/json",
                StatusCode = 200
            };
            return;
        }

        // Execute the action
        var executedContext = await next();

        // Cache the response
        if (executedContext.Result is OkObjectResult okResult)
        {
            var options = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromSeconds(_durationInSeconds));

            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            cache.Set(cacheKey, json, options);
        }
    }

    private static string GenerateCacheKey(HttpRequest request)
    {
        var keyBuilder = new StringBuilder();
        keyBuilder.Append(request.Path);

        foreach (var (key, value) in request.Query.OrderBy(q => q.Key))
            keyBuilder.Append($"|{key}={value}");

        return keyBuilder.ToString();
    }
}
