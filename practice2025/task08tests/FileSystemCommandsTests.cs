using System;
using System.IO;
using FileSystemCommands;
using Xunit;

namespace task08tests;

public class FileSystemCommandsTests
{
    [Fact]
    public void DirectorySizeCommand_CalculatesExactByteTotal()
    {
        var tempFolder = Path.Combine(Path.GetTempPath(), $"DirSize_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempFolder);
        try
        {
            File.WriteAllBytes(Path.Combine(tempFolder, "a.bin"), new byte[12]);
            File.WriteAllBytes(Path.Combine(tempFolder, "b.bin"), new byte[8]);

            var cmd = new DirectorySizeCommand(tempFolder);
            cmd.Execute();

            Assert.Equal(20, cmd.TotalSize);
        }
        finally
        {
            Directory.Delete(tempFolder, true);
        }
    }

    [Fact]
    public void FindFilesCommand_FiltersByExtensionMask()
    {
        var tempFolder = Path.Combine(Path.GetTempPath(), $"FindMask_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempFolder);
        try
        {
            File.WriteAllText(Path.Combine(tempFolder, "doc1.txt"), "one");
            File.WriteAllText(Path.Combine(tempFolder, "data.csv"), "two");

            var cmd = new FindFilesCommand(tempFolder, "*.txt");
            cmd.Execute();

            Assert.Single(cmd.FoundFiles);
            Assert.EndsWith("doc1.txt", cmd.FoundFiles[0]);
        }
        finally
        {
            Directory.Delete(tempFolder, true);
        }
    }
}
