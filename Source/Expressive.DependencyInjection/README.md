# ExpressiveParser.DependencyInjection

Install this optional package in an application that uses Microsoft.Extensions.DependencyInjection. The application supplies the container. The core parser has no DI dependency.

```csharp
using Expressive;
using Microsoft.Extensions.DependencyInjection;

services.AddExpressive(ExpressiveOptions.IgnoreCaseForParsing)
    .AddFunction<TaxFunction>()
    .AddOperator<CustomOperator>();
```

Implement `ITypedFunction` and `ITypedOperator` with public constructors. Register their dependencies with the application as usual. Inject `Context` into a scoped consumer and pass it to an expression constructor. The context resolves extensions once per scope. Keep expressions and contexts within that scope and let the container dispose its services. Avoid concurrent use of mutable services and never inject the context into its own extensions.

See the [complete example](https://bijington.github.io/expressive/docs/dependency-injection.html) for a constructor-injected discount and a typed multiplication operator.

## Existing contexts

For a custom context factory, register services directly and populate the context before compiling expressions.

```csharp
services.AddScoped<Expressive.Functions.ITypedFunction, TaxFunction>();
services.AddScoped<Expressive.Operators.ITypedOperator, CustomOperator>();
services.AddScoped(provider =>
    new Context(ExpressiveOptions.None).RegisterServices(provider));
```

The builder also sees direct registrations. Repeated builder registrations of the same implementation are ignored. The first context registration wins, including its options. A pre-existing context factory must call `RegisterServices` itself. Call it once per context. Duplicate names or tags throw the usual Expressive exceptions. Earlier registrations remain in place if a later registration fails.
