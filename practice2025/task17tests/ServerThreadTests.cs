using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using task17;
using Xunit;

namespace task17tests;

public class ServerThreadTests
{
    [Fact]
    public void HardStop_StopsImmediately_IgnoringRemainingCommands()
    {
        var queue = new BlockingCollection<ICommand>();
        var server = new ServerThread(queue);
        var executed = new List<int>();
        using var gate = new ManualResetEventSlim(false);

        // Первая команда ждёт сигнала, пока мы наполним очередь остальными командами
        server.Enqueue(new ActionCommand(() =>
        {
            executed.Add(1);
            gate.Wait(TimeSpan.FromSeconds(5));
        }));
        server.Enqueue(new HardStopCommand(server));
        server.Enqueue(new ActionCommand(() => executed.Add(2)));
        server.Enqueue(new ActionCommand(() => executed.Add(3)));

        server.Start();
        gate.Set();

        Assert.True(server.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal(new[] { 1 }, executed);
        Assert.Equal(2, server.QueueCount);
    }

    [Fact]
    public void SoftStop_ProcessesAllRemainingCommands_BeforeStopping()
    {
        var queue = new BlockingCollection<ICommand>();
        var server = new ServerThread(queue);
        var executed = new List<int>();
        using var gate = new ManualResetEventSlim(false);

        server.Enqueue(new ActionCommand(() =>
        {
            executed.Add(1);
            gate.Wait(TimeSpan.FromSeconds(5));
        }));
        server.Enqueue(new SoftStopCommand(server));
        server.Enqueue(new ActionCommand(() => executed.Add(2)));
        server.Enqueue(new ActionCommand(() => executed.Add(3)));

        server.Start();
        gate.Set();

        Assert.True(server.Join(TimeSpan.FromSeconds(5)));
        Assert.Equal(new[] { 1, 2, 3 }, executed);
        Assert.Equal(0, server.QueueCount);
    }

    [Fact]
    public void HardStop_ExecutedFromAnotherThread_ThrowsInvalidOperationException()
    {
        var server = new ServerThread();
        var hardStop = new HardStopCommand(server);

        Assert.Throws<InvalidOperationException>(() => hardStop.Execute());
    }

    [Fact]
    public void SoftStop_ExecutedFromAnotherThread_ThrowsInvalidOperationException()
    {
        var server = new ServerThread();
        var softStop = new SoftStopCommand(server);

        Assert.Throws<InvalidOperationException>(() => softStop.Execute());
    }

    [Fact]
    public void CommandThrowingException_IsHandledAndThreadContinues()
    {
        var handledErrors = new List<Exception>();
        var handler = new RecordingExceptionHandler(handledErrors);
        var server = new ServerThread(exceptionHandler: handler);
        var executedAfterError = false;

        server.Enqueue(new ActionCommand(() => throw new InvalidOperationException("Тестовый сбой")));
        server.Enqueue(new ActionCommand(() => executedAfterError = true));
        server.Enqueue(new SoftStopCommand(server));

        server.Start();
        Assert.True(server.Join(TimeSpan.FromSeconds(5)));

        Assert.Single(handledErrors);
        Assert.True(executedAfterError);
    }

    private sealed class RecordingExceptionHandler : IExceptionHandler
    {
        private readonly List<Exception> _errors;
        public RecordingExceptionHandler(List<Exception> errors) => _errors = errors;
        public void Handle(ICommand command, Exception exception) => _errors.Add(exception);
    }
}
