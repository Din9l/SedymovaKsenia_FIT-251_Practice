using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace task11;

public interface ICalculator
{
    int Add(int a, int b);
    int Minus(int a, int b);
    int Mul(int a, int b);
    int Div(int a, int b);
}

public static class RuntimeCalculatorCompiler
{
    public const string DefaultSource =
        "public class Calculator { public int Add(int a, int b) => a + b; public int Minus(int a, int b) => a - b; public int Mul(int a, int b) => a * b; public int Div(int a, int b) => a / b; }";

    public static ICalculator CreateFromSource(string rawClassCode)
    {
        var modifiedCode = rawClassCode.Replace(
            "public class Calculator",
            "public class Calculator : task11.ICalculator");

        var syntaxTree = CSharpSyntaxTree.ParseText(modifiedCode);

        var references = AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => !a.IsDynamic && !string.IsNullOrWhiteSpace(a.Location))
            .Select(a => MetadataReference.CreateFromFile(a.Location))
            .ToList();

        var compilation = CSharpCompilation.Create(
            assemblyName: $"DynamicCalc_{Guid.NewGuid():N}",
            syntaxTrees: new[] { syntaxTree },
            references: references,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        using var ms = new MemoryStream();
        var emitResult = compilation.Emit(ms);

        if (!emitResult.Success)
        {
            var errors = string.Join(Environment.NewLine, emitResult.Diagnostics
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Select(d => d.GetMessage()));
            throw new InvalidOperationException($"Ошибка компиляции динамического класса:{Environment.NewLine}{errors}");
        }

        ms.Seek(0, SeekOrigin.Begin);
        var assembly = Assembly.Load(ms.ToArray());
        var calcType = assembly.GetType("Calculator")
            ?? throw new InvalidOperationException("Класс Calculator не найден в сгенерированной сборке.");

        return (ICalculator)(Activator.CreateInstance(calcType)
            ?? throw new InvalidOperationException("Не удалось создать экземпляр Calculator."));
    }
}
