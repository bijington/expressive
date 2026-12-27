using Expressive.Exceptions;
using Expressive.Functions;
using Expressive.Operators;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;

namespace Expressive.DependencyInjection.Tests;

public sealed class RegistrationTests
{
    private sealed class Rate : IDisposable
    {
        public int Value { get; set; } = 2;
        public bool Disposed
        {
            get; private set;
        }

        public void Dispose() => Disposed = true;
    }

    private sealed class Scale(Rate rate) : ITypedFunction
    {
        public string Name => "Scale";
        public ExpressiveValue Evaluate(ExpressionArguments arguments) => rate.Value * arguments.Evaluate<int>(0);
    }

    private sealed class Multiply(Rate rate) : ITypedOperator
    {
        public string Tag => "**";
        public int OperandCount => 2;
        public OperatorPrecedence Precedence => OperatorPrecedence.Multiply;
        public ExpressiveValue Evaluate(ExpressionArguments arguments) =>
            rate.Value * arguments.Evaluate<int>(0) * arguments.Evaluate<int>(1);
    }

    [Test]
    public void ReusesScopedDependenciesAndHonoursOptions()
    {
        var services = new ServiceCollection();
        services.AddScoped<Rate>();
        services.AddExpressive(ExpressiveOptions.IgnoreCaseForParsing).AddFunction<Scale>().AddOperator<Multiply>();
        services.AddExpressive().AddFunction<Scale>().AddOperator<Multiply>();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<Context>());
        using var other = provider.CreateScope();
        var otherContext = other.ServiceProvider.GetRequiredService<Context>();
        Rate rate;
        using (var scope = provider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<Context>();
            Assert.AreSame(context, scope.ServiceProvider.GetRequiredService<Context>());
            Assert.AreNotSame(otherContext, context);
            rate = scope.ServiceProvider.GetRequiredService<Rate>();
            var expression = new Typed.Expression<int>("scale(3) ** 4", context);
            Assert.AreEqual(48, expression.Evaluate());
            rate.Value = 3;
            Assert.AreEqual(108, expression.Evaluate());
            Assert.AreEqual(48, new Typed.Expression<int>("Scale(3) ** 4", otherContext).Evaluate());
        }
        Assert.IsTrue(rate.Disposed);
        Assert.IsFalse(other.ServiceProvider.GetRequiredService<Rate>().Disposed);
    }

    [Test]
    public void PopulatesExistingContextOnceWithoutReplacingItsRegistrations()
    {
        var services = new ServiceCollection();
        var resolutions = 0;
        services.AddTransient<ITypedFunction>(_ =>
        {
            resolutions++;
            return new Scale(new Rate());
        });
        services.AddScoped<Rate>();
        services.AddScoped<ITypedOperator, Multiply>();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var context = new Context(ExpressiveOptions.None);
        context.RegisterTypedFunction("Three", _ => 3);
        Assert.AreSame(context, context.RegisterServices(scope.ServiceProvider));
        var expression = new Typed.Expression<int>("Scale(Three()) ** Abs(-4)", context);
        Assert.AreEqual(48, expression.Evaluate());
        Assert.AreEqual(48, expression.Evaluate());
        Assert.AreEqual(1, resolutions);
        Assert.Throws<FunctionNameAlreadyRegisteredException>(() => context.RegisterServices(scope.ServiceProvider));
    }

    [Test]
    public void PreservesAnApplicationContextFactory()
    {
        var services = new ServiceCollection();
        services.AddScoped<Rate>();
        services.AddScoped(provider => new Context(ExpressiveOptions.IgnoreCaseForParsing).RegisterServices(provider));
        services.AddExpressive().AddFunction<Scale>();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<Context>();
        Assert.AreEqual(6, new Typed.Expression<int>("scale(3)", context).Evaluate());
    }

    [Test]
    public void SupportsBuiltInsWithoutExtensions()
    {
        var services = new ServiceCollection();
        services.AddExpressive();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        Assert.AreEqual(3, new Typed.Expression<int>("Abs(-3)", scope.ServiceProvider.GetRequiredService<Context>()).Evaluate());
    }

    [Test]
    public void IdentifiesMissingRegistrationArguments()
    {
        using var provider = new ServiceCollection().BuildServiceProvider();
        Assert.AreEqual("services", Assert.Throws<ArgumentNullException>(() => ExpressiveServiceCollectionExtensions.AddExpressive(null!))!.ParamName);
        Assert.AreEqual("context", Assert.Throws<ArgumentNullException>(() => ExpressiveServiceCollectionExtensions.RegisterServices(null!, provider))!.ParamName);
        Assert.AreEqual("provider", Assert.Throws<ArgumentNullException>(() => new Context(ExpressiveOptions.None).RegisterServices(null!))!.ParamName);
    }

    [Test]
    public void MissingDependencyFailsWhenResolvingTheContext()
    {
        var services = new ServiceCollection();
        services.AddExpressive().AddFunction<Scale>();
        using var provider = services.BuildServiceProvider(validateScopes: true);
        using var scope = provider.CreateScope();
        var error = Assert.Throws<InvalidOperationException>(() => scope.ServiceProvider.GetRequiredService<Context>());
        StringAssert.Contains(nameof(Rate), error!.Message);
    }
}
