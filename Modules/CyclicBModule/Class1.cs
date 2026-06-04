using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModuleContract;

namespace CyclicBModule;

public sealed class CyclicBAppModule : IAppModule
{
    public string Name => "CyclicBModule";
    public IReadOnlyList<string> Requires => new[] { "CyclicAModule" };

    public void ConfigureServices(IServiceCollection services, IConfiguration configuration) { }
    public void Initialize(WebApplication app) { }
}
