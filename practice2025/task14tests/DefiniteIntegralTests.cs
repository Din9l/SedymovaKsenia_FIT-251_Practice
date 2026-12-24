using System;
using task14;
using Xunit;

namespace task14tests;

public class DefiniteIntegralTests
{
    [Fact]
    public void Solve_LinearSymmetricInterval_ReturnsZero()
    {
        Func<double, double> f = x => x;
        var result = DefiniteIntegral.Solve(-1, 1, f, 1e-4, 2);
        Assert.Equal(0, result, 1e-4);
    }

    [Fact]
    public void Solve_SinSymmetricInterval_ReturnsZero()
    {
        Func<double, double> sin = x => Math.Sin(x);
        var result = DefiniteIntegral.Solve(-1, 1, sin, 1e-5, 8);
        Assert.Equal(0, result, 1e-4);
    }

    [Fact]
    public void Solve_LinearFromZeroToFive_ReturnsExactArea()
    {
        Func<double, double> f = x => x;
        var result = DefiniteIntegral.Solve(0, 5, f, 1e-6, 8);
        Assert.Equal(12.5, result, 1e-5);
    }

    [Fact]
    public void Solve_QuadraticFunction_MatchesAnalyticIntegral()
    {
        Func<double, double> sqr = x => x * x;
        var result = DefiniteIntegral.Solve(0, 3, sqr, 1e-5, 4);
        Assert.Equal(9.0, result, 1e-4);
    }
}
