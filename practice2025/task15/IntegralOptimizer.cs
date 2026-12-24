using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using ScottPlot;

namespace task15;

public record ThreadBenchmarkPoint(int ThreadsCount, double AverageTimeMs);

public record OptimizationReportData(
    double OptimalStep,
    int OptimalThreads,
    double BestMultithreadedMs,
    double SingleThreadedMs,
    double SpeedupPercent,
    List<ThreadBenchmarkPoint> BenchmarkPoints);

public static class DefiniteIntegral
{
    public static double Solve(double a, double b, Func<double, double> function, double step, int threadsNumber)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (threadsNumber <= 0) throw new ArgumentOutOfRangeException(nameof(threadsNumber));
        if (a == b) return 0.0;

        double sign = 1.0;
        if (a > b)
        {
            (a, b) = (b, a);
            sign = -1.0;
        }

        double totalSum = 0.0;
        double segmentLength = (b - a) / threadsNumber;
        using var barrier = new Barrier(threadsNumber + 1);

        for (int i = 0; i < threadsNumber; i++)
        {
            double localA = a + i * segmentLength;
            double localB = (i == threadsNumber - 1) ? b : localA + segmentLength;

            var thread = new Thread(() =>
            {
                try
                {
                    double partial = IntegrateSegment(localA, localB, function, step);
                    AddAtomic(ref totalSum, partial);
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

    public static double SolveSingleThread(double a, double b, Func<double, double> function, double step)
    {
        ArgumentNullException.ThrowIfNull(function);
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        if (a == b) return 0.0;

        double sign = 1.0;
        if (a > b)
        {
            (a, b) = (b, a);
            sign = -1.0;
        }

        return sign * IntegrateSegment(a, b, function, step);
    }

    private static double IntegrateSegment(double start, double end, Func<double, double> f, double maxStep)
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

public static class IntegralExperimentRunner
{
    public static double FindOptimalStep(double a, double b, Func<double, double> f, double requiredAccuracy = 1e-4)
    {
        double[] candidateSteps = { 1e-1, 1e-2, 1e-3, 1e-4, 1e-5, 1e-6 };

        foreach (var step in candidateSteps)
        {
            double approx = DefiniteIntegral.SolveSingleThread(a, b, f, step);
            if (step <= requiredAccuracy && Math.Abs(approx - 0.0) <= requiredAccuracy)
            {
                return step;
            }
        }

        return 1e-4;
    }

    public static OptimizationReportData RunFullAnalysis(
        string outputDirectory,
        int maxThreads = 12,
        int runsPerPoint = 5)
    {
        Directory.CreateDirectory(outputDirectory);

        const double a = -100.0;
        const double b = 100.0;
        Func<double, double> sinFunc = Math.Sin;

        double optimalStep = FindOptimalStep(a, b, sinFunc, 1e-4);

        DefiniteIntegral.SolveSingleThread(a, b, sinFunc, optimalStep);
        DefiniteIntegral.Solve(a, b, sinFunc, optimalStep, 2);

        var points = new List<ThreadBenchmarkPoint>();
        for (int threads = 1; threads <= maxThreads; threads++)
        {
            double totalMs = 0;
            for (int run = 0; run < runsPerPoint; run++)
            {
                var sw = Stopwatch.StartNew();
                DefiniteIntegral.Solve(a, b, sinFunc, optimalStep, threads);
                sw.Stop();
                totalMs += sw.Elapsed.TotalMilliseconds;
            }
            points.Add(new ThreadBenchmarkPoint(threads, totalMs / runsPerPoint));
        }

        var bestPoint = points.OrderBy(p => p.AverageTimeMs).First();

        double singleTotalMs = 0;
        for (int run = 0; run < runsPerPoint; run++)
        {
            var sw = Stopwatch.StartNew();
            DefiniteIntegral.SolveSingleThread(a, b, sinFunc, optimalStep);
            sw.Stop();
            singleTotalMs += sw.Elapsed.TotalMilliseconds;
        }
        double singleAvgMs = singleTotalMs / runsPerPoint;

        double speedupPercent = ((singleAvgMs - bestPoint.AverageTimeMs) / singleAvgMs) * 100.0;

        var reportData = new OptimizationReportData(
            optimalStep,
            bestPoint.ThreadsCount,
            bestPoint.AverageTimeMs,
            singleAvgMs,
            speedupPercent,
            points);

        SaveScottPlotChart(Path.Combine(outputDirectory, "integral_threads_chart.png"), reportData);
        SaveTextReport(Path.Combine(outputDirectory, "optimization_report.txt"), reportData);

        return reportData;
    }

    private static void SaveScottPlotChart(string filePath, OptimizationReportData data)
    {
        var plt = new Plot();

        double[] xsTime = data.BenchmarkPoints.Select(p => p.AverageTimeMs).ToArray();
        double[] ysThreads = data.BenchmarkPoints.Select(p => (double)p.ThreadsCount).ToArray();

        var scatter = plt.Add.Scatter(xsTime, ysThreads);
        scatter.LineWidth = 2;
        scatter.MarkerSize = 8;

        var bestMarker = plt.Add.Marker(data.BestMultithreadedMs, data.OptimalThreads);
        bestMarker.Size = 14;
        bestMarker.Color = Colors.Red;

        plt.Title($"Интеграл sin(x) на [-100, 100], шаг = {data.OptimalStep.ToString("E0", CultureInfo.InvariantCulture)}");
        plt.XLabel("Среднее время выполнения Solve (мс)");
        plt.YLabel("Количество потоков");

        plt.SavePng(filePath, 900, 600);
    }

    private static void SaveTextReport(string filePath, OptimizationReportData data)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== Отчёт об определении оптимальных параметров вычисления интеграла sin(x) на [-100, 100] ===");
        sb.AppendLine($"1. Оптимальный размер шага (обеспечивающий точность 1e-4): {data.OptimalStep.ToString("E0", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"2. Оптимальное количество потоков: {data.OptimalThreads}");
        sb.AppendLine($"3. Среднее время работы оптимальной многопоточной версии (Solve): {data.BestMultithreadedMs:F3} мс");
        sb.AppendLine($"4. Среднее время работы однопоточной версии (без потоков): {data.SingleThreadedMs:F3} мс");
        sb.AppendLine($"5. Выигрыш по времени (разница в процентах): {data.SpeedupPercent:F2}%");
        sb.AppendLine();
        sb.AppendLine("Детальная таблица замеров (усреднено по нескольким запускам):");
        foreach (var p in data.BenchmarkPoints)
        {
            sb.AppendLine($"  Потоков: {p.ThreadsCount,2} | Среднее время: {p.AverageTimeMs:F3} мс");
        }

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }
}
