using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace task19;

public interface ICommand
{
    void Execute();
}

public interface ILongCommand : ICommand
{
    bool IsCompleted { get; }
}

public interface IScheduler
{
    bool HasCommand();
    ICommand Select();
    void Add(ICommand cmd);
}

public class ActionCommand(Action action) : ICommand
{
    private readonly Action _action = action ?? throw new ArgumentNullException(nameof(action));
    public void Execute() => _action();
}

public class TestCommand(int id) : ICommand
{
    private int counter = 0;

    public int Id => id;
    public int CallCount => counter;

    public void Execute()
    {
        Console.WriteLine($"Поток {id} вызов {++counter}");
    }
}

public class RepeatingCommand(ICommand innerCommand, int maxCalls = int.MaxValue) : ILongCommand
{
    private readonly ICommand _innerCommand = innerCommand ?? throw new ArgumentNullException(nameof(innerCommand));
    private int _executedCalls = 0;

    public ICommand InnerCommand => _innerCommand;
    public int ExecutedCalls => _executedCalls;
    public bool IsCompleted => _executedCalls >= maxCalls;

    public void Execute()
    {
        if (IsCompleted) return;
        _innerCommand.Execute();
        _executedCalls++;
    }
}

public class RoundRobinScheduler : IScheduler
{
    private readonly Queue<ICommand> _tasks = new();

    public bool HasCommand() => _tasks.Count > 0;

    public void Add(ICommand cmd)
    {
        ArgumentNullException.ThrowIfNull(cmd);
        _tasks.Enqueue(cmd);
    }

    public ICommand Select()
    {
        if (_tasks.Count == 0)
            throw new InvalidOperationException("Очередь планировщика пуста.");

        var current = _tasks.Dequeue();
        return new ActionCommand(() =>
        {
            current.Execute();
            if (current is not ILongCommand longCmd || !longCmd.IsCompleted)
            {
                _tasks.Enqueue(current);
            }
        });
    }
}

public class ScheduleCommand(IScheduler scheduler, ICommand command) : ICommand
{
    public void Execute() => scheduler.Add(command);
}

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _queue;
    private readonly IScheduler _scheduler;
    private readonly Thread _thread;
    private Action _behaviour;
    private volatile bool _stop;

    public ServerThread(BlockingCollection<ICommand>? queue = null, IScheduler? scheduler = null)
    {
        _queue = queue ?? new BlockingCollection<ICommand>();
        _scheduler = scheduler ?? new RoundRobinScheduler();
        _behaviour = DefaultBehaviour;
        _thread = new Thread(Run) { IsBackground = true };
    }

    public IScheduler Scheduler => _scheduler;
    public bool IsCurrentThread => Thread.CurrentThread == _thread;

    public void Start() => _thread.Start();
    public void Join() => _thread.Join();
    public bool Join(TimeSpan timeout) => _thread.Join(timeout);

    public void Enqueue(ICommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        _queue.Add(command);
    }

    public void SetBehaviour(Action newBehaviour)
    {
        ArgumentNullException.ThrowIfNull(newBehaviour);
        _behaviour = newBehaviour;
    }

    public void Stop() => _stop = true;

    private void DefaultBehaviour()
    {
        if (_scheduler.HasCommand())
        {
            if (_queue.TryTake(out var incomingCmd) && incomingCmd != null)
            {
                incomingCmd.Execute();
            }

            if (!_stop && _scheduler.HasCommand())
            {
                _scheduler.Select().Execute();
            }
        }
        else
        {
            var incomingCmd = _queue.Take();
            incomingCmd.Execute();
        }
    }

    private void Run()
    {
        while (!_stop)
        {
            _behaviour();
        }
    }
}

public class HardStopCommand(ServerThread server) : ICommand
{
    public void Execute()
    {
        if (!server.IsCurrentThread)
            throw new InvalidOperationException("HardStop может выполняться только в целевом потоке.");
        server.Stop();
    }
}

public static class LongOperationScenario
{

    public static List<TestCommand> RunFiveCommandsThreeTimesWithHardStop()
    {
        var server = new ServerThread();
        var commands = new List<TestCommand>();
        using var allCompletedEvent = new ManualResetEventSlim(false);
        int totalCalls = 0;

        for (int i = 1; i <= 5; i++)
        {
            var testCmd = new TestCommand(i);
            commands.Add(testCmd);


            var trackedCmd = new ActionCommand(() =>
            {
                testCmd.Execute();
                if (Interlocked.Increment(ref totalCalls) == 15)
                {
                    allCompletedEvent.Set();
                }
            });

            var repeatable = new RepeatingCommand(trackedCmd, maxCalls: 3);
            server.Enqueue(new ScheduleCommand(server.Scheduler, repeatable));
        }

        server.Start();

        if (!allCompletedEvent.Wait(TimeSpan.FromSeconds(5)))
            throw new TimeoutException("Не удалось дождаться выполнения 5 команд по 3 раза.");

        server.Enqueue(new HardStopCommand(server));

        if (!server.Join(TimeSpan.FromSeconds(5)))
            throw new TimeoutException("Поток ServerThread не завершился после HardStop.");

        return commands;
    }
}

