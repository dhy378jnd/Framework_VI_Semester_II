namespace Host.Modularity;

public sealed class ModuleOptions
{
    public const string SectionName = "Modules";

    public string Directory { get; init; } = "plugins";

    /// <summary>
    /// Assembly names (without .dll) to load from the plugins directory.
    /// </summary>
    public List<string> Enabled { get; init; } = new();
}

