using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace MetadataViewer;

public class Program
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Укажите путь к DLL в параметрах командной строки.");
            return;
        }

        AssemblyInspector.PrintMetadata(args[0]);
    }
}

public static class AssemblyInspector
{
    public static void PrintMetadata(string dllPath)
    {
        if (!File.Exists(dllPath))
        {
            Console.WriteLine($"Файл не найден: {dllPath}");
            return;
        }

        var assembly = Assembly.LoadFrom(Path.GetFullPath(dllPath));
        var classes = assembly.GetTypes().Where(t => t.IsClass);

        foreach (var type in classes)
        {
            Console.WriteLine($"=== Класс: {type.FullName} ===");

            var classAttrs = type.GetCustomAttributes(false);
            Console.WriteLine("  Атрибуты класса:");
            foreach (var attr in classAttrs)
                Console.WriteLine($"    - {attr.GetType().Name}");

            Console.WriteLine("  Конструкторы:");
            foreach (var ctor in type.GetConstructors(BindingFlags.Public | BindingFlags.Instance))
            {
                var ctorParams = string.Join(", ", ctor.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                Console.WriteLine($"    - .ctor({ctorParams})");
            }

            Console.WriteLine("  Методы:");
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                              .Where(m => !m.IsSpecialName);

            foreach (var method in methods)
            {
                var methodParams = string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
                var methodAttrs = string.Join(", ", method.GetCustomAttributes(false).Select(a => a.GetType().Name));
                var attrText = string.IsNullOrEmpty(methodAttrs) ? "" : $" [Атрибуты: {methodAttrs}]";
                Console.WriteLine($"    - {method.ReturnType.Name} {method.Name}({methodParams}){attrText}");
            }
        }
    }
}
