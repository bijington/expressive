using NUnit.Framework;
using System.Linq;

namespace Expressive.Editor.Tests;

public partial class LanguageTests
{
    private readonly FormulaLanguage language = new(new Context(ExpressiveOptions.None), new[] { "Price", "Quantity" });

    [TestCase("If([Pri", 3, TokenKind.Variable)]
    [TestCase("1 + 'abc", 4, TokenKind.Literal)]
    [TestCase("1e-", 0, TokenKind.Number)]
    [TestCase("#2025", 0, TokenKind.Literal)]
    public void PreservesPartialTokens(string input, int start, TokenKind kind)
    {
        Assert.AreEqual(new Fragment(start, input.Length - start, kind, false), this.language.Scan(input).Last());
    }

    [Test]
    public void HandlesEscapesAndCompoundOperators()
    {
        var parts = this.language.Scan("If([Price] >= 1.5e-2, 'it\\'s (ok)', null)");
        CollectionAssert.AreEqual(new[] { TokenKind.Function, TokenKind.Punctuation, TokenKind.Variable,
            TokenKind.Operator, TokenKind.Number, TokenKind.Punctuation, TokenKind.Literal,
            TokenKind.Punctuation, TokenKind.Literal, TokenKind.Punctuation }, parts.Select(p => p.Kind));
    }

    [Test]
    public void SnapshotsRegistrationsWithoutCallingThem()
    {
        var context = new Context(ExpressiveOptions.None);
        context.RegisterTypedFunction("Custom", args => throw new System.Exception());
        var custom = new FormulaLanguage(context, new string[0]);
        Assert.AreEqual(TokenKind.Function, custom.Scan("Custom(")[0].Kind);
    }
}
