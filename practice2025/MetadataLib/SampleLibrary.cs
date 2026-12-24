using System;
using System.IO;
using System.Linq;

namespace MetadataLib;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Constructor)]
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

public interface ICommand
{
    void Execute();
}

[DisplayName("Команда подсчёта размера каталога")]
[Version(1, 0)]
public class DirectorySizeCommand : ICommand
{
    private readonly string _path;

    [DisplayName("Конструктор с путём")]
    public DirectorySizeCommand(string path) => _path = path;

    [DisplayName("Выполнить подсчёт")]
    public void Execute()
    {
        if (!Directory.Exists(_path)) return;
        long size = Directory.GetFiles(_path, "*", SearchOption.AllDirectories).Sum(f => new FileInfo(f).Length);
        Console.WriteLine($"Размер: {size}");
    }
}

[DisplayName("Команда поиска файлов по маске")]
[Version(1, 1)]
public class FindFilesCommand : ICommand
{
    private readonly string _path;
    private readonly string _pattern;

    public FindFilesCommand(string path, string pattern)
    {
        _path = path;
        _pattern = pattern;
    }

    [DisplayName("Выполнить поиск")]
    public void Execute()
    {
        if (!Directory.Exists(_path)) return;
        var files = Directory.GetFiles(_path, _pattern);
        Console.WriteLine($"Найдено: {files.Length}");
    }
}
