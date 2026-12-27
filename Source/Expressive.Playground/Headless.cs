using Expressive;
using Expressive.Editor;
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
    services.AddPlaygroundExpressions();
    using var provider = services.BuildServiceProvider(validateScopes: true);
    Factor factor;
    using (var scope = provider.CreateScope())
    {
        var scoped = scope.ServiceProvider;
        factor = scoped.GetRequiredService<Factor>();
        var injected = scoped.GetRequiredService<Context>();
        var language = new FormulaLanguage(injected, ["Quantity"]);
        var session = new FormulaSession(injected);
        if (!language.Assist("Sca", 3).Suggestions.Any(item => item.Label == "Scale()") ||
            !session.Evaluate("Scale([Quantity]) ** 4", Variable.Example()).StartsWith("48 (int)", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("Playground registrations missing from the editor or evaluator.");
        }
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
