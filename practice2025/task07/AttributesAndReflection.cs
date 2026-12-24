using System;
using System.Reflection;

namespace task07;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)]
public class DisplayNameAttribute : Attribute
{
    public string DisplayName { get; }
    public DisplayNameAttribute(string displayName) => DisplayName = displayName;
}

[AttributeUsage(AttributeTargets.Class)]
public class VersionAttribute : Attribute
{
    public int Major { get; }
    public int Minor { get; }
    public VersionAttribute(int major, int minor)
    {
        Major = major;
        Minor = minor;
    }
}
[DisplayName("Пример класса")]
[Version(1, 0)]
public class SampleClass
{
    [DisplayName("Числовое свойство")]
    public int Number { get; set; }

    [DisplayName("Тестовый метод")]
    public void TestMethod() { }
}

public static class ReflectionHelper
{
    public static void PrintTypeInfo(Type type)
    {
        var classDisplay = type.GetCustomAttribute<DisplayNameAttribute>();
        if (classDisplay != null)
            Console.WriteLine($"Класс: {classDisplay.DisplayName}");

        var version = type.GetCustomAttribute<VersionAttribute>();
        if (version != null)
            Console.WriteLine($"Версия: {version.Major}.{version.Minor}");

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            var propDisplay = prop.GetCustomAttribute<DisplayNameAttribute>();
            Console.WriteLine(propDisplay != null
                ? $"Свойство {prop.Name}: {propDisplay.DisplayName}"
                : $"Свойство {prop.Name}");
        }

        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (method.IsSpecialName) continue;
            var methodDisplay = method.GetCustomAttribute<DisplayNameAttribute>();
            Console.WriteLine(methodDisplay != null
                ? $"Метод {method.Name}: {methodDisplay.DisplayName}"
                : $"Метод {method.Name}");
        }
    }
}
