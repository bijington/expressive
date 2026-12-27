# Expressive Playground

The .NET 11 MAUI app lets you edit a formula and a list of typed variables. The result updates after 300 ms of inactivity. Select **Evaluate** for an immediate check of the result, scalar type and referenced variables. Try `[Price] * [Quantity]`, `[Quantity] > 2` or `[Ordered]`. Numbers use the device number format. **Reset example** restores the discounted order.

**Run evaluation checks** exercises scalar dictionaries, a [source-generated](../Expressive.Generators/README.md) order model, short-circuiting, missing variables, numeric operations and the legacy API. The old WPF editor is available in Git history.

## Dependency injection

Each window owns a DI scope. The editor and evaluator share the same context, including the [sample registrations](PlaygroundServices.cs). Type `Sca` for the `Scale()` suggestion. With the default integer quantity, `Scale([Quantity]) ** 4` returns 48. The function doubles its input and the custom operator doubles the product. Use `Pow` for exponentiation. Closing the window disposes its scope. The browser playground keeps the built-in language.

## Variables

Select **+ Add variable**, enter `Shipping` as the name, choose **Decimal** and enter `5`. Try `[Price] * [Quantity] + [Shipping]` for a result of 35. Add, rename or remove rows to update suggestions and diagnostics. Names are case-sensitive. Renaming a variable leaves the expression untouched.

Choose Decimal, Int, Long, Double, Bool, String, Date or Null. Use `true` or `false` for Bool and `yyyy-MM-dd` or `yyyy-MM-dd HH:mm:ss` for Date. String values need no quotes. Null represents a present variable with no value. Removing all rows allows a formula with no inputs. Edits are held in memory.

## Formula editor

The app bundles a local MAUI HybridWebView editor. No external scripts or network requests are needed. The editable textarea retains native selection and composition. A separate, screen-reader-hidden layer highlights the formula. The [language service](../Expressive.Editor/README.md) processes changes without compiling the formula. Changing only variable inputs reuses the last expression.

- Type `Po` and highlight **Pow()** using the arrow keys or a pointer. Check that the signature and summary appear. Enter `Pow(2, ` to see help for the exponent. Hover over a function or operator in the expression for its return information and remarks.
- Type `Ro`, press Down and Enter, or tap **Round()**. The caret should land inside the parentheses. Escape dismisses suggestions.
- Enter `If([Pri` and select **[Price]**. Complete the expression with ` > 0, Round([Price], 2), 0)`. Check that signature help follows the innermost call.
- Try `[Missing]` or delete a closing parenthesis. Check the underline and character location. Incomplete expressions pause automatic evaluation. Explicit evaluation remains available.
- Change the unit price, quantity and discount state. Reset the example and confirm that the default result returns to 27.
- Check keyboard focus, touch selection, light and dark appearance, forced colours and screen-reader announcements on the target device. Only explicit actions announce evaluation results.

## Headless verification

The .NET 10 headless target shares the same project and checks with MAUI. It runs without the MAUI workload and roots the Expressive assembly for Native AOT analysis. Use the platform RID for your machine. From the repository root on Apple Silicon, run

```sh
dotnet publish Source/Expressive.Playground -c Release -r osx-arm64 \
  -p:Headless=true -p:GeneratePackageOnBuild=false \
  -o /tmp/expressive-playground
/tmp/expressive-playground/Expressive.Playground --verify
```

For a fully trimmed, self-contained managed build, use the same project with `TrimmedPlayground=true`.

```sh
dotnet publish Source/Expressive.Playground -c Release -r osx-arm64 \
  -p:Headless=true -p:TrimmedPlayground=true -p:GeneratePackageOnBuild=false \
  -o /tmp/expressive-trimmed
/tmp/expressive-trimmed/Expressive.Playground --verify
```

The managed build lets the linker remove unreachable code. The Native AOT build roots Expressive so analysis includes APIs outside the checks. Both builds treat linker and compiler warnings as errors. CI publishes and runs both on Linux x64.

The library targets .NET Standard 2.0 and .NET 10. The .NET 10 build enables `IsAotCompatible` and treats trimming, single-file and Native AOT diagnostics as errors. Build both targets with `dotnet build Source/Expressive -c Release`.

The headless checks also exercise constructor injection for a typed function and operator. Both a resolved context and an existing context share a scoped dependency. The checks change its value between cached evaluations and verify disposal. Only the Native AOT build roots the entire DI adapter. Full trimming uses ordinary reachability.

A failed check returns a nonzero exit code. Pass a quoted expression instead of `--verify` for a single evaluation, or omit arguments for an interactive prompt.

## Native Mac Catalyst app

With the .NET 11 MAUI workload and matching Xcode installed, publish the app and run its checks before starting the UI.

```sh
dotnet publish Source/Expressive.Playground -c Release -f net11.0-maccatalyst \
  -r maccatalyst-arm64 -p:NativePlayground=true -p:CreatePackage=false \
  -p:GeneratePackageOnBuild=false
"Source/Expressive.Playground/bin/Release/net11.0-maccatalyst/maccatalyst-arm64/Expressive Playground.app/Contents/MacOS/Expressive.Playground" --verify
```

The NativePlayground switch scopes PublishAot to the app so the library keeps its own target settings. Launch the app normally to use the button. The project also includes Android, iOS and Windows targets.
