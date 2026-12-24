using System;
using System.Threading;

namespace task14;

public class DefiniteIntegral
{
    public static double Solve(double a, double b, Func<double, double> function, double step, int threadsnumber)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (step <= 0)
            throw new ArgumentOutOfRangeException(nameof(step), "Шаг разбиения должен быть больше нуля.");
        if (threadsnumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(threadsnumber), "Количество потоков должно быть больше нуля.");

        if (a == b)
            return 0.0;

        double sign = 1.0;
        if (a > b)
        {
            (a, b) = (b, a);
            sign = -1.0;
        }

        double totalSum = 0.0;
        double segmentLength = (b - a) / threadsnumber;
        using var barrier = new Barrier(threadsnumber + 1);

        for (int i = 0; i < threadsnumber; i++)
        {
            double localA = a + i * segmentLength;
            double localB = (i == threadsnumber - 1) ? b : localA + segmentLength;

            var thread = new Thread(() =>
            {
                try
                {
                    double partialSum = IntegrateTrapezoidal(localA, localB, function, step);
                    AddAtomic(ref totalSum, partialSum);
                }
                finally
                {
                    barrier.SignalAndWait();
                }
            });

            thread.Start();
        }

        barrier.SignalAndWait();
        return sign * totalSum;
    }

    private static double IntegrateTrapezoidal(double start, double end, Func<double, double> f, double maxStep)
    {
        long stepsCount = Math.Max(1L, (long)Math.Ceiling((end - start) / maxStep));
        double h = (end - start) / stepsCount;

        double sum = 0.5 * (f(start) + f(end));
        for (long k = 1; k < stepsCount; k++)
        {
            sum += f(start + k * h);
        }

        return sum * h;
    }

    private static void AddAtomic(ref double target, double value)
    {
        double initialValue, computedValue;
        do
        {
            initialValue = Volatile.Read(ref target);
            computedValue = initialValue + value;
        }
        while (Interlocked.CompareExchange(ref target, computedValue, initialValue) != initialValue);
    }
}
