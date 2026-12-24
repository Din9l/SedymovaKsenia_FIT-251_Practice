using System;
using System.IO;
using System.Linq;
using CommandLib;

namespace FileSystemCommands;

public class DirectorySizeCommand : ICommand
{
    private readonly string _path;
    public long TotalSize { get; private set; }

    public DirectorySizeCommand(string path) => _path = path;

    public void Execute()
    {
        if (!Directory.Exists(_path))
        {
            TotalSize = 0;
            Console.WriteLine($"Каталог не найден: {_path}");
            return;
        }

        TotalSize = Directory.GetFiles(_path, "*", SearchOption.AllDirectories)
            .Sum(f => new FileInfo(f).Length);

        Console.WriteLine($"Размер каталога '{_path}': {TotalSize} байт");
    }
}

public class FindFilesCommand : ICommand
{
    private readonly string _path;
    private readonly string _pattern;
    public string[] FoundFiles { get; private set; } = Array.Empty<string>();

    public FindFilesCommand(string path, string pattern)
    {
        _path = path;
        _pattern = pattern;
    }

    public void Execute()
    {
        if (!Directory.Exists(_path))
        {
            FoundFiles = Array.Empty<string>();
            Console.WriteLine($"Каталог не найден: {_path}");
            return;
        }

        FoundFiles = Directory.GetFiles(_path, _pattern, SearchOption.TopDirectoryOnly);
        Console.WriteLine($"Найдено файлов по маске '{_pattern}': {FoundFiles.Length}");
    }
}
