using System;
using System.Collections.Generic;
using PluginContracts;

namespace SamplePlugins;

public static class ExecutionLog
{
    public static List<string> Steps { get; } = new();
    public static void Clear() => Steps.Clear();
}

[PluginLoad]
[DependsOn(typeof(CoreInitPlugin))]
public class AnalyticsPlugin : ICommand
{
    public void Execute()
    {
        ExecutionLog.Steps.Add("AnalyticsPlugin");
        Console.WriteLine("Выполнен AnalyticsPlugin (после CoreInitPlugin)");
    }
}

[PluginLoad]
public class CoreInitPlugin : ICommand
{
    public void Execute()
    {
        ExecutionLog.Steps.Add("CoreInitPlugin");
        Console.WriteLine("Выполнен CoreInitPlugin (базовый)");
    }
}

[PluginLoad]
[DependsOn(typeof(AnalyticsPlugin))]
public class ReportPlugin : ICommand
{
    public void Execute()
    {
        ExecutionLog.Steps.Add("ReportPlugin");
        Console.WriteLine("Выполнен ReportPlugin (после AnalyticsPlugin)");
    }
}

public class IgnoredHelperCommand : ICommand
{
    public void Execute() => ExecutionLog.Steps.Add("Ignored");
}
