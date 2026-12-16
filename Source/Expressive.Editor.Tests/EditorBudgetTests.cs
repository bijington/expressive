using NUnit.Framework;
using System;
using System.Diagnostics;

namespace Expressive.Editor.Tests;

public partial class LanguageTests
{
    [Test]
    public void BoundAnalysisCostAcrossAnEditingSession()
    {
        const string formula = "If([Price] > 0, Round([Price] * [Quantity], 2), 0)";
        var inputs = new string[formula.Length + 1];
        for (int i = 0; i < inputs.Length; i++)
        {
            inputs[i] = formula[..i];
            this.language.Assist(inputs[i], i);
        }

        const int repetitions = 100;
        var timer = Stopwatch.StartNew();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < repetitions; i++)
        {
            foreach (var text in inputs)
            {
                this.language.Assist(text, text.Length);
            }
        }
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        timer.Stop();

        int edits = repetitions * inputs.Length;
        TestContext.Out.WriteLine($"Editor analysis: {bytes / edits} B/edit, {timer.Elapsed.TotalMicroseconds / edits:F1} us/edit");
        Assert.Less(bytes / edits, 32768);
    }

    [Test]
    public void ToleratesEveryPrefixOfNestedAndIncompleteInput()
    {
        var input = new string('(', 500) + "If([Price], ";
        for (int i = 0; i <= input.Length; i++)
        {
            var view = this.language.Assist(input[..i], i);
            foreach (var part in view.Parts)
            {
                if (part.Length <= 0 || part.Start < 0 || part.End > i)
                {
                    Assert.Fail($"Invalid span at prefix {i}");
                }
            }
        }
    }
}
