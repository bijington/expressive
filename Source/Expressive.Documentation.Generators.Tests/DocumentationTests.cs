using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using NUnit.Framework;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;

namespace Expressive.Documentation.Generators.Tests;

public sealed class DocumentationTests
{
    [Test]
    public void EveryRegisteredFunctionHasExactlyOneGuide()
    {
        var context = new Context(ExpressiveOptions.None);
        var names = context.RegisteredFunctions.Select(f => f.Name + "Function");
        var guides = BuiltInDocumentation.Entries.Where(e => e.Implementation.EndsWith("Function", System.StringComparison.Ordinal));
        CollectionAssert.AreEquivalent(names, guides.Select(e => e.Implementation));
    }

    [Test]
    public void ReadsRealFunctionComments()
    {
        var round = BuiltInDocumentation.Entries.Single(d => d.Implementation == "RoundFunction");
        Assert.AreEqual("Round(number, digits)", round.Syntax);
        Assert.AreEqual("Integer", round.Arguments[1].Type);
        Assert.AreEqual("digits", round.Arguments[1].Name);
        Assert.IsTrue(round.Remarks.Contains("even"));
        CollectionAssert.Contains(round.SeeAlso, "FloorFunction");
        CollectionAssert.AreEqual(new[] { 2d, 3.14 }, round.Examples.Select(e => new Expression(e.Formula).Evaluate<double>()));
    }

    [Test]
    public void EveryRegisteredOperatorHasExactlyOneGuide()
    {
        var context = new Context(ExpressiveOptions.None);
        var names = context.RegisteredOperators.Select(op => op.GetType().Name);
        var guides = BuiltInDocumentation.Entries.Where(e => e.Implementation.EndsWith("Operator", System.StringComparison.Ordinal));
        CollectionAssert.AreEquivalent(names, guides.Select(e => e.Implementation));
    }

    [TestCase("ParenthesisOpenOperator", "(", 0)]
    [TestCase("ParenthesisCloseOperator", ")", 0)]
    [TestCase("NotOperator", "! value", 1)]
    [TestCase("AndOperator", "left && right", 2)]
    [TestCase("LeftShiftOperator", "left << right", 2)]
    [TestCase("LessThanOrEqualOperator", "left <= right", 2)]
    public void ReadsOperatorSyntaxAndEscapedSymbols(string implementation, string syntax, int count)
    {
        var guide = BuiltInDocumentation.Entries.Single(e => e.Implementation == implementation);
        Assert.AreEqual(syntax, guide.Syntax);
        Assert.AreEqual(count, guide.Arguments.Length);
    }

    [Test]
    public void ReadsRealOperatorComments()
    {
        var multiply = BuiltInDocumentation.Entries.Single(d => d.Implementation == "MultiplyOperator");
        Assert.AreEqual("left * right", multiply.Syntax);
        CollectionAssert.AreEqual(new[] { "left", "right" }, multiply.Arguments.Select(a => a.Name));
        CollectionAssert.AreEqual(new[] { 42, 42, 14 }, multiply.Examples.Select(e => new Expression(e.Formula).Evaluate<int>()));
    }

    [TestCase("Double", "128")]
    [TestCase("Int32", "256")]
    public void RejectsUnexpectedResultOrType(string type, string value)
    {
        var example = new Example("Pow(2, 8)", type, value);
        var error = Assert.Throws<System.IO.InvalidDataException>(() => ExampleVerifier.Verify(example, 256d));
        StringAssert.Contains("Pow(2, 8)", error!.Message);
        StringAssert.Contains("got 256 (Double)", error.Message);
    }

    [Test]
    public void AllowsOnlySmallFloatingPointRoundingDifferences()
    {
        var example = new Example("Sin(PI() / 4)", "Double", "0.7071067811865475");
        var nearby = System.Math.BitIncrement(System.Math.BitIncrement(0.7071067811865475));
        ExampleVerifier.Verify(example, nearby);
        Assert.Throws<System.IO.InvalidDataException>(() => ExampleVerifier.Verify(example, System.Math.BitIncrement(nearby)));
    }

    private const string Sample = """
        /// <summary>Compare &lt; &amp; "quoted" text.</summary>
        /// <syntax>Demo(a, [b])</syntax>
        /// <argument name="a" type="String">First</argument>
        /// <argument name="b" type="String" optional="true">Second</argument>
        /// <returns>Text</returns>
        /// <example><code>Demo("x")</code><expected type="String">"x"</expected></example>
        internal class DemoFunction {}
        """;

    [Test]
    public void EscapesCodeAndUnderstandsOptionalArguments()
    {
        var result = Run(Sample);
        Assert.IsEmpty(result.Diagnostics);
        var source = result.GeneratedTrees.Single().ToString();
        StringAssert.Contains("Compare < & \\\"quoted\\\" text.", source);
        StringAssert.Contains("\"Second\", true, false", source);
    }

    [Test]
    public void SupportsRepeatedArguments()
    {
        var result = Run(Sample.Replace("[b]", "b, ...").Replace("optional", "repeatable"));
        Assert.IsEmpty(result.Diagnostics);
        StringAssert.Contains("\"Second\", false, true", result.GeneratedTrees.Single().ToString());
    }

    [TestCase("<expected type=\"String\">\"x\"</expected>", "")]
    [TestCase("<expected type=\"String\">", "<expected>")]
    [TestCase("</example>", "<expected type=\"Double\">2</expected></example>")]
    [TestCase("\"x\"</expected>", "</expected>")]
    [TestCase("name=\"a\"", "name=\"1a\"")]
    [TestCase("name=\"a\"", "name=\"a\" repeatable=\"true\"")]
    [TestCase("First", "")]
    [TestCase("name=\"b\"", "name=\"a\"")]
    [TestCase("Demo(a, [b])", "Demo(a)")]
    [TestCase("</summary>", "")]
    [TestCase("type=\"String\"", "")]
    [TestCase("Demo(\"x\")", "")]
    [TestCase("optional=\"true\"", "optional=\"unknown\"")]
    public void RejectsInvalidMetadataAtItsSource(string before, string after)
    {
        var diagnostic = Run(Sample.Replace(before, after)).Diagnostics.Single();
        Assert.AreEqual("EXPDOC001", diagnostic.Id);
        Assert.AreEqual("Input.cs", diagnostic.Location.GetLineSpan().Path);
    }

    [Test]
    public void RejectsOptionalOperatorOperands()
    {
        var input = Sample.Replace("DemoFunction", "DemoOperator").Replace("Demo(a, [b])", "a + b");
        Assert.AreEqual("EXPDOC001", Run(input).Diagnostics.Single().Id);
    }

    [TestCase("a &amp; missing")]
    [TestCase("a + b + c")]
    public void RejectsUndocumentedOperatorOperands(string syntax)
    {
        var source = Sample.Replace("DemoFunction", "DemoOperator")
            .Replace("Demo(a, [b])", syntax)
            .Replace(" optional=\"true\"", "");
        Assert.AreEqual("EXPDOC001", Run(source).Diagnostics.Single().Id);
    }

    [Test]
    public void RejectsDuplicateEntries()
    {
        Assert.AreEqual("EXPDOC002", Run(Sample + "\n" + Sample).Diagnostics.Single().Id);
    }

    [Test]
    public void LeavesUnmigratedClassesAlone()
    {
        var result = Run("/// <summary>Existing docs</summary>\nclass OtherFunction {}");
        Assert.IsEmpty(result.Diagnostics);
        StringAssert.DoesNotContain("OtherFunction", result.GeneratedTrees.Single().ToString());
    }

    private static GeneratorDriverRunResult Run(string input)
    {
        var driver = CSharpGeneratorDriver.Create(
            new[] { new DocumentationGenerator().AsSourceGenerator() },
            additionalTexts: ImmutableArray.Create<AdditionalText>(new Input(input)));
        return driver.RunGenerators(CSharpCompilation.Create("Tests")).GetRunResult();
    }

    private sealed class Input : AdditionalText
    {
        private readonly string source;
        internal Input(string source) => this.source = source;
        public override string Path => "Input.cs";
        public override SourceText GetText(CancellationToken cancellationToken = default) => SourceText.From(this.source);
    }
}
