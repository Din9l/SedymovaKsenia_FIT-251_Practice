using System;
using System.Collections.Generic;
using System.Threading;
using task18;
using Xunit;

namespace task18tests;

public class CommandSchedulerTests
{
    [Fact]
    public void RoundRobinScheduler_InterleavesTwoLongCommandsFairly()
    {
        var server = new ServerThread();
        var log = new List<string>();

        var gameA = new SteppedLongCommand(3, step => log.Add($"A{step}"));
        var gameB = new SteppedLongCommand(3, step => log.Add($"B{step}"));

        server.Enqueue(new ScheduleLongCommand(server.Scheduler, gameA));
        server.Enqueue(new ScheduleLongCommand(server.Scheduler, gameB));
        server.Enqueue(new SoftStopCommand(server));

        server.Start();
        Assert.True(server.Join(TimeSpan.FromSeconds(5)));

        Assert.True(gameA.IsCompleted);
        Assert.True(gameB.IsCompleted);
        Assert.Equal(new[] { "A1", "B1", "A2", "B2", "A3", "B3" }, log);
    }

    [Fact]
    public void ShortCommand_ExecutesBetweenStepsOfLongCommand()
    {
        var server = new ServerThread();
        var log = new List<string>();
        using var firstStepDone = new ManualResetEventSlim(false);
        using var allowNextSteps = new ManualResetEventSlim(false);

        var longTask = new SteppedLongCommand(3, step =>
        {
            log.Add($"Long{step}");
            if (step == 1)
            {
                firstStepDone.Set();
                allowNextSteps.Wait(TimeSpan.FromSeconds(5));
            }
        });

        server.Enqueue(new ScheduleLongCommand(server.Scheduler, longTask));
        server.Start();

        Assert.True(firstStepDone.Wait(TimeSpan.FromSeconds(5)));

      
        server.Enqueue(new ActionCommand(() => log.Add("FastCmd")));
        server.Enqueue(new SoftStopCommand(server));
        allowNextSteps.Set();

        Assert.True(server.Join(TimeSpan.FromSeconds(5)));

        Assert.Equal(new[] { "Long1", "FastCmd", "Long2", "Long3" }, log);
    }

    [Fact]
    public void HardStop_InterruptsUnfinishedLongCommand()
    {
        var server = new ServerThread();
        var log = new List<string>();
        using var firstStepDone = new ManualResetEventSlim(false);
        using var releaseStep = new ManualResetEventSlim(false);

        var longTask = new SteppedLongCommand(5, step =>
        {
            log.Add($"Step{step}");
            if (step == 1)
            {
                firstStepDone.Set();
                releaseStep.Wait(TimeSpan.FromSeconds(5));
            }
        });

        server.Enqueue(new ScheduleLongCommand(server.Scheduler, longTask));
        server.Start();

        Assert.True(firstStepDone.Wait(TimeSpan.FromSeconds(5)));
        server.Enqueue(new HardStopCommand(server));
        releaseStep.Set();

        Assert.True(server.Join(TimeSpan.FromSeconds(5)));
        Assert.False(longTask.IsCompleted);
        Assert.Equal(new[] { "Step1" }, log);
    }

    [Fact]
    public void SoftStop_WaitsUntilAllScheduledLongCommandsComplete()
    {
        var server = new ServerThread();
        var longTask = new SteppedLongCommand(4);

        server.Enqueue(new ScheduleLongCommand(server.Scheduler, longTask));
        server.Enqueue(new SoftStopCommand(server));

        server.Start();
        Assert.True(server.Join(TimeSpan.FromSeconds(5)));
        Assert.True(longTask.IsCompleted);
        Assert.Equal(4, longTask.CurrentStep);
    }
}
