using Expressive;
using Expressive.Helpers;
using Expressive.Tokenisation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

var context = new Context(ExpressiveOptions.None);
var parser = new ExpressionParser(context);
var scanner = (Tokeniser)typeof(ExpressionParser).GetField("tokeniser", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(parser);
Console.WriteLine($"{Environment.Version} {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture} | ns/op, B/op");
Measure("context", () => new Context(ExpressiveOptions.None));
foreach (var (name, input, expected) in new[] {
    ("short", "1+2*3", 7), ("spaces", "1 + 2 * 3", 7),
    ("nested", "Abs([x] - 5) + 2", 4),
    ("chain", string.Join("+", Enumerable.Repeat("1", 32)), 32)
})
{
    var vars = name == "nested" ? new Dictionary<string, object> { { "x", 3 } } : null;
    var expr = new Expression(input, context);
    if (Convert.ToInt32(expr.Evaluate(vars)) != expected)
    {
        throw new Exception(input);
    }

    var tokens = scanner.Tokenise(input);
    if (string.Concat(tokens.Select(t => t.CurrentToken)) != input.Replace(" ", ""))
    {
        throw new Exception(input);
    }

    Measure(name + " scan", () => scanner.Tokenise(input));
    Measure(name + " compile incl scan", () => parser.CompileExpression(input, new List<string>()));
    Measure(name + " first shared context", () => new Expression(input, context).Evaluate(vars));
    Measure(name + " cached", () => expr.Evaluate(vars));
}
Measure("short first fresh context", () => new Expression("1+2*3").Evaluate());
object a = 1234, b = 2345;
Measure("Numbers.Add", () => Numbers.Add(a, b));
Measure("unbox add box", () => (object)((int)a + (int)b));
Measure("unbox add", () => (int)a + (int)b);
var sum = new Expression("1234+2345", context);
Measure("cached object", () => sum.Evaluate());
Measure("cached int", () => sum.Evaluate<int>());

static void Measure<T>(string label, Func<T> operation)
{
    T result = default;
    (double ns, double bytes) Run(int n)
    {
        var before = GC.GetAllocatedBytesForCurrentThread();
        var start = Stopwatch.GetTimestamp();
        for (int i = 0; i < n; i++)
        {
            result = operation();
        }

        var elapsed = Stopwatch.GetTimestamp() - start;
        return (elapsed * 1e9 / Stopwatch.Frequency / n, (GC.GetAllocatedBytesForCurrentThread() - before) / (double)n);
    }
    Run(10);
    int n = 32;
    while (Run(n).ns * n < 8000000 && n < 1 << 23)
    {
        n *= 2;
    }

    var median = Enumerable.Range(0, 7).Select(_ => Run(n)).OrderBy(x => x.ns).ElementAt(3);
    Console.WriteLine($"{label,-30} {median.ns,10:F1} {median.bytes,10:F0}");
    GC.KeepAlive(result);
}
