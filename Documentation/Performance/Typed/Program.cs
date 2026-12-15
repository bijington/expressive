using Expressive;
using Expressive.Expressions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

var vars = new Dictionary<string, object> { ["x"] = 1234, ["y"] = 5 };
var context = new Context(ExpressiveOptions.None);
Console.WriteLine($"{Environment.Version} {System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture} | ns/op, B/op");
foreach (var (label, input) in new[] {
    ("literal", "1234"), ("add", "1234+2345"),
    ("variables", "[x]*[y]+[x]-7"), ("function", "Abs([x])+1"),
    ("32 terms", string.Join("+", Enumerable.Repeat("[x]",32))),
})
{
    var expr = new Expression(input, context);
    int expected = (int)expr.Evaluate(vars);
    if (expr.Evaluate<int>(vars) != expected)
    {
        throw new Exception(input);
    }

    Measure(label, () => expr.Evaluate<int>(vars));
}
vars["l"] = 5L;
vars["m"] = 2.5m;
vars["d"] = 2.5;
Benchmark("long", "[l]*[x]+1", 6171L);
Benchmark("decimal", "[m]*2+1", 6m);
Benchmark("double", "[d]*[x]/2", 1542.5);
Benchmark("boolean", "[x]+1 > 5 && [y]*2 < 20", true);
Benchmark("conditional", "If([x]>0, Abs(1-[x]), 0)", 1233);
Benchmark<object>("object result", "[x]*[y]+[x]-7", 7397);

void Benchmark<T>(string name, string input, T expected)
{
    var expression = new Expression(input, context);
    if (!Equals(expected, expression.Evaluate<T>(vars)))
    {
        throw new Exception(input);
    }

    Measure(name, () => expression.Evaluate<T>(vars));
}

var changing = new Expression("1+[x]+3", context);
foreach (var value in new object[] { 5, int.MaxValue, 1m, 2.0, null, "4", new[] { 1, 2 }, 9 })
{
    vars["x"] = value;
    Check(changing);
}
foreach (var input in new[] { "1+[missing]", "1+", "1/0", "[x]/[y]", "1.5+2", "'test'+1", "[x]*2-3" })
{
    Check(new Expression(input, context));
}

var counter = new Counter();
vars["x"] = counter;
Check(changing);
if (counter.Calls != 2)
{
    throw new Exception("Operand evaluated multiple times");
}

Console.WriteLine("Checks passed");

void Check(Expression expr)
{
    string Outcome(Func<int> action)
    {
        try
        {
            return action().ToString();
        }
        catch (Exception error) { return error.GetBaseException().GetType().Name; }
    }
    var expected = Outcome(() => (int)expr.Evaluate(vars));
    var actual = Outcome(() => expr.Evaluate<int>(vars));
    if (expected != actual)
    {
        throw new Exception(expected + " vs " + actual);
    }
}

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
    if (Environment.GetEnvironmentVariable("DOTNET_TieredCompilation") == "1")
    {
        var warmup = Stopwatch.StartNew();
        while (warmup.ElapsedMilliseconds < 700)
        {
            Run(1024);
        }
    }
    int n = 32;
    while (Run(n).ns * n < 8000000 && n < 1 << 23)
    {
        n *= 2;
    }

    var median = Enumerable.Range(0, 7).Select(_ => Run(n)).OrderBy(x => x.ns).ElementAt(3);
    Console.WriteLine($"{label,-30} {median.ns,10:F1} {median.bytes,10:F0}");
    GC.KeepAlive(result);
}

sealed class Counter : IExpression
{
    public int Calls;
    public object Evaluate(IDictionary<string, object> variables)
    {
        Calls++;
        return 1m;
    }
}
