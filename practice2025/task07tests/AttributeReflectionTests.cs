using System;
using System.IO;
using System.Reflection;
using task07;
using Xunit;

namespace task07tests;

public class AttributeReflectionTests
{
    [Fact]
    public void CheckClassDisplayName()
    {
        var attr = typeof(SampleClass).GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attr);
        Assert.Equal("Пример класса", attr.DisplayName);
    }

    [Fact]
    public void CheckMethodDisplayName()
    {
        var attr = typeof(SampleClass).GetMethod("TestMethod")?.GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attr);
        Assert.Equal("Тестовый метод", attr.DisplayName);
    }

    [Fact]
    public void CheckPropertyDisplayName()
    {
        var attr = typeof(SampleClass).GetProperty("Number")?.GetCustomAttribute<DisplayNameAttribute>();
        Assert.NotNull(attr);
        Assert.Equal("Числовое свойство", attr.DisplayName);
    }

    [Fact]
    public void CheckClassVersion()
    {
        var attr = typeof(SampleClass).GetCustomAttribute<VersionAttribute>();
        Assert.NotNull(attr);
        Assert.Equal(1, attr.Major);
        Assert.Equal(0, attr.Minor);
    }

    [Fact]
    public void PrintTypeInfo_WritesMetadata()
    {
        using var sw = new StringWriter();
        Console.SetOut(sw);
        ReflectionHelper.PrintTypeInfo(typeof(SampleClass));
        var output = sw.ToString();
        Assert.Contains("1.0", output);
    }
}
