using Host.Modularity;

var builder = WebApplication.CreateBuilder(args);

var modules = ModuleRuntime.LoadAndOrderModules(builder.Configuration, builder.Environment.ContentRootPath);

foreach (var module in modules)
{
    module.ConfigureServices(builder.Services, builder.Configuration);
}

var app = builder.Build();

foreach (var module in modules)
{
    module.Initialize(app);
}

app.MapGet("/", () => new
{
    Message = "Host is running",
    LoadedModules = modules.Select(m => m.Name).ToArray()
});

app.Run();
