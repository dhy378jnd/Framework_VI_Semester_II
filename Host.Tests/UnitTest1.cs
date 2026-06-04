using Host.Modularity;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;
using ReportingModule;
using ExportModule;

namespace Host.Tests;

public class ModuleGraphTests
{
    [Fact]
    public void Orders_modules_by_dependencies()
    {
        var c = new FakeModule("C");
        var b = new FakeModule("B", "C");
        var a = new FakeModule("A", "B");

        var ordered = ModuleGraph.OrderByDependencies(new IAppModule[] { a, b, c }).Select(m => m.Name).ToArray();

        Assert.Equal(new[] { "C", "B", "A" }, ordered);
    }

    [Fact]
    public void Throws_clear_error_on_missing_module()
    {
        var a = new FakeModule("A", "Missing");

        var ex = Assert.Throws<ModuleLoadException>(() => ModuleGraph.OrderByDependencies(new[] { a }));

        Assert.Contains("требует", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Missing", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Throws_clear_error_on_cycle()
    {
        var a = new FakeModule("A", "B");
        var b = new FakeModule("B", "A");

        var ex = Assert.Throws<ModuleLoadException>(() => ModuleGraph.OrderByDependencies(new IAppModule[] { a, b }));

        Assert.Contains("цикл", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class FakeModule : IAppModule
    {
        private readonly string[] _requires;

        public FakeModule(string name, params string[] requires)
        {
            Name = name;
            _requires = requires ?? Array.Empty<string>();
        }

        public string Name { get; }
        public IReadOnlyList<string> Requires => _requires;
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration) { }
        public void Initialize(WebApplication app) { }
    }
}

public class DependencyInjectionTests
{
    [Fact]
    public void Services_are_resolved_via_container_across_modules()
    {
        var services = new ServiceCollection();
        var config = new ConfigurationBuilder().Build();

        new ReportingAppModule().ConfigureServices(services, config);
        new ExportAppModule().ConfigureServices(services, config);

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        var export = scope.ServiceProvider.GetRequiredService<IExportService>();
        Assert.NotNull(export);

        var report = scope.ServiceProvider.GetRequiredService<IReportService>();
        Assert.NotNull(report);
    }
}
