using ModuleContract;

namespace Host.Modularity;

public static class ModuleGraph
{
    public static IReadOnlyList<IAppModule> OrderByDependencies(IEnumerable<IAppModule> modules)
    {
        var byName = modules.ToDictionary(m => m.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var module in byName.Values)
        {
            foreach (var required in module.Requires)
            {
                if (!byName.ContainsKey(required))
                {
                    throw new ModuleLoadException(
                        $"Модуль '{module.Name}' требует '{required}', но он не загружен. " +
                        $"Проверьте список '{ModuleOptions.SectionName}:Enabled' и содержимое каталога плагинов."
                    );
                }
            }
        }

        var state = new Dictionary<string, VisitState>(StringComparer.OrdinalIgnoreCase);
        var result = new List<IAppModule>();
        var stack = new List<string>();

        foreach (var module in byName.Values)
        {
            Dfs(module.Name);
        }

        return result;

        void Dfs(string name)
        {
            if (state.TryGetValue(name, out var s))
            {
                if (s == VisitState.Visited) return;
                if (s == VisitState.Visiting)
                {
                    var startIdx = stack.FindIndex(x => x.Equals(name, StringComparison.OrdinalIgnoreCase));
                    var cycle = startIdx >= 0 ? stack.Skip(startIdx).Concat(new[] { name }) : new[] { name, name };
                    throw new ModuleLoadException($"Обнаружен цикл зависимостей модулей: {string.Join(" -> ", cycle)}");
                }
            }

            state[name] = VisitState.Visiting;
            stack.Add(name);

            var module = byName[name];
            foreach (var dep in module.Requires)
            {
                Dfs(dep);
            }

            stack.RemoveAt(stack.Count - 1);
            state[name] = VisitState.Visited;
            result.Add(module);
        }
    }

    private enum VisitState
    {
        Visiting,
        Visited
    }
}

