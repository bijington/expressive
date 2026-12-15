using Expressive.Exceptions;
using Expressive.Typed;
using NUnit.Framework;
using System;
using System.Diagnostics;

namespace Expressive.Generators.Tests;

[TestFixture]
public partial class GeneratedModelTests
{
    [ExpressiveModel]
    private readonly partial record struct Order(
        [property: ExpressiveName("Price")] decimal UnitPrice, int Quantity, bool Discounted);

    [ExpressiveModel]
    private partial class Customer
    {
        private int reads;

        [ExpressiveIgnore]
        public DateTime Birthday => throw new InvalidOperationException();

        public string? Name
        {
            get; set;
        }
        public int? Score => ++reads;
        public static int Static => 1;
        public int this[int index] => index;
        public int Secret
        {
            private get; set;
        }
        internal int Reads => reads;
    }

    [ExpressiveModel]
    private partial struct Variables
    {
        public DateTime? Created
        {
            get; set;
        }
        public long Id
        {
            get; set;
        }
        public double? Factor
        {
            get; set;
        }
        public ExpressiveValue Value
        {
            get; set;
        }
    }

    [ExpressiveModel]
    private sealed partial record Named<T>([property: ExpressiveName("unit cost")] decimal @decimal,
        [property: ExpressiveIgnore] T Other);

    [Test]
    public void MapsNullableDates()
    {
        var created = new DateTime(2024, 2, 28, 12, 0, 0, DateTimeKind.Utc);
        var expression = new Expression<Variables, ExpressiveValue>("AddDays([Created], 1)");
        Assert.That(expression.Evaluate(default).IsNull, Is.True);
        var result = expression.Evaluate(new Variables { Created = created }).Get<DateTime>();
        Assert.That(result, Is.EqualTo(created.AddDays(1)));
        Assert.That(result.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [Test]
    public void MapsPositionalPropertiesAndHidesOriginalNames()
    {
        var order = new Order(10m, 3, true);
        var total = new Expression<Order, decimal>("If([Discounted], [Price] * 0.9, [Price]) * [Quantity]");
        Assert.That(total.Evaluate(order), Is.EqualTo(27m));
        Assert.That(total.Evaluate(order with
        {
            Discounted = false
        }), Is.EqualTo(30m));
        Assert.Throws<ExpressiveException>(() => new Expression<Order, decimal>("[UnitPrice]").Evaluate(order));
        var cost = new Expression<Named<Guid>, decimal>("[unit cost]");
        Assert.That(cost.Evaluate(new Named<Guid>(4m, Guid.Empty)), Is.EqualTo(4m));
    }

    [Test]
    public void ReadsOnlyTheRequestedPropertyOnce()
    {
        var customer = new Customer();
        var expression = new Expression<Customer, int>("If([Name] == null, 0, [Score])");
        Assert.That(expression.Evaluate(customer), Is.Zero);
        Assert.That(customer.Reads, Is.Zero);
        customer.Name = "Ada";
        Assert.That(expression.Evaluate(customer), Is.EqualTo(1));
        Assert.That(customer.Reads, Is.EqualTo(1));
        Assert.That(expression.Evaluate(customer), Is.EqualTo(2));
    }

    [TestCase("Birthday")]
    [TestCase("Static")]
    [TestCase("Item")]
    [TestCase("Secret")]
    [TestCase("Reads")]
    [TestCase("name")]
    public void UnknownNamesStayMissing(string name)
    {
        IExpressiveModel model = new Customer();
        Assert.That(model.TryGetValue(name, out var value), Is.False);
        Assert.That(value.IsNull, Is.True);
    }

    [Test]
    public void PreservesNullAndScalarTypes()
    {
        var input = new Variables { Id = 5L, Value = "ok" };
        var factor = new Expression<Variables, ExpressiveValue>("[Factor]");
        Assert.That(factor.Evaluate(input).IsNull, Is.True);
        input.Factor = 0.25;
        Assert.That(factor.Evaluate(input).Get<double>(), Is.EqualTo(0.25));
        Assert.That(new Expression<Variables, long>("[Id]").Evaluate(input), Is.EqualTo(5L));
        Assert.That(new Expression<Variables, string>("[Value]").Evaluate(input), Is.EqualTo("ok"));
    }

    private readonly record struct Manual(decimal Price, int Quantity, bool Discounted) : IExpressiveModel
    {
        public bool TryGetValue(string name, out ExpressiveValue value)
        {
            switch (name)
            {
                case "Price":
                    value = Price;
                    return true;
                case "Quantity":
                    value = Quantity;
                    return true;
                case "Discounted":
                    value = Discounted;
                    return true;
                default:
                    value = default;
                    return false;
            }
        }
    }

    [Test]
    public void GeneratedAndManualBindingsHaveTheSameAllocationBudget()
    {
        const string formula = "[Price] * [Quantity]";
        var generated = new Expression<Order, decimal>(formula);
        var manual = new Expression<Manual, decimal>(formula);
        Measure("Manual", i => manual.Evaluate(new Manual(2.5m, i, true)));
        Measure("Generated", i => generated.Evaluate(new Order(2.5m, i, true)));
    }

    private static void Measure(string label, Func<int, decimal> evaluate)
    {
        const int iterations = 10000;
        for (int i = 0; i < iterations; i++)
        {
            evaluate(i);
        }

        var samples = new double[7];
        for (int sample = 0; sample < samples.Length; sample++)
        {
            decimal sum = 0;
            long start = Stopwatch.GetTimestamp();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < iterations; i++)
            {
                sum += evaluate(i);
            }

            long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
            samples[sample] = Stopwatch.GetElapsedTime(start).TotalNanoseconds / iterations;
            Assert.That(sum, Is.EqualTo(124987500m));
            Assert.That(bytes, Is.Zero);
        }
        Array.Sort(samples);
        TestContext.WriteLine($"{label}: {samples[3]:F1} ns per evaluation, 0 B");
    }
}
