using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CommandLib;

var dllPath = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory, "..", "..", "..", "..",
    "FileSystemCommands", "bin", "Debug", "net10.0", "FileSystemCommands.dll"));

if (!File.Exists(dllPath))
{
    Console.WriteLine($"Сборка не найдена по пути: {dllPath}. Сначала соберите проект FileSystemCommands.");
    return;
}

var assembly = Assembly.LoadFrom(dllPath);
var commandTypes = assembly.GetTypes()
    .Where(t => typeof(ICommand).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

var targetDir = Directory.GetCurrentDirectory();

foreach (var type in commandTypes)
{
    ICommand? instance = type.Name switch
    {
        "DirectorySizeCommand" => Activator.CreateInstance(type, targetDir) as ICommand,
        "FindFilesCommand" => Activator.CreateInstance(type, targetDir, "*.dll") as ICommand,
        _ => null
    };

    instance?.Execute();
}
