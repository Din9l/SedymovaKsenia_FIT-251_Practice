using System;
using System.IO;
using PluginHost;
using SamplePlugins;
using Xunit;

namespace task10tests;

public class PluginSystemTests
{
    [Fact]
    public void LoadAndExecutePlugins_RespectsDependencyOrderAndAttribute()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"Plugins_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempDir);

        try
        {
            var sourceDll = typeof(CoreInitPlugin).Assembly.Location;
            var destDll = Path.Combine(tempDir, Path.GetFileName(sourceDll));
            File.Copy(sourceDll, destDll, true);

            ExecutionLog.Clear();
            PluginManager.LoadAndExecutePlugins(tempDir);

            Assert.Equal(
                new[] { "CoreInitPlugin", "AnalyticsPlugin", "ReportPlugin" },
                ExecutionLog.Steps);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
}
