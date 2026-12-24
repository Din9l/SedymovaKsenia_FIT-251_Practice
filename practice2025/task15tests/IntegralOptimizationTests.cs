using System;
using System.IO;
using task15;
using Xunit;

namespace task15tests;

public class IntegralOptimizationTests
{
    [Fact]
    public void FindOptimalStep_ReturnsStepWithinRequiredAccuracy()
    {
        double step = IntegralExperimentRunner.FindOptimalStep(-100.0, 100.0, Math.Sin, 1e-4);
        double result = DefiniteIntegral.SolveSingleThread(-100.0, 100.0, Math.Sin, step);

        Assert.Equal(1e-4, step);
        Assert.Equal(0.0, result, 1e-4);
    }


    [Fact]
    public void Solve_MatchesSingleThreadResult()
    {
        double multi = DefiniteIntegral.Solve(-100.0, 100.0, Math.Sin, 1e-3, 4);
        double single = DefiniteIntegral.SolveSingleThread(-100.0, 100.0, Math.Sin, 1e-3);

        Assert.Equal(single, multi, 1e-6);
    }

    [Fact]
    public void RunFullAnalysis_GeneratesChartReportAndAchievesSpeedup()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, ".git")))
        {
            dir = dir.Parent;
        }

        var targetDir = dir?.FullName ?? Path.GetTempPath();

        var report = IntegralExperimentRunner.RunFullAnalysis(targetDir, maxThreads: Environment.ProcessorCount, runsPerPoint: 5);

        Assert.True(File.Exists(Path.Combine(targetDir, "integral_threads_chart.png")));
        Assert.True(File.Exists(Path.Combine(targetDir, "optimization_report.txt")));
        Assert.True(report.OptimalThreads >= 2);
        Assert.True(report.BestMultithreadedMs < report.SingleThreadedMs);
    }
}