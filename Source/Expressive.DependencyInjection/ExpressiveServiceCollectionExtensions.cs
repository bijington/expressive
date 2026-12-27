using Expressive;
using Expressive.Functions;
using Expressive.Operators;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
#if NET10_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>Configure Expressive with typed services from the current scope.</summary>
public static class ExpressiveServiceCollectionExtensions
{
    /// <summary>Register a scoped context unless one is already registered. The first registration wins.</summary>
    public static ExpressiveBuilder AddExpressive(this IServiceCollection services, ExpressiveOptions options = ExpressiveOptions.None)
    {
        if (services is null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        services.TryAddScoped(provider => new Context(options).RegisterServices(provider));
        return new ExpressiveBuilder(services);
    }

    /// <summary>Populate a context once before use. Keep it within the provider's scope.</summary>
    public static Context RegisterServices(this Context context, IServiceProvider provider)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context));
        }
        if (provider is null)
        {
            throw new ArgumentNullException(nameof(provider));
        }

        foreach (var function in provider.GetServices<ITypedFunction>())
        {
            context.RegisterTypedFunction(function);
        }
        foreach (var op in provider.GetServices<ITypedOperator>())
        {
            context.RegisterTypedOperator(op);
        }
        return context;
    }
}

/// <summary>Add typed extensions to the scoped Expressive context.</summary>
public sealed class ExpressiveBuilder
{
    private readonly IServiceCollection services;

    internal ExpressiveBuilder(IServiceCollection services) => this.services = services;

    /// <summary>Register a scoped function implementation once.</summary>
    public ExpressiveBuilder AddFunction<
#if NET10_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
    T>() where T : class, ITypedFunction
    {
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ITypedFunction, T>());
        return this;
    }

    /// <summary>Register a scoped operator implementation once.</summary>
    public ExpressiveBuilder AddOperator<
#if NET10_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
    T>() where T : class, ITypedOperator
    {
        services.TryAddEnumerable(ServiceDescriptor.Scoped<ITypedOperator, T>());
        return this;
    }
}
