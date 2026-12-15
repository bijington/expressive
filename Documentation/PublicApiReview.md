# Public API review against ExpressiveParser 3.0.1

**Recommendation: retain all existing entry points.** Encourage [typed evaluation](TypedMigration.md) for scalar workloads. This review adds no deprecation warnings.

## Compatibility evidence

The SDK package comparison passed against 3.0.1 with parameter-name checks enabled. CI repeats that comparison using the published assembly version for the validation build. Release versioning remains independent. This check covers published contracts and cannot establish source or behavioural compatibility for every consumer.

A .NET 10 client compiled once against 3.0.1 ran with each current assembly (netstandard2.0 and net10.0). Eight probes matched for decimal arithmetic with exact and case-insensitive names, nested expressions, collection sums, division, missing variables, null and lazy conditional evaluation. Two changes deserve release notes.

- The default expression's registered function and operator lists were empty in 3.0.1. The current build exposed 66 functions and 22 operators. Consumers displaying these lists will see entries.
- A consumer importing both Expressive and System.Linq.Expressions compiled against 3.0.1 but failed on recompilation with CS0104 for `Expression<Func<int, int>>`. Decide before publishing whether to move the typed classes to a separate namespace or accept the [alias requirement](TypedMigration.md#check-the-boundaries). A separate namespace would let consumers opt in.

## Decisions before any deprecation

| Existing contract | Why callers still need it | Next review |
| --- | --- | --- |
| `Expression`, `IExpression`, object dictionaries and `IVariableProvider` | Collections such as `Sum([items])`, nested expressions and existing integrations exceed the scalar model. | Retain these contracts for heterogeneous inputs. |
| `Evaluate<T>` on the original expression | Callers can specify a result without replacing their input source. | Keep this incremental migration path. |
| `ReferencedVariables`, registration metadata and expression-level registration | Neither typed wrapper exposes variable discovery. A shared context supports registration but changes its scope. | Consider read-only variable discovery on both typed wrappers. |
| Object results and callback-based `EvaluateAsync` | Typed wrappers are synchronous. `ExpressiveValue` offers no public type discriminator or non-throwing typed read for unknown scalar results. | Evaluate a `TryGet<T>` API and gather async use cases separately. |
| Object functions and `IOperator` | Callbacks can depend on full dictionary access or custom token capture. | Verify equivalent extension behaviour before suggesting migration. |

The release workflow currently publishes the core package only. Keep manual model implementations documented until the generator has a tested distribution path. Before retiring any individual member, identify its replacement, test representative consumers and review the versioning impact.
