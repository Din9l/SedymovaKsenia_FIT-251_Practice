using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace task18;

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

public interface IExceptionHandler
{
    void Handle(ICommand command, Exception exception);
}

public class DefaultExceptionHandler : IExceptionHandler
{
    public void Handle(ICommand command, Exception exception) { }
}

public class ActionCommand : ICommand
{
    private readonly Action _action;
    public ActionCommand(Action action) => _action = action ?? throw new ArgumentNullException(nameof(action));
    public void Execute() => _action();
}


public class SteppedLongCommand : ILongCommand
{
    private readonly int _totalSteps;
    private readonly Action<int>? _onStep;
    private int _currentStep;

    public SteppedLongCommand(int totalSteps, Action<int>? onStep = null)
    {
        if (totalSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalSteps), "Количество шагов должно быть больше нуля.");

        _totalSteps = totalSteps;
        _onStep = onStep;
    }

    public int CurrentStep => _currentStep;
    public bool IsCompleted => _currentStep >= _totalSteps;

    public void Execute()
    {
        if (IsCompleted) return;
        _currentStep++;
        _onStep?.Invoke(_currentStep);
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
            if (current is ILongCommand longCmd && !longCmd.IsCompleted)
            {
                _tasks.Enqueue(longCmd);
            }
        });
    }
}


public class ScheduleLongCommand : ICommand
{
    private readonly IScheduler _scheduler;
    private readonly ILongCommand _longCommand;

    public ScheduleLongCommand(IScheduler scheduler, ILongCommand longCommand)
    {
        _scheduler = scheduler ?? throw new ArgumentNullException(nameof(scheduler));
        _longCommand = longCommand ?? throw new ArgumentNullException(nameof(longCommand));
    }

    public void Execute() => _scheduler.Add(_longCommand);
}

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _queue;
    private readonly IScheduler _scheduler;
    private readonly IExceptionHandler _exceptionHandler;
    private readonly Thread _thread;
    private Action _behaviour;
    private volatile bool _stop;

    public ServerThread(
        BlockingCollection<ICommand>? queue = null,
        IScheduler? scheduler = null,
        IExceptionHandler? exceptionHandler = null)
    {
        _queue = queue ?? new BlockingCollection<ICommand>();
        _scheduler = scheduler ?? new RoundRobinScheduler();
        _exceptionHandler = exceptionHandler ?? new DefaultExceptionHandler();
        _behaviour = DefaultBehaviour;
        _thread = new Thread(Run) { IsBackground = true };
    }

    public IScheduler Scheduler => _scheduler;
    public bool IsCurrentThread => Thread.CurrentThread == _thread;
    public int QueueCount => _queue.Count;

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

    internal void ExecuteSafe(ICommand command)
    {
        try
        {
            command.Execute();
        }
        catch (Exception ex)
        {
            _exceptionHandler.Handle(command, ex);
        }
    }

    internal bool TryTakeFromQueue(out ICommand? cmd) => _queue.TryTake(out cmd);

    private void DefaultBehaviour()
    {
        if (_scheduler.HasCommand())
        {
           
            if (_queue.TryTake(out var incomingCmd) && incomingCmd != null)
            {
                ExecuteSafe(incomingCmd);
            }

            if (!_stop && _scheduler.HasCommand())
            {
                var scheduledStep = _scheduler.Select();
                ExecuteSafe(scheduledStep);
            }
        }
        else
        {
            
            var incomingCmd = _queue.Take();
            ExecuteSafe(incomingCmd);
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

public class HardStopCommand : ICommand
{
    private readonly ServerThread _server;
    public HardStopCommand(ServerThread server) => _server = server ?? throw new ArgumentNullException(nameof(server));

    public void Execute()
    {
        if (!_server.IsCurrentThread)
            throw new InvalidOperationException("HardStop может выполняться только в целевом потоке.");
        _server.Stop();
    }
}

public class SoftStopCommand : ICommand
{
    private readonly ServerThread _server;
    public SoftStopCommand(ServerThread server) => _server = server ?? throw new ArgumentNullException(nameof(server));

    public void Execute()
    {
        if (!_server.IsCurrentThread)
            throw new InvalidOperationException("SoftStop может выполняться только в целевом потоке.");

        _server.SetBehaviour(() =>
        {
            if (_server.TryTakeFromQueue(out var nextCmd) && nextCmd != null)
            {
                _server.ExecuteSafe(nextCmd);
            }
            else if (_server.Scheduler.HasCommand())
            {
                _server.ExecuteSafe(_server.Scheduler.Select());
            }
            else
            {
                _server.Stop();
            }
        });
    }
}
