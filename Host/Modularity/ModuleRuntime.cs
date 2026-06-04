using System.Reflection;
using System.Runtime.Loader;
using Microsoft.Extensions.Configuration;
using ModuleContract;

namespace Host.Modularity;

public static class ModuleRuntime
{
    public static IReadOnlyList<IAppModule> LoadAndOrderModules(IConfiguration configuration, string contentRootPath)
    {
        var options = configuration.GetSection(ModuleOptions.SectionName).Get<ModuleOptions>() ?? new ModuleOptions();

        if (options.Enabled.Count == 0)
        {
            return Array.Empty<IAppModule>();
        }

        var pluginsDir = Path.GetFullPath(Path.Combine(contentRootPath, options.Directory));
        if (!Directory.Exists(pluginsDir))
        {
            throw new ModuleLoadException($"Каталог плагинов не найден: '{pluginsDir}'. Создайте папку или исправьте настройку '{ModuleOptions.SectionName}:Directory'.");
        }

        var discovered = new Dictionary<string, IAppModule>(StringComparer.OrdinalIgnoreCase);

        foreach (var assemblyName in options.Enabled)
        {
            var dllPath = Path.Combine(pluginsDir, $"{assemblyName}.dll");
            if (!File.Exists(dllPath))
            {
                throw new ModuleLoadException($"Не найден модуль '{assemblyName}'. Ожидался файл: '{dllPath}'.");
            }

            Assembly assembly;
            try
            {
                assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(dllPath);
            }
            catch (Exception ex)
            {
                throw new ModuleLoadException($"Не удалось загрузить модуль '{assemblyName}' из '{dllPath}'.", ex);
            }

            var moduleTypes = assembly
                .GetTypes()
                .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IAppModule).IsAssignableFrom(t))
                .ToArray();

            if (moduleTypes.Length == 0)
            {
                throw new ModuleLoadException($"В сборке '{assemblyName}' не найден тип, реализующий IAppModule.");
            }

            foreach (var type in moduleTypes)
            {
                IAppModule module;
                try
                {
                    module = (IAppModule)Activator.CreateInstance(type)!;
                }
                catch (Exception ex)
                {
                    throw new ModuleLoadException($"Не удалось создать экземпляр модуля '{type.FullName}' (нужен публичный конструктор без параметров).", ex);
                }

                if (string.IsNullOrWhiteSpace(module.Name))
                {
                    throw new ModuleLoadException($"Модуль в сборке '{assemblyName}' вернул пустое Name (тип: '{type.FullName}').");
                }

                if (!discovered.TryAdd(module.Name, module))
                {
                    throw new ModuleLoadException($"Найдено два модуля с одинаковым именем '{module.Name}'.");
                }
            }
        }

        return ModuleGraph.OrderByDependencies(discovered.Values);
    }
}

