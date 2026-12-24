using System;
using task11;
using Xunit;

namespace task11tests;

public class CalculatorGeneratorTests
{
    [Fact]
    public void CreateFromSource_CompilesAndExecutesAllOperations()
    {
        ICalculator calc = RuntimeCalculatorCompiler.CreateFromSource(RuntimeCalculatorCompiler.DefaultSource);

        Assert.Equal(15, calc.Add(10, 5));
        Assert.Equal(5, calc.Minus(10, 5));
        Assert.Equal(50, calc.Mul(10, 5));
        Assert.Equal(2, calc.Div(10, 5));
    }

    [Fact]
    public void Div_ByZero_ThrowsDivideByZeroException()
    {
        ICalculator calc = RuntimeCalculatorCompiler.CreateFromSource(RuntimeCalculatorCompiler.DefaultSource);

        Assert.Throws<DivideByZeroException>(() => calc.Div(10, 0));
    }
}
