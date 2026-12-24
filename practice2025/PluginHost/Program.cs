using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using PluginContracts;

namespace PluginHost;

public class Program
{
    public static void Main(string[] args)
    {
        var pluginsDir = args.Length > 0 ? args[0] : AppContext.BaseDirectory;
        PluginManager.LoadAndExecutePlugins(pluginsDir);
    }
}

public static class PluginManager
{
    public static void LoadAndExecutePlugins(string folderPath)
    {
        if (!Directory.Exists(folderPath)) return;

        var pluginTypes = new List<Type>();
        foreach (var dllPath in Directory.GetFiles(folderPath, "*.dll"))
        {
            Assembly asm;
            try
            {
                asm = Assembly.LoadFrom(Path.GetFullPath(dllPath));
            }
            catch
            {
                continue;
            }

            var matching = asm.GetTypes().Where(t =>
                t.IsClass &&
                !t.IsAbstract &&
                typeof(ICommand).IsAssignableFrom(t) &&
                t.GetCustomAttribute<PluginLoadAttribute>() != null &&
                t.GetConstructor(Type.EmptyTypes) != null);

            pluginTypes.AddRange(matching);
        }

        var distinctPlugins = pluginTypes.Distinct().ToList();
        var sorted = SortByDependencies(distinctPlugins);

        foreach (var type in sorted)
        {
            if (Activator.CreateInstance(type) is ICommand command)
            {
                command.Execute();
            }
        }
    }

    private static List<Type> SortByDependencies(List<Type> plugins)
    {
        var result = new List<Type>();
        var visited = new HashSet<Type>();
        var visiting = new HashSet<Type>();
        var pluginMap = plugins.ToDictionary(t => t.FullName ?? t.Name, t => t);

        void Visit(Type current)
        {
            if (visited.Contains(current)) return;
            if (!visiting.Add(current))
                throw new InvalidOperationException($"Обнаружена циклическая зависимость плагинов: {current.Name}");

            var deps = current.GetCustomAttributes<DependsOnAttribute>();
            foreach (var dep in deps)
            {
                var key = dep.DependencyType.FullName ?? dep.DependencyType.Name;
                if (pluginMap.TryGetValue(key, out var targetDep))
                {
                    Visit(targetDep);
                }
            }

            visiting.Remove(current);
            visited.Add(current);
            result.Add(current);
        }

        foreach (var plugin in plugins)
        {
            Visit(plugin);
        }

        return result;
    }
}
