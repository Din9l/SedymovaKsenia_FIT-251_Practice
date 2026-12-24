using System;
using System.Collections.Concurrent;
using System.Threading;

namespace task17;

public interface ICommand
{
    void Execute();
}

public interface IExceptionHandler
{
    void Handle(ICommand command, Exception exception);
}

public class DefaultExceptionHandler : IExceptionHandler
{
    public void Handle(ICommand command, Exception exception)
    {
        // По умолчанию исключение перехватывается, чтобы поток продолжал работу
    }
}

public class ActionCommand : ICommand
{
    private readonly Action _action;
    public ActionCommand(Action action) => _action = action ?? throw new ArgumentNullException(nameof(action));
    public void Execute() => _action();
}

public class ServerThread
{
    private readonly BlockingCollection<ICommand> _queue;
    private readonly IExceptionHandler _exceptionHandler;
    private readonly Thread _thread;
    private Action _behaviour;
    private volatile bool _stop;

    public ServerThread(BlockingCollection<ICommand>? queue = null, IExceptionHandler? exceptionHandler = null)
    {
        _queue = queue ?? new BlockingCollection<ICommand>();
        _exceptionHandler = exceptionHandler ?? new DefaultExceptionHandler();
        _behaviour = DefaultBehaviour;
        _thread = new Thread(Run) { IsBackground = true };
    }

    public bool IsCurrentThread => Thread.CurrentThread == _thread;
    public bool IsAlive => _thread.IsAlive;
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

    internal void ExecuteNextWithExceptionHandling(ICommand command)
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

    internal bool TryTakeCommand(out ICommand? command) => _queue.TryTake(out command);

    private void DefaultBehaviour()
    {
        var command = _queue.Take();
        ExecuteNextWithExceptionHandling(command);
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
    private readonly ServerThread _serverThread;

    public HardStopCommand(ServerThread serverThread) =>
        _serverThread = serverThread ?? throw new ArgumentNullException(nameof(serverThread));

    public void Execute()
    {
        if (!_serverThread.IsCurrentThread)
        {
            throw new InvalidOperationException("Команда HardStop может выполняться только внутри целевого потока ServerThread.");
        }

        _serverThread.Stop();
    }
}

public class SoftStopCommand : ICommand
{
    private readonly ServerThread _serverThread;

    public SoftStopCommand(ServerThread serverThread) =>
        _serverThread = serverThread ?? throw new ArgumentNullException(nameof(serverThread));

    public void Execute()
    {
        if (!_serverThread.IsCurrentThread)
        {
            throw new InvalidOperationException("Команда SoftStop может выполняться только внутри целевого потока ServerThread.");
        }

        _serverThread.SetBehaviour(() =>
        {
            if (_serverThread.TryTakeCommand(out var nextCommand) && nextCommand != null)
            {
                _serverThread.ExecuteNextWithExceptionHandling(nextCommand);
            }
            else
            {
                _serverThread.Stop();
            }
        });
    }
}
