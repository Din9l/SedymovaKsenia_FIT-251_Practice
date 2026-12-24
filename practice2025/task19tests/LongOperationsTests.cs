using System;
using System.IO;
using System.Linq;
using System.Threading;
using task19;
using Xunit;

namespace task19tests;

public class LongOperationsTests
{
    [Fact]
    public void Scenario_ExecutesFiveTestCommandsThreeTimesEach_AndStopsWithHardStop()
    {
        var originalOut = Console.Out;
        using var sw = new StringWriter();
        Console.SetOut(sw);

        try
        {
            var commands = LongOperationScenario.RunFiveCommandsThreeTimesWithHardStop();

            Assert.Equal(5, commands.Count);
            Assert.All(commands, cmd => Assert.Equal(3, cmd.CallCount));

            var output = sw.ToString();
            for (int id = 1; id <= 5; id++)
            {
                for (int call = 1; call <= 3; call++)
                {
                    Assert.Contains($"Поток {id} вызов {call}", output);
                }
            }
        }
        finally
        {
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void HardStop_InterruptsOngoingLongCommandsImmediately()
    {
        var server = new ServerThread();
        var cmd = new TestCommand(1);
        using var firstCallDone = new ManualResetEventSlim(false);
        using var allowMore = new ManualResetEventSlim(false);

        var tracked = new ActionCommand(() =>
        {
            cmd.Execute();
            if (cmd.CallCount == 1)
            {
                firstCallDone.Set();
                allowMore.Wait(TimeSpan.FromSeconds(5));
            }
        });

        
        server.Enqueue(new ScheduleCommand(server.Scheduler, new RepeatingCommand(tracked, maxCalls: 100)));
        server.Start();

        Assert.True(firstCallDone.Wait(TimeSpan.FromSeconds(5)));
        server.Enqueue(new HardStopCommand(server));
        allowMore.Set();

        Assert.True(server.Join(TimeSpan.FromSeconds(5)));
        Assert.True(cmd.CallCount < 100);
    }
}
