# Typed evaluation release plan

Propose **3.1.0-preview1** for consumer testing. Keep the 3.0.1 API supported throughout the preview. The [API review](PublicApiReview.md) and package compatibility check support an additive release. Confirm the version after reviewing feedback on source compatibility and behaviour.

## Preview notes for consumers

- Existing applications can keep using `Expressive.Expression`, object dictionaries, providers and callbacks. The default registration lists now expose built-ins. Review any UI that builds menus from these lists.
- Import `Expressive.Typed` to opt into generic expressions. Both wrappers expose `ReferencedVariables`. Use `ExpressiveValue.TryGet<T>` for exact scalar reads. See [migration examples](TypedMigration.md) for case matching, null handling and LINQ imports.
- Reference the matching [generator package](../Source/Expressive.Generators/README.md) only in projects declaring generated models. Manual models need only ExpressiveParser.
- Use the matching [DI package](../Source/Expressive.DependencyInjection/README.md) for scoped typed functions and operators. The application provides the container.
- The core package targets .NET Standard 2.0 and .NET 10. Check custom extensions in your published application. The [allocation and AOT results](Performance/Typed/Validation.md) describe the scenarios tested.

## Deprecation decisions

| Candidate | Decision |
| --- | --- |
| Object evaluation, `Evaluate<T>` and providers | Keep supported. Collections, nested expressions and mixed inputs remain valid use cases. |
| Callback-based `EvaluateAsync`, custom operators and functions | Keep supported. Review async semantics, token capture and full dictionary access with consumers before proposing replacements. |
| `ExpressiveOptions.IgnoreCase` | Retain the existing warning. Select `IgnoreCaseForParsing`, `IgnoreCaseForEquality` or `IgnoreCaseAll` by intent. Preserve existing numeric flag values and check persisted options before any removal. |

No new warnings or removals are proposed. A future proposal should identify affected callers, show a tested migration, assess warnings-as-errors builds and announce a support window. Reserve removals for a separately reviewed major release.

## Release checklist

1. Confirm formatting, tests, package validation against 3.0.1, benchmark budgets and both playground publish jobs on the merged commit. Review timing changes on the same runner.
2. Run `bash eng/check-packages.sh` and check the generator is loaded only by the compiler. Verify an existing client can recompile with its original LINQ imports.
3. Confirm NuGet ownership or first-publish permission for `ExpressiveParser.Generators` and `ExpressiveParser.DependencyInjection` and API key access to all three IDs. Verify the intended tag and package versions before pushing a tag. The tag workflow publishes live packages.
4. After preview publication, install all three matching packages from NuGet in a clean consumer. Check generated model diagnostics, manual bindings, object-based extensions and a trimmed or native deployment. If a push partially succeeds, inspect the published artifacts before retrying missing ones.
5. Review preview feedback before approving stable publication. Update the compatibility baseline after the stable package is available.

A local rehearsal produced the preview core package, symbols, optional analyser and DI adapter. A package-only consumer evaluated its generated order model and a discounted order using injected extensions. This rehearsal did not publish a release.

## Publish from main

The [NuGet workflow](../.github/workflows/nuget-release.yml) runs when a matching tag is pushed. A merge updates GitHub Pages independently. Before tagging, check the repository Actions secret `NUGET_API_KEY` and its [NuGet permissions](https://learn.microsoft.com/en-us/nuget/nuget-org/scoped-api-keys). First publication of a new ID requires permission to push new packages. Check the key has not expired.

From a clean checkout, verify the release commit and rehearse the packages locally.

```sh
git switch main
git pull --ff-only origin main
git status --short --branch
git log -1 --oneline
bash eng/check-packages.sh
```

Confirm that HEAD matches the tested origin/main commit and all checks passed. Choose an unused version. For example, use `v3.1.0-preview1` for a preview or `v3.1.0` for a stable release. The following example publishes the stable version. **Pushing the tag starts live publication.**

```sh
git tag -a v3.1.0 -m "Release 3.1.0" HEAD
git push origin refs/tags/v3.1.0
```

Watch [the release run](https://github.com/bijington/expressive/actions/workflows/nuget-release.yml). Verify the core package, its symbols and both companion packages. A separate GitHub Release is optional.
