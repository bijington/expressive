using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;

namespace Expressive.Generators.Tests;

[TestFixture]
public class GeneratorDiagnosticTests
{
    private static readonly MetadataReference[] References =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path) is "System.Private.CoreLib.dll" or "System.Runtime.dll" or "netstandard.dll")
            .Append(typeof(IExpressiveModel).Assembly.Location)
            .Select(path => MetadataReference.CreateFromFile(path)).ToArray();

    private static CSharpCompilation Compile(string source) =>
        CSharpCompilation.Create("Consumer", new[] { CSharpSyntaxTree.ParseText("using Expressive;\n" + source) },
            References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    [TestCase("[ExpressiveModel] partial record A(System.DateTimeOffset? Created);", "EXP002")]
    [TestCase("[ExpressiveModel] class A {}", "EXP001")]
    [TestCase("class Outer { [ExpressiveModel] partial class A {} }", "EXP001")]
    [TestCase("[ExpressiveModel] static partial class A {}", "EXP001")]
    [TestCase("[ExpressiveModel] partial record A(System.DateTimeOffset Created);", "EXP002")]
    [TestCase("[ExpressiveModel] partial record A(int X, [property: ExpressiveName(\"X\")] int Y);", "EXP003")]
    [TestCase("[ExpressiveModel] partial record A([property: ExpressiveName(\"[x]\")] int X);", "EXP004")]
    [TestCase("[ExpressiveModel] partial record A([property: ExpressiveName(\" \")] int X);", "EXP004")]
    [TestCase("[ExpressiveModel] partial class A : IExpressiveModel { public bool TryGetValue(string n, out ExpressiveValue v) { v = default; return false; } }", "EXP005")]
    public void ReportsErrorsAtTheSource(string input, string expected)
    {
        var result = CSharpGeneratorDriver.Create(new ModelGenerator()).RunGenerators(Compile(input)).GetRunResult();
        Assert.That(result.Diagnostics.Select(d => d.Id), Is.EqualTo(new[] { expected }));
        Assert.That(result.Diagnostics.Single().Location.IsInSource, Is.True);
        Assert.That(result.Diagnostics.Single().Severity, Is.EqualTo(DiagnosticSeverity.Error));
    }

    [Test]
    public void IndependentPartialDeclarationsAndEscapedNamesCompile()
    {
        var input = Compile("""
            namespace @namespace
            {
                [ExpressiveModel] partial class @class { public int @event => 1; }
                partial class @class { [ExpressiveName("a\"b")] public string Text => "hello"; }
                [ExpressiveModel] partial record @class<T>(int X, decimal? Amount);
            }
            """);
        var driver = CSharpGeneratorDriver.Create(new ModelGenerator())
            .RunGeneratorsAndUpdateCompilation(input, out var output, out var diagnostics);
        Assert.That(diagnostics, Is.Empty);
        Assert.That(output.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error), Is.Empty);
        Assert.That(driver.GetRunResult().GeneratedTrees.Length, Is.EqualTo(3));
    }
}
