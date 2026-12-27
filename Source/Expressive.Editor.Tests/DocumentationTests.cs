using Expressive.Operators;
using NUnit.Framework;
using System.Linq;

namespace Expressive.Editor.Tests;

public partial class LanguageTests
{
    [Test]
    public void DocumentsAllRegisteredLabelsAndAliases()
    {
        var context = new Context(ExpressiveOptions.None);
        var labels = context.RegisteredFunctions.Select(f => f.Name + "()")
            .Concat(context.RegisteredOperators.SelectMany(op => op.Tags));
        CollectionAssert.AreEquivalent(labels.Distinct(), this.language.Help.Keys);
        Assert.AreSame(this.language.Help["×"], this.language.Help["*"]);
        StringAssert.Contains("XOR", this.language.Help["^"].Summary);
        var suggestion = this.language.Assist("Po", 2).Suggestions.Single(s => s.Label == "Pow()");
        var guide = this.language.Help[suggestion.Label];
        Assert.AreEqual("Pow(base, exponent)", guide.Syntax);
        StringAssert.Contains("Double", guide.Returns);
    }

    [TestCase("Pow(2, ", "Pow(base, exponent) · exponent", "power")]
    [TestCase("In(1, 2, 3, ", "In(value, candidate, ...) · candidate", "repeatable")]
    [TestCase("Date('abc', ", "Date(value, [format]) · format", "optional")]
    [TestCase("PI(", "PI()", "ratio")]
    [TestCase("Pow(Round(1, 0), ", "Pow(base, exponent) · exponent", "Number")]
    public void ShowsActiveArgument(string text, string expected, string detail)
    {
        var view = this.language.Assist(text, text.Length);
        Assert.AreEqual(expected, view.Signature);
        StringAssert.Contains(detail, view.ParameterHelp);
    }

    [TestCase("Date('2025-01-01')", true)]
    [TestCase("IndexOf('abc', 'a', 0)", true)]
    [TestCase("In(1,2,3,4)", true)]
    [TestCase("PI()", true)]
    [TestCase("PI(1)", false)]
    [TestCase("Pow(1)", false)]
    [TestCase("Sum()", false)]
    [TestCase("In(1)", false)]
    [TestCase("IndexOf('abc')", false)]
    public void ChecksDocumentedArity(string text, bool valid)
    {
        Assert.AreEqual(valid, this.language.Assist(text, text.Length).Issues.Count == 0);
    }

    [Test]
    public void ReplacedBuiltInsCanUseCustomArity()
    {
        var context = new Context(ExpressiveOptions.None);
        context.RegisterTypedFunction("Pow", args => throw new System.Exception(), force: true);
        var editor = new FormulaLanguage(context, [], ["Pow"]);
        Assert.IsFalse(editor.Help.ContainsKey("Pow()"));
        Assert.AreEqual("Pow · argument 1", editor.Assist("Pow(", 4).Signature);
        Assert.IsEmpty(editor.Assist("Pow(1)", 0).Issues);
        Assert.IsTrue(editor.Help.ContainsKey("Round()"));
    }

    [Test]
    public void UnknownExtensionsKeepGenericAssistance()
    {
        var context = new Context(ExpressiveOptions.None);
        context.RegisterTypedFunction("Custom", args => throw new System.Exception());
        context.RegisterTypedOperator("**", OperatorPrecedence.Multiply, args => throw new System.Exception());
        var editor = new FormulaLanguage(context, []);
        Assert.IsFalse(editor.Help.ContainsKey("**"));
        Assert.IsFalse(editor.Help.ContainsKey("Custom()"));
        Assert.AreEqual("Custom · argument 2", editor.Assist("Custom(1,", 9).Signature);
        Assert.IsEmpty(editor.Assist("Custom(1,2,3)", 0).Issues);
    }
}
