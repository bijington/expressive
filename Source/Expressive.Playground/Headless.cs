using Expressive;
using Expressive.Functions;
using Expressive.Operators;
using Expressive.Playground;
using Microsoft.Extensions.DependencyInjection;
using System;

try
{
    if (args is ["--verify"])
    {
        Console.WriteLine(Verify());
    }
    else if (args.Length > 0)
    {
        Console.WriteLine(new Expression(string.Join(" ", args)).Evaluate() ?? "null");
    }
    else
    {
        Console.WriteLine("Enter an expression, --verify to run checks, or a blank line to exit.");
        while (Console.ReadLine() is string line && !string.IsNullOrWhiteSpace(line))
        {
            try
            {
                Console.WriteLine(line == "--verify" ? Verify() : new Expression(line).Evaluate() ?? "null");
            }
            catch (Expressive.Exceptions.ExpressiveException error)
            {
                Console.Error.WriteLine(error.Message);
            }
        }
    }
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static string Verify()
{
    var checks = PlaygroundChecks.Run();
    var services = new ServiceCollection();
    services.AddScoped<Factor>();
    services.AddExpressive().AddFunction<ScaleFunction>().AddOperator<ScaledMultiplyOperator>();
    using var provider = services.BuildServiceProvider(validateScopes: true);
    Factor factor;
    using (var scope = provider.CreateScope())
    {
        var scoped = scope.ServiceProvider;
        factor = scoped.GetRequiredService<Factor>();
        var injected = scoped.GetRequiredService<Context>();
        var existing = new Context(ExpressiveOptions.None).RegisterServices(scoped);
        foreach (var context in new[] { injected, existing })
        {
            var expression = new Expressive.Typed.Expression<int>("Scale(3) ** 4", context);
            factor.Value = 2;
            if (expression.Evaluate() != 48)
            {
                throw new InvalidOperationException("Scoped function or operator failed.");
            }
            factor.Value = 3;
            if (expression.Evaluate() != 108)
            {
                throw new InvalidOperationException("Cached expression lost its scoped dependency.");
            }
        }
    }
    if (!factor.Disposed)
    {
        throw new InvalidOperationException("Scope did not dispose the injected dependency.");
    }
    return checks + Environment.NewLine + "Scoped dependency injection checks passed.";
}

internal sealed class Factor : IDisposable
{
    internal int Value
    {
        get; set;
    }
    internal bool Disposed
    {
        get; private set;
    }

    public void Dispose() => Disposed = true;
}

internal sealed class ScaleFunction(Factor factor) : ITypedFunction
{
    public string Name => "Scale";
    public ExpressiveValue Evaluate(ExpressionArguments arguments) => factor.Value * arguments.Evaluate<int>(0);
}

internal sealed class ScaledMultiplyOperator(Factor factor) : ITypedOperator
{
    public string Tag => "**";
    public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
    public int OperandCount => 2;
    public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
        factor.Value * arguments.Evaluate<int>(0) * arguments.Evaluate<int>(1);
}
