using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;

namespace CyclicAModule;

public sealed class CyclicAAppModule : IAppModule
{
    public string Name => "CyclicAModule";
    public IReadOnlyList<string> Requires => new[] { "CyclicBModule" };

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration) { }
    public void Initialize(WebApplication app) { }
}
