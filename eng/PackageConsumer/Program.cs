using Expressive;
using Expressive.Typed;

// No project references. The compiler must load the analyser from the package.
var expression = new Expression<Order, decimal>("[Price] * [Quantity]");
DependencyInjectionSample.Run();
return expression.Evaluate(new Order(10m, 3)) == 30m ? 0 : 1;

[ExpressiveModel]
public readonly partial record struct Order([property: ExpressiveName("Price")] decimal UnitPrice, int Quantity);
