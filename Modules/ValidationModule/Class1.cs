using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;

namespace ValidationModule;

public sealed class ValidationAppModule : IAppModule
{
    public string Name => "ValidationModule";
    public IReadOnlyList<string> Requires => Array.Empty<string>();

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRequestHeaderValidator, RequestHeaderValidator>();
    }

    public void Initialize(WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/report")
                || context.Request.Path.StartsWithSegments("/export"))
            {
                var validator = context.RequestServices.GetRequiredService<IRequestHeaderValidator>();
                var error = validator.Validate(context);
                if (error is not null)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new { Error = error });
                    return;
                }
            }

            await next();
        });
    }
}

public interface IRequestHeaderValidator
{
    string? Validate(HttpContext context);
}

internal sealed class RequestHeaderValidator : IRequestHeaderValidator
{
    public string? Validate(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue("X-Request-Id", out var value) || string.IsNullOrWhiteSpace(value))
        {
            return "Отсутствует обязательный заголовок 'X-Request-Id'.";
        }

        return null;
    }
}
