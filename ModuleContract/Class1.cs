using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ModuleContract;

public interface IAppModule
{
    string Name { get; }
    IReadOnlyList<string> Requires { get; }

    void ConfigureServices(IServiceCollection services, IConfiguration configuration);
    void Initialize(WebApplication app);
}
