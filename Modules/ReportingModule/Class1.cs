using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;

namespace ReportingModule;

public sealed class ReportingAppModule : IAppModule
{
    public string Name => "ReportingModule";
    public IReadOnlyList<string> Requires => Array.Empty<string>();

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IReportService, ReportService>();
    }

    public void Initialize(WebApplication app)
    {
        app.MapGet("/report", (IReportService reports) =>
        {
            var report = reports.BuildReport();
            return Results.Ok(new { Report = report });
        });
    }
}

public interface IReportService
{
    string BuildReport();
}

internal sealed class ReportService : IReportService
{
    private readonly TimeProvider _timeProvider;

    public ReportService(TimeProvider timeProvider)
    {
        _timeProvider = timeProvider;
    }

    public string BuildReport()
    {
        return $"Report generated at {_timeProvider.GetUtcNow():O}";
    }
}
