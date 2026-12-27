using NUnit.Framework;
using System.Linq;

namespace Expressive.Editor.Tests;

public partial class LanguageTests
{
    [TestCase("If([Pri", 3, "Finish")]
    [TestCase("[price]", 0, "Unknown variable")]
    [TestCase("1 + (2", 4, "Missing closing")]
    [TestCase("1)", 1, "Unexpected")]
    [TestCase("If(true, Round(1), 0)", 9, "Round expects")]
    [TestCase("If(true,,2)", 8, "Missing argument")]
    [TestCase("1 +", 2, "next operand")]
    public void IdentifiesOffendingSpan(string formula, int index, string message)
    {
        var issues = this.language.Assist(formula, formula.Length).Issues;
        Assert.IsTrue(issues.Any(issue => issue.Start == index && issue.Message.Contains(message)));
    }

    [Test]
    public void IgnoresDelimitersInQuotedStrings()
    {
        Assert.IsEmpty(this.language.Assist("If(true, '),(', Round([Price], 2))", 0).Issues);
    }
}
