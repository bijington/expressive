using NUnit.Framework;
using System.Linq;

namespace Expressive.Editor.Tests;

public partial class LanguageTests
{
    [Test]
    public void EscapedVariableCompletionMatchesDiagnostics()
    {
        var editor = new FormulaLanguage(new Context(ExpressiveOptions.None), [@"[a]\b"]);
        var item = editor.Assist("[", 1).Suggestions.Single();
        Assert.AreEqual(@"[\[a\]\\b]", item.Insert);
        Assert.IsEmpty(editor.Assist(item.Insert, item.Insert.Length).Issues);
    }

    [TestCase("If([Pri", 7, "[Price]", "If([Price]", 10)]
    [TestCase("[Prce] + 1", 3, "[Price]", "[Price] + 1", 7)]
    [TestCase("ro", 2, "Round()", "Round()", 6)]
    [TestCase("Ro(1,2)", 2, "Round()", "Round(1,2)", 6)]
    public void ReplacesOnlyTheActiveToken(string text, int caret, string label, string expected, int next)
    {
        var item = this.language.Assist(text, caret).Suggestions.Single(s => s.Label == label);
        Assert.AreEqual(expected, text[..item.Start] + item.Insert + text[item.End..]);
        Assert.AreEqual(next, item.Caret);
    }

    [Test]
    public void PreservesParentSignatureAfterNestedCall()
    {
        const string text = "If(Contains('a,b', ','), ";
        Assert.AreEqual("If(condition, whenTrue, whenFalse) · whenTrue", this.language.Assist(text, text.Length).Signature);
        Assert.IsEmpty(this.language.Assist("'Ro", 3).Suggestions);
        Assert.IsTrue(this.language.Assist("1 + ", 4).Suggestions.Any(s => s.Label == "[Price]"));
        Assert.IsTrue(this.language.Assist("1 ", 2).Suggestions.Any(s => s.Label == "+"));
    }
}
