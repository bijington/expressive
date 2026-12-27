using Expressive.Functions;
using Expressive.Operators;
using Microsoft.Extensions.DependencyInjection;

namespace Expressive.Playground;

internal static class PlaygroundServices
{
    internal static void AddPlaygroundExpressions(this IServiceCollection services)
    {
        services.AddScoped<Factor>();
        services.AddExpressive().AddFunction<ScaleFunction>().AddOperator<ScaledMultiplyOperator>();
    }
}

internal sealed class Factor : IDisposable
{
    internal int Value
    {
        get; set;
    } = 2;
    internal bool Disposed
    {
        get; private set;
    }

    public void Dispose() => Disposed = true;
}

internal sealed class ScaleFunction(Factor factor) : ITypedFunction
{
    public string Name => "Scale";
    public ExpressiveValue Evaluate(ExpressionArguments arguments)
    {
        if (arguments.Count != 1)
        {
            throw new ArgumentException("Scale expects one integer.");
        }
        return factor.Value * arguments.Evaluate<int>(0);
    }
}

internal sealed class ScaledMultiplyOperator(Factor factor) : ITypedOperator
{
    public string Tag => "**";
    public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
    public int OperandCount => 2;
    public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
        factor.Value * arguments.Evaluate<int>(0) * arguments.Evaluate<int>(1);
}
