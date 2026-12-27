using BenchmarkDotNet.Attributes;
using Expressive.Expressions;
using Expressive.Functions;
using Expressive.Operators;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Expressive.Typed.Benchmarks;

[ExpressiveModel]
internal readonly partial record struct Order(decimal Price, int Quantity, bool Discounted);

[MemoryDiagnoser]
public class ExpressionBenchmarks
{
    private const string CustomFormula = "DoublePrice([Price]) ** [Quantity]";
    private Func<string, IList<string>, IExpression> compileManual = null!;
    private ServiceProvider provider = null!;
    private IServiceScope scope = null!;
    private Func<string, IList<string>, IExpression> compileInjected = null!;
    private Expression<decimal> injected = null!;
    private Expression<decimal> manual = null!;

    private sealed class DoublePriceFunction : ITypedFunction
    {
        public string Name => "DoublePrice";
        public ExpressiveValue Evaluate(ExpressionArguments arguments) => 2m * arguments.Evaluate<decimal>(0);
    }

    private sealed class MultiplyOperator : ITypedOperator
    {
        public string Tag => "**";
        public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
        public int OperandCount => 2;
        public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
            arguments.Evaluate<decimal>(0) * arguments.Evaluate<int>(1);
    }

    private const string Short = "1 + 2 * 3";
    private const string Total = "If([Discounted], [Price] * 0.9, [Price]) * [Quantity]";
    private readonly string chain = string.Join("+", Enumerable.Repeat("1", 32));
    private readonly Context context = new(ExpressiveOptions.None);
    private readonly Order order = new(10m, 3, true);
    private readonly Dictionary<string, ExpressiveValue> values = new()
    {
        ["Price"] = 10m,
        ["Quantity"] = 3,
        ["Discounted"] = true
    };
    private readonly Dictionary<string, object> legacyValues = new()
    {
        ["Price"] = 10m,
        ["Quantity"] = 3,
        ["Discounted"] = true
    };
    private Func<string, IList<Token>> tokenise = null!;
    private Func<string, IList<string>, IExpression> compile = null!;
    private Expression<decimal> dictionary = null!;
    private Expression<Order, decimal> model = null!;
    private Expression<decimal> extension = null!;
    private Expression legacy = null!;

    [GlobalSetup]
    public void Setup()
    {
        // Bind once outside the measured operations. This also works against the PR base
        // without changing the shipped assembly or exposing the parser publicly.
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var parserType = typeof(Expression).Assembly.GetType("Expressive.ExpressionParser", throwOnError: true)!;
        var parser = Activator.CreateInstance(parserType, flags, null, new object[] { context }, null)!;
        var scanner = parserType.GetField("tokeniser", flags)!.GetValue(parser)!;
        tokenise = scanner.GetType().GetMethod("Tokenise", flags)!.CreateDelegate<Func<string, IList<Token>>>(scanner);
        var services = new ServiceCollection();
        services.AddExpressive().AddFunction<DoublePriceFunction>().AddOperator<MultiplyOperator>();
        provider = services.BuildServiceProvider();
        scope = provider.CreateScope();
        var resolved = scope.ServiceProvider.GetRequiredService<Context>();
        injected = new(CustomFormula, resolved);
        var injectedParser = Activator.CreateInstance(parserType, flags, null, new object[] { resolved }, null)!;
        var custom = CreateContextWithCustomExtensions();
        var customParser = Activator.CreateInstance(parserType, flags, null, new object[] { custom }, null)!;
        manual = new(CustomFormula, custom);
        var compileMethod = parserType.GetMethod("CompileExpression", flags, new[] { typeof(string), typeof(IList<string>) })!;
        compile = compileMethod.CreateDelegate<Func<string, IList<string>, IExpression>>(parser);
        compileInjected = compileMethod.CreateDelegate<Func<string, IList<string>, IExpression>>(injectedParser);
        compileManual = compileMethod.CreateDelegate<Func<string, IList<string>, IExpression>>(customParser);

        context.RegisterTypedFunction("Cost", args => args.Evaluate<decimal>(0) * args.Evaluate<int>(1));
        dictionary = new(Total, context);
        model = new(Total, context);
        extension = new("Cost([Price], [Quantity])", context);
        legacy = new(Total, context);

        if (CachedManualContext() != 60m || !Equals(CompileManualContext().Evaluate(legacyValues), 60m) ||
            CachedDIContext() != 60m || !Equals(CompileDIContext().Evaluate(legacyValues), 60m) ||
            TokeniseShort().Count != 5 || TokeniseChain().Count != 63 ||
            !Equals(CompileShort().Evaluate(null), 7) || !Equals(CompileChain().Evaluate(null), 32) ||
            FirstSharedContext() != 27m || FirstFreshContext() != 27m || CachedDictionary() != 27m ||
            CachedModel() != 27m || CachedExtension() != 30m || !Equals(CachedObject(), 27m))
        {
            throw new InvalidOperationException("Benchmark result validation failed.");
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        scope.Dispose();
        provider.Dispose();
    }

    [Benchmark]
    public void ResolveDIContext()
    {
        using var fresh = provider.CreateScope();
        fresh.ServiceProvider.GetRequiredService<Context>();
    }

    [Benchmark] public IExpression CompileDIContext() => compileInjected(CustomFormula, new List<string>());
    [Benchmark] public decimal CachedDIContext() => injected.Evaluate(values);
    [Benchmark] public Context CreateContext() => new(ExpressiveOptions.None);

    [Benchmark]
    public Context CreateContextWithCustomExtensions()
    {
        var custom = CreateContext();
        custom.RegisterTypedFunction(new DoublePriceFunction());
        custom.RegisterTypedOperator(new MultiplyOperator());
        return custom;
    }

    [Benchmark] public IExpression CompileManualContext() => compileManual(CustomFormula, new List<string>());
    [Benchmark] public decimal CachedManualContext() => manual.Evaluate(values);
    [Benchmark] public IList<Token> TokeniseShort() => tokenise(Short);
    [Benchmark] public IList<Token> TokeniseChain() => tokenise(chain);
    [Benchmark] public IExpression CompileShort() => compile(Short, new List<string>());
    [Benchmark] public IExpression CompileChain() => compile(chain, new List<string>());
    [Benchmark] public Expression<decimal> Construct() => new(Total, context);
    [Benchmark] public decimal FirstSharedContext() => Construct().Evaluate(values);
    [Benchmark] public decimal FirstFreshContext() => new Expression<decimal>(Total).Evaluate(values);
    [Benchmark] public decimal CachedDictionary() => dictionary.Evaluate(values);
    [Benchmark] public decimal CachedModel() => model.Evaluate(order);
    [Benchmark] public decimal CachedExtension() => extension.Evaluate(values);
    [Benchmark] public object CachedObject() => legacy.Evaluate(legacyValues);
}
