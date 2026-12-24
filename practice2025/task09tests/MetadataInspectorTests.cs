using System;
using System.IO;
using MetadataLib;
using MetadataViewer;
using Xunit;

namespace task09tests;

public class MetadataInspectorTests
{
    [Fact]
    public void PrintMetadata_ValidAssembly_OutputsClassesAttributesAndConstructors()
    {
        var dllPath = typeof(DirectorySizeCommand).Assembly.Location;
        using var sw = new StringWriter();
        Console.SetOut(sw);

        AssemblyInspector.PrintMetadata(dllPath);
        var output = sw.ToString();

        Assert.Contains("DirectorySizeCommand", output);
        Assert.Contains("FindFilesCommand", output);
        Assert.Contains("DisplayNameAttribute", output);
        Assert.Contains("VersionAttribute", output);
        Assert.Contains(".ctor(String path)", output);
        Assert.Contains(".ctor(String path, String pattern)", output);
        Assert.Contains("Void Execute()", output);
    }

    [Fact]
    public void Main_WithoutArgs_PrintsUsageHint()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);

        Program.Main(Array.Empty<string>());

        Assert.Contains("Укажите путь к DLL", sw.ToString());
    }
}
