using Expressive;
using Expressive.Functions;
using Expressive.Operators;
using Expressive.Typed;
using Microsoft.Extensions.DependencyInjection;
using System;

public static class DependencyInjectionSample
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddScoped(_ => new Discount(0.10m));
        services.AddExpressive()
            .AddFunction<DiscountPrice>()
            .AddOperator<Times>();

        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<Context>();
        var order = new Expression<decimal>("DiscountPrice(20) times 3", context);
        if (order.Evaluate() != 54m)
        {
            throw new InvalidOperationException("Expected a discounted total of 54.");
        }
    }
}

public sealed record Discount(decimal Rate);

public sealed class DiscountPrice(Discount discount) : ITypedFunction
{
    public string Name => "DiscountPrice";

    public ExpressiveValue Evaluate(ExpressionArguments arguments)
    {
        if (arguments.Count != 1)
        {
            throw new ArgumentException("DiscountPrice expects one price.");
        }
        return arguments.Evaluate<int>(0) * (1m - discount.Rate);
    }
}

public sealed class Times : ITypedOperator
{
    public string Tag => "times";
    public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
    public int OperandCount => 2;

    public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
        arguments.Evaluate<decimal>(0) * arguments.Evaluate<int>(1);
}
