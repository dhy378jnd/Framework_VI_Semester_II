using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;
using ReportingModule;

namespace ExportModule;

public sealed class ExportAppModule : IAppModule
{
    public string Name => "ExportModule";
    public IReadOnlyList<string> Requires => new[] { "ReportingModule" };

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IExportService, ExportService>();
    }

    public void Initialize(WebApplication app)
    {
        app.MapPost("/export", async (IExportService exports, HttpContext http) =>
        {
            var filePath = await exports.ExportReportAsync(http.RequestAborted);
            return Results.Ok(new { File = filePath });
        });
    }
}

public interface IExportService
{
    Task<string> ExportReportAsync(CancellationToken cancellationToken);
}

internal sealed class ExportService : IExportService
{
    private readonly IReportService _reports;

    public ExportService(IReportService reports)
    {
        _reports = reports;
    }

    public async Task<string> ExportReportAsync(CancellationToken cancellationToken)
    {
        var report = _reports.BuildReport();
        var fileName = $"report-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}.txt";
        var filePath = Path.Combine(Path.GetTempPath(), fileName);

        await File.WriteAllTextAsync(filePath, report, cancellationToken);
        return filePath;
    }
}
